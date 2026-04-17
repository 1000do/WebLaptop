

namespace Application.Services
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepo;
        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;

        public CartService(ICartRepository cartRepo, IProductRepository productRepo, IMapper mapper)
        {
            _cartRepo = cartRepo;
            _productRepo = productRepo;
            _mapper = mapper;
        }

        /// <summary>
        /// Them sản phẩm vào giỏ hàng của user
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task AddToCartAsync(int userId, AddToCartDto dto)
        {
            var product = await _productRepo.GetByIdAsync(dto.ProductId);
            if (product == null) throw new Exception("Product not found");
            //if(product.Stock < dto.Quantity) throw new Exception("Not enough stock"); // check stock tam comment

            var cart = await _cartRepo.GetCartByUserIdAsync(userId);

            // create cart if not exists
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreateAt = DateTime.Now,
                };
                await _cartRepo.CreateCartAsync(cart);
            }
            decimal salePrice = product.Price * (1 - (decimal)(product.Discount ?? 0) / 100m);
            // Kiểm tra Item
            var existingItem = cart.CartItems
                .FirstOrDefault(i => i.ProductId == dto.ProductId);

            if (existingItem != null)
            {
                existingItem.Quantity += dto.Quantity;
                existingItem.Price = salePrice;
                await _cartRepo.UpdateItemAsync(existingItem);
            } else
            {
                var newItem = new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = dto.ProductId,
                    Quantity = dto.Quantity,
                    Price = salePrice,
                };
                await _cartRepo.AddItemAsync(newItem);
            }
        }

        /// <summary>
        /// ham xóa sản phẩm khỏi giỏ hàng
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public async Task RemoveFromCartAsync(int userId, int productId)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);
            if (cart == null) return;
            var existingItem = cart.CartItems
                .FirstOrDefault(i => i.ProductId == productId);
            if (existingItem != null)
            {
                await _cartRepo.RemoveItemAsync(existingItem);
            }
        }



        /// <summary>
        /// Lấy giỏ hàng của và Map sang CartDto để trả về UI
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<CartDto> GetCartAsync(int userId)
        {
            var cart = await  _cartRepo.GetCartByUserIdAsync(userId);
            if (cart == null) return new CartDto { UserId = userId };


            return _mapper.Map<CartDto>(cart);
        }

        /// <summary>
        /// Lấy số lượng món hàng trong giỏ của user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<int> GetCartCountAsync(int userId)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);
            return cart?.CartItems.Sum(i => i.Quantity) ?? 0;
        }

        /// <summary>
        /// Xóa hết giỏ hàng của user
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task ClearCartAsync(int userId)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);
            if (cart == null) return;
            await _cartRepo.ClearCartAsync(userId);
        }
        /// <summary>
        /// Hàm cập nhật số lượng sản phẩm trong giỏ hàng
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="productId"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        public async Task UpdateQuantityAsync(int userId, int productId, int quantity)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);
            if (cart == null) return;

            var item = cart.CartItems
                .FirstOrDefault(i => i.ProductId == productId);
            if (item != null)
            {
                if(quantity <= 0)
                {
                    await _cartRepo.RemoveItemAsync(item);
                }
                else
                {
                    item.Quantity = quantity;
                    await _cartRepo.UpdateItemAsync(item);
                }
            }
        }

        public async Task RemoveItemAsync(int userId, int productId)
        {
            var cart = await _cartRepo.GetCartByUserIdAsync(userId);
            if (cart == null) return;
            var item =  cart.CartItems
                .FirstOrDefault(i => i.ProductId == productId);
            if (item != null) { await _cartRepo.RemoveItemAsync(item); }


        }
    }
}