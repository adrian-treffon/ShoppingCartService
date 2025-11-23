namespace ShoppingCartService.Infrastructure.Database.Models
{
    public class Cart
    {
        public int Id { get; set; }
        public List<CartItem> Items { get; set; } = [];
    }
}
