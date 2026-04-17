using Application.Common.DTOs;
using Application.Common.Enums;
using Application.IServices;
using AutoMapper;
using Domain.Entities;
using Infrastructure.IRepositories;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IOrderDetailRepository _orderDetailRepo;
        private readonly ICartRepository _cartRepo;
        private readonly IAddressRepository _addressRepo;
       
        private readonly IMapper _mapper;


        public OrderService(
     IOrderRepository orderRepo,
     IOrderDetailRepository orderDetailRepo,
     ICartRepository cartRepo,
     IAddressRepository addressRepo,
   
     IMapper mapper)
        {
            _orderRepo = orderRepo;
            _orderDetailRepo = orderDetailRepo;
            _cartRepo = cartRepo;
            _addressRepo = addressRepo;
          
            _mapper = mapper;
        }

        public async Task<int> CheckoutAsync(int userId, CheckoutDto dto)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);

            if (cart == null || !cart.CartItems.Any())
                throw new Exception("Cart is empty");

            var address = await _addressRepo.GetByIdAsync(dto.AddressId);

            if (address == null)
                throw new Exception("Address not found");

            var order = new Order
            {
                UserId = userId,
                TotalQuantity = cart.CartItems.Sum(x => x.Quantity),
                TotalPrice = cart.CartItems.Sum(x => x.Price * x.Quantity),

                Status = (int)OrderStatus.Pending,
                StatusPayment = 0,
                StatusTransport = 0,

                OrderAddressId = address.DetailAddress,
                Note = dto.Note,
                CreateAt = DateTime.Now
            };

            await _orderRepo.AddAsync(order);
            await _orderRepo.SaveAsync();

            var details = cart.CartItems.Select(item => new OrderDetail
            {
                OrderId = order.OrderId,
                ProductId = item.ProductId,
                Price = item.Price,
                Quantity = item.Quantity,
                TotalPrice = item.Price * item.Quantity
            }).ToList();

            await _orderDetailRepo.AddRangeAsync(details);

            await _orderRepo.SaveAsync();

            // ===============================
            // 🔥 TÁCH FLOW THANH TOÁN
            // ===============================


            // COD
                
            await _cartRepo.ClearCartAsync(userId);


            return order.OrderId;
        }

        public async Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int userId)
        {
            var orders = await _orderRepo.GetByUserIdAsync(userId);

            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);

            if (order == null)
                return null;

            // 🔐 Chỉ cho xem đơn của chính mình
            if (order.UserId != userId)
                throw new Exception("Bạn không có quyền xem đơn này");

            return _mapper.Map<OrderDto>(order);
        }
        public async Task<bool> CancelOrderAsync(int orderId, int userId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);

            if (order == null)
                return false;

            if (order.UserId != userId)
                throw new Exception("Bạn không có quyền hủy đơn này");

            if (order.Status != (int)OrderStatus.Pending)
                throw new Exception("Chỉ được hủy khi đơn đang chờ xác nhận");

            order.Status = (int)OrderStatus.Cancelled;
            order.UpdateAt = DateTime.Now;
            await _orderRepo.UpdateAsync(order);
            await _orderRepo.SaveAsync();

            return true;
        }
        public async Task<OrderDto?> GetOrderByIdForPaymentAsync(int orderId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);

            if (order == null)
                return null;

            return _mapper.Map<OrderDto>(order);
        }


        public async Task MarkOrderPaidAsync(int orderId)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);

            if (order == null)
                throw new Exception("Order not found");

            // Chỉ cập nhật nếu đơn hàng chưa thanh toán (tránh ghi đè nếu user reload trang)
            if (order.StatusPayment != 1)
            {
                order.StatusPayment = 1; // 1 = Đã thanh toán
                       // 1 = Đã xác nhận đơn hàng
                order.UpdateAt = DateTime.Now;

                await _orderRepo.SaveAsync();

                // 🔥 QUAN TRỌNG: Xóa giỏ hàng của User sau khi thanh toán thành công
                await _cartRepo.ClearCartAsync(order.UserId);
            }
        }
        public async Task<bool> UpdateOrderStatusAsync(int orderId, int newStatus)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);

            if (order == null)
                throw new Exception("Order not found");

            if (!Enum.IsDefined(typeof(OrderStatus), newStatus))
                throw new Exception("Invalid status");

            var currentStatus = order.Status;

            // 🔥 THÊM Ở ĐÂY
            if (currentStatus == (int)OrderStatus.Delivered)
                throw new Exception("Đơn hàng đã hoàn thành");

            // ❗ Validate flow
            if (newStatus != currentStatus + 1)
                throw new Exception("Invalid status transition");

            order.Status = newStatus;
            order.UpdateAt = DateTime.Now;

            await _orderRepo.UpdateAsync(order);
            await _orderRepo.SaveAsync();

            return true;
        }

        public async Task<IEnumerable<OrderDto>> GetAllAsync()
        {
            var orders = await _orderRepo.GetAllAsync();
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }
    }
}