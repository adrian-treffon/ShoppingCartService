using Microsoft.EntityFrameworkCore;
using ShoppingCartService.Infrastructure.Database.Models;

namespace ShoppingCartService.Infrastructure.Database.Repositories;

public class CartRepository(ShoppingCartContext context) : ICartRepository
{
    public async Task<Cart?> GetCartByIdAsync(int id)
    {
        return await context.Carts
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Cart> CreateCartAsync()
    {
        var cart = new Cart();
        context.Carts.Add(cart);
        await context.SaveChangesAsync();
        return cart;
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}