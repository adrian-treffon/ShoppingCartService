using Microsoft.EntityFrameworkCore;
using ShoppingCartService.Infrastructure.Database.Models;

namespace ShoppingCartService.Infrastructure.Database
{
    public class ShoppingCartContext(DbContextOptions<ShoppingCartContext> options) : DbContext(options)
    {
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cart>()
                .HasMany(c => c.Items)
                .WithOne(i => i.Cart)
                .HasForeignKey(i => i.CartId);
        }
    }
}
