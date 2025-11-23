namespace ShoppingCartService.Features.Cart.Models;

public record CartSummary
{
    public int TotalItems { get; init; }
    public decimal TotalPrice { get; init; }
}
