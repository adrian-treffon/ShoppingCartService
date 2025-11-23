namespace ShoppingCartService.Features.Cart.Models;

public record CartResponse
{
    public required int Id { get; init; }
    public required List<CartItemResponse> Items { get; init; }
}

public record CartItemResponse
{
    public required int Id { get; init; }
    public required int ProductId { get; init; }
    public required string ProductName { get; init; }
    public required int Quantity { get; init; }
    public required decimal Price { get; init; }
}
