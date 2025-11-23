namespace ShoppingCartService.Features.Cart.Models;

public record AddCartItemRequest
{
    public required int ProductId { get; init; }
    public required string ProductName { get; init; }
    public required int Quantity { get; init; }
    public required decimal Price { get; init; }
}
