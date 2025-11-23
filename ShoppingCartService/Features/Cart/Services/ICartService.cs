using ShoppingCartService.Features.Cart.Models;

namespace ShoppingCartService.Features.Cart.Services;

public interface ICartService
{
    Task<CartResponse?> GetCartByIdAsync(int id);
    Task<CartResponse> CreateCartAsync();
    Task<bool> AddItemToCartAsync(int cartId, AddCartItemRequest request);
    Task<CartSummary?> GetCartSummaryAsync(int id);
}
