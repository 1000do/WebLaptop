namespace Infrastructure.IRepositories
{
  
    public interface ICartRepository
    {
        Task<Cart?> GetCartByUserIdAsync(int userId);
        Task CreateCartAsync(Cart cart);
        Task AddItemAsync(CartItem item);
        Task UpdateItemAsync(CartItem item);
        Task RemoveItemAsync(CartItem item);
        Task <int> SaveChangesAsync();
        Task ClearCartAsync(int userId); // 👈 thêm dòng này
    }
}
