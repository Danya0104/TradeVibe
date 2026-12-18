using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using TradeVibe.API.Models;
using TradeVibe.Data;

namespace TradeVibe.Data
{
    public class ShoppingCart
    {
        private readonly AppDbContext _context;
        private readonly ISession _session;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public const string CartSessionKey = "CartId";

        public ShoppingCart(
            AppDbContext context,
            ISession session,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _session = session;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Returns the current cart ID from session (creates one if missing).
        /// </summary>
        public string GetCartId()
        {
            if (_session.GetString(CartSessionKey) == null)
            {
                var newId = Guid.NewGuid().ToString();
                _session.SetString(CartSessionKey, newId);
                return newId;
            }
            return _session.GetString(CartSessionKey)!;
        }

        /// <summary>
        /// Adds a product to the session cart, persisting the Cart and CartItem rows.
        /// </summary>
        public async Task AddToCartAsync(int productId, int quantity = 1)
        {
            var cartId = GetCartId();
            var cart = await GetOrCreateCartAsync(cartId);

            var existing = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cart.CartId && ci.ProductId == productId);

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                var product = await _context.Products.FindAsync(productId)
                    ?? throw new KeyNotFoundException("Product not found.");

                _context.CartItems.Add(new CartItem
                {
                    CartId = cart.CartId,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = product.DiscountPrice ?? product.BasePrice,
                    CreatedAt = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Removes an item from the session cart.
        /// </summary>
        public async Task RemoveFromCartAsync(int productId)
        {
            var cartId = GetCartId();
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.SessionId == cartId);
            if (cart == null) return;

            var item = await _context.CartItems
                .FirstOrDefaultAsync(ci => ci.CartId == cart.CartId && ci.ProductId == productId);

            if (item != null)
            {
                _context.CartItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Returns all items in the session cart.
        /// </summary>
        public async Task<List<CartItem>> GetCartItemsAsync()
        {
            var cartId = GetCartId();
            var cart = await _context.Carts
                .Include(c => c.CartItems).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.SessionId == cartId);

            return cart?.CartItems.ToList() ?? new List<CartItem>();
        }

        /// <summary>
        /// Merges a guest cart (by session cart id) into the logged-in user's cart.
        /// Called during web login.
        /// </summary>
        public async Task MergeCartWithUser(string userId, string guestCartId)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(guestCartId))
                return;

            var guestCart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.SessionId == guestCartId);

            if (guestCart == null || !guestCart.CartItems.Any())
                return;

            // Find or create the user's persistent cart
            var userCart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId.ToString() == userId);

            if (userCart == null)
            {
                userCart = new Cart
                {
                    UserId = Int32.Parse(userId),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                _context.Carts.Add(userCart);
                await _context.SaveChangesAsync();
            }

            foreach (var guestItem in guestCart.CartItems)
            {
                var existing = userCart.CartItems
                    .FirstOrDefault(i => i.ProductId == guestItem.ProductId);

                if (existing != null)
                {
                    existing.Quantity += guestItem.Quantity;
                }
                else
                {
                    userCart.CartItems.Add(new CartItem
                    {
                        ProductId = guestItem.ProductId,
                        Quantity = guestItem.Quantity,
                        UnitPrice = guestItem.UnitPrice,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }

            // Remove guest cart + items
            _context.CartItems.RemoveRange(guestCart.CartItems);
            _context.Carts.Remove(guestCart);
            _session.Remove(CartSessionKey);

            userCart.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Clears the session cart.
        /// </summary>
        public async Task ClearCartAsync()
        {
            var cartId = GetCartId();
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.SessionId == cartId);

            if (cart != null)
            {
                _context.CartItems.RemoveRange(cart.CartItems);
                _context.Carts.Remove(cart);
                await _context.SaveChangesAsync();
            }

            _session.Remove(CartSessionKey);
        }

        // ---------- PRIVATE HELPERS ----------

        private async Task<Cart> GetOrCreateCartAsync(string cartId)
        {
            var cart = await _context.Carts.FirstOrDefaultAsync(c => c.SessionId == cartId);
            if (cart != null) return cart;

            cart = new Cart
            {
                SessionId = cartId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            _context.Carts.Add(cart);
            await _context.SaveChangesAsync();
            return cart;
        }
    }
}