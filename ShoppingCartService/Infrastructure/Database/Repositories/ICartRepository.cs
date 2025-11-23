using ShoppingCartService.Infrastructure.Database.Models;

namespace ShoppingCartService.Infrastructure.Database.Repositories;

public interface ICartRepository
{
    Task<Cart?> GetCartByIdAsync(int id);
    Task<Cart> CreateCartAsync();
    Task SaveChangesAsync();
}