using ShoppingCartService.Features.Cart.Models;
using ShoppingCartService.Infrastructure.Database.Repositories;
using CartEntity = ShoppingCartService.Infrastructure.Database.Models.Cart;
using CartItemEntity = ShoppingCartService.Infrastructure.Database.Models.CartItem;

namespace ShoppingCartService.Features.Cart.Services;

public class CartService(ICartRepository repository) : ICartService
{
    public async Task<CartResponse?> GetCartByIdAsync(int id)
    {
        var cart = await repository.GetCartByIdAsync(id);

        if (cart is null)
        {
            return null;
        }

        return MapToCartResponse(cart);
    }

    public async Task<CartResponse> CreateCartAsync()
    {
        var cart = await repository.CreateCartAsync();
        return MapToCartResponse(cart);
    }

    public async Task<bool> AddItemToCartAsync(int cartId, AddCartItemRequest request)
    {
        var cart = await repository.GetCartByIdAsync(cartId);

        if (cart is null)
        {
            return false;
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
        if (existingItem is not null)
        {
            existingItem.Quantity += request.Quantity;
        }
        else
        {
            var newItem = new CartItemEntity
            {
                ProductId = request.ProductId,
                ProductName = request.ProductName,
                Quantity = request.Quantity,
                Price = request.Price,
                CartId = cartId
            };
            cart.Items.Add(newItem);
        }

        await repository.SaveChangesAsync();
        return true;
    }

    public async Task<CartSummary?> GetCartSummaryAsync(int id)
    {
        var cart = await repository.GetCartByIdAsync(id);

        if (cart is null)
        {
            return null;
        }

        return new CartSummary
        {
            TotalItems = cart.Items.Sum(i => i.Quantity),
            TotalPrice = cart.Items.Sum(i => i.Quantity * i.Price)
        };
    }

    private static CartResponse MapToCartResponse(CartEntity cart)
    {
        return new CartResponse
        {
            Id = cart.Id,
            Items = [.. cart.Items.Select(item => new CartItemResponse
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                Price = item.Price
            })]
        };
    }
}
