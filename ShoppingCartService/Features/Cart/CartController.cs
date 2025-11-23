using Microsoft.AspNetCore.Mvc;
using ShoppingCartService.Features.Cart.Models;
using ShoppingCartService.Features.Cart.Services;

namespace ShoppingCartService.Features.Cart
{
    [ApiController]
    [Route("[controller]")]
    public class CartController(ICartService cartService) : ControllerBase
    {
        [HttpGet("{id}")]
        [ProducesResponseType<CartResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<CartResponse?> GetCart(int id)
        {
            var cart = await cartService.GetCartByIdAsync(id);
            
            if (cart is null)
            {
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                return null;
            }

            return cart;
        }

        [HttpPost]
        [ProducesResponseType<CartResponse>(StatusCodes.Status201Created)]
        public async Task<CartResponse> CreateCart()
        {
            var cart = await cartService.CreateCartAsync();
            
            HttpContext.Response.StatusCode = StatusCodes.Status201Created;
            HttpContext.Response.Headers.Location = $"/Cart/{cart.Id}";
            
            return cart;
        }

        [HttpPost("{id}/items")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task AddItemToCart(int id, [FromBody] AddCartItemRequest request)
        {
            var success = await cartService.AddItemToCartAsync(id, request);

            if (!success)
            {
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            HttpContext.Response.StatusCode = StatusCodes.Status204NoContent;
        }

        [HttpGet("{id}/summary")]
        [ProducesResponseType<CartSummary>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<CartSummary?> GetCartSummary(int id)
        {
            var summary = await cartService.GetCartSummaryAsync(id);

            if (summary is null)
            {
                HttpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                return null;
            }

            return summary;
        }
    }
}
