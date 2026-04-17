using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.IServices
{
    public interface IOrderService
    {
        Task<int> CheckoutAsync(int userId, CheckoutDto dto);

        Task<IEnumerable<OrderDto>> GetMyOrdersAsync(int userId);
        Task<bool> CancelOrderAsync(int orderId, int userId);
        Task<OrderDto?> GetOrderByIdAsync(int orderId, int userId);
        Task<OrderDto?> GetOrderByIdForPaymentAsync(int orderId);
        Task MarkOrderPaidAsync(int orderId);
        Task<bool> UpdateOrderStatusAsync(int orderId, int newStatus);
        Task<IEnumerable<OrderDto>> GetAllAsync();
    }
}