using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ArtGalleryApi.Data;
using ArtGalleryApi.Models;

namespace ArtGalleryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetCart()
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var cartItems = _context.CartItems
                .Where(c => c.UserId == userId)
                .Include(c => c.Artwork)
                .ToList();
            return Ok(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart([FromBody] AddToCartRequest request)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var artwork = _context.Artworks.Find(request.ArtworkId);
            if (artwork == null) return NotFound("Artwork not found");

            var existingItem = _context.CartItems.FirstOrDefault(c => c.UserId == userId && c.ArtworkId == request.ArtworkId);
            if (existingItem != null)
            {
                existingItem.Quantity += request.Quantity;
            }
            else
            {
                var cartItem = new CartItem
                {
                    UserId = userId,
                    ArtworkId = request.ArtworkId,
                    Quantity = request.Quantity
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return Ok("Added to cart");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCartItem(int id, [FromBody] UpdateCartRequest request)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var cartItem = _context.CartItems.FirstOrDefault(c => c.Id == id && c.UserId == userId);
            if (cartItem == null) return NotFound();

            cartItem.Quantity = request.Quantity;
            await _context.SaveChangesAsync();
            return Ok(cartItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveFromCart(int id)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var cartItem = _context.CartItems.FirstOrDefault(c => c.Id == id && c.UserId == userId);
            if (cartItem == null) return NotFound();

            _context.CartItems.Remove(cartItem);
            await _context.SaveChangesAsync();
            return Ok("Removed from cart");
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
        {
            var userId = int.Parse(User.FindFirst("sub")?.Value);
            var cartItems = _context.CartItems.Where(c => c.UserId == userId).Include(c => c.Artwork).ToList();
            if (!cartItems.Any()) return BadRequest("Cart is empty");

            var order = new Order
            {
                UserId = userId,
                TotalAmount = cartItems.Sum(c => c.Artwork.Price * c.Quantity),
                ShippingAddress = request.ShippingAddress,
                Status = "Pending"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ArtworkId = item.ArtworkId,
                    Quantity = item.Quantity,
                    Price = item.Artwork.Price
                };
                _context.OrderItems.Add(orderItem);
            }

            _context.CartItems.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return Ok(new { OrderId = order.Id, Message = "Order placed successfully" });
        }
    }

    public class AddToCartRequest
    {
        public int ArtworkId { get; set; }
        public int Quantity { get; set; } = 1;
    }

    public class UpdateCartRequest
    {
        public int Quantity { get; set; }
    }

    public class CheckoutRequest
    {
        public string? ShippingAddress { get; set; }
    }
}