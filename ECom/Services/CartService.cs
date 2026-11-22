using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.CartDTO;
using ServiceContracts.DTOs.VariantDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IProductService _productService;
        public CartService(ApplicationDbContext dbContext, IProductService productService   )
        {
            _dbContext = dbContext;
            _productService = productService;
        }
        public async Task<CartResponse> CreateCart(Guid? userID, Guid? guestID)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }

            Cart? cart = await _dbContext.Cart.AsNoTracking()
                .FirstOrDefaultAsync(temp => temp.userID == userID && temp.guestID == guestID);

            if (cart == null)
            {
                cart = new Cart { userID = userID, guestID = guestID };
                await _dbContext.Cart.AddAsync(cart);
                await _dbContext.SaveChangesAsync();
            }
            return cart.ConvertToCartResponse();
        }
        public async Task<CartResponse> AddToCart(Guid variantID, Guid? userID, Guid? guestID, int quantity)
        {
            if(quantity < 1)
            {
                throw new ArgumentException("Error! Quantity must be at least 1");
            }
            ProductVariant? variant = await _dbContext.ProductVariant.AsNoTracking().FirstOrDefaultAsync(temp => temp.id == variantID && !temp.isDeleted);
            bool productExists = variant != null && await _dbContext.Product.AsNoTracking().AnyAsync(temp => temp.id == variant.productID && !temp.isDeleted);

            if (variant == null || !productExists)
            {
                throw new InvalidOperationException("This item is no longer available");
            }

            CartResponse cart = await CreateCart(userID, guestID);
            CartItem? existingItem = await _dbContext.CartItem.FirstOrDefaultAsync(temp => temp.cartID == cart.id && temp.productVariantID == variantID);
            int newQuantity = (existingItem?.quantity ?? 0) + quantity;

            if(variant.stock < newQuantity)
            {
                throw new InvalidOperationException($"Error! Only {variant.stock} left in stock");
            }

            if(existingItem == null)
            {
                await _dbContext.CartItem.AddAsync(new CartItem
                {
                    cartID = cart.id,
                    productVariantID = variantID,
                    quantity = quantity
                });
            }
            else
            {
                existingItem.quantity = newQuantity;
            }          
            await _dbContext.SaveChangesAsync();
            return (await GetCart(userID, guestID))!; ;
        }
        public async Task<CartResponse?> GetCart(Guid? userID, Guid? guestID)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }
            Cart? cart = await _dbContext.Cart.AsNoTracking().Include(temp => temp.cartItems).ThenInclude(temp => temp.variant).ThenInclude(temp => temp.product).
                ThenInclude(temp => temp.images.OrderByDescending(temp => temp.isPrimary).ThenBy(temp => temp.id).Take(1))
                .FirstOrDefaultAsync(temp => temp.userID == userID && temp.guestID == guestID);

            if (cart == null)
            {
                return null;
            }
            return cart.ConvertToCartResponse();
        }
        public async Task<CartResponse> ClearCart(Guid? userID, Guid? guestID)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }
            Cart? cart = await _dbContext.Cart.AsNoTracking()
               .FirstOrDefaultAsync(temp => temp.userID == userID && temp.guestID == guestID);

            if(cart == null)
            {
                throw new InvalidOperationException("Error! Cart Could Not be Found");
            }
            await _dbContext.CartItem.Where(temp => temp.cartID == cart.id).ExecuteDeleteAsync();
            return cart.ConvertToCartResponse();
        }
        public async Task<CartResponse> RemoveFromCart(Guid? userID, Guid? guestID, Guid itemID)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }

            Cart? cart = await _dbContext.Cart.AsNoTracking()
                .FirstOrDefaultAsync(temp => temp.userID == userID && temp.guestID == guestID);

            if (cart == null)
            {
                throw new InvalidOperationException("Error! Cart Could Not be Found");
            }
            int rows = await _dbContext.CartItem.Where(temp => temp.id == itemID && temp.cartID == cart.id).ExecuteDeleteAsync();
            if(rows == 0)
            {
                throw new InvalidOperationException("Item not found in your cart");
            }
            return (await GetCart(userID, guestID))!;
        }
        public async Task<CartResponse> UpdateCart(Guid? userID, Guid? guestID, Guid itemID, int newQuantity)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }
            if(newQuantity < 0)
            {
                throw new ArgumentException("Quantity cannot be negative");
            }
            Cart? cart = await _dbContext.Cart.AsNoTracking()
                .FirstOrDefaultAsync(temp => temp.userID == userID && temp.guestID == guestID);

            if (cart == null)
            {
                throw new InvalidOperationException("Error! Cart Could Not be Found");
            }
            CartItem? item = await _dbContext.CartItem.FirstOrDefaultAsync(temp => temp.id == itemID && temp.cartID == cart.id);
            if(item == null)
            {
                throw new InvalidOperationException("Item not found in your cart");
            }
            if (newQuantity == 0)
            {
                _dbContext.Remove(item);
                await _dbContext.SaveChangesAsync();
                return (await GetCart(userID, guestID))!;
            }
            ProductVariant? variant = await _dbContext.ProductVariant.AsNoTracking().FirstOrDefaultAsync(temp => temp.id == item.productVariantID && !temp.isDeleted);
            if(variant == null)
            {
                throw new InvalidOperationException("This item is no longer available");
            }
            if(variant.stock < newQuantity)
            {
                throw new InvalidOperationException($"Only {variant.stock} left in stock");
            }
            item.quantity = newQuantity;
            await _dbContext.SaveChangesAsync();
            return (await GetCart(userID, guestID))!;
        }
        public async Task<decimal> ValidateCart(Guid? userID, Guid? guestID)
        {
            if ((userID == null) == (guestID == null))
            {
                throw new ArgumentException("Provide either a user or a guest ID, not both");
            }
            Cart? cart = await _dbContext.Cart.AsNoTracking()
               .FirstOrDefaultAsync(temp => temp.userID == userID && temp.guestID == guestID);

            if (cart == null)
            {
                throw new InvalidOperationException("Error! Cart Could Not be Found");
            }
            List<CartItem> items = await _dbContext.CartItem.AsNoTracking().Include(temp => temp.variant).ThenInclude(temp => temp.product).Where(temp => temp.cartID == cart.id).ToListAsync();
            if(items.Count == 0)
            {
                throw new InvalidOperationException("Your cart is empty. Add items to your cart before proceeding to checkout.");
            }
            bool hasInvalidItem = items.Any(temp => temp.variant == null || temp.variant.product == null || temp.variant.isDeleted || temp.variant.product.isDeleted || temp.quantity <= 0 ||temp.variant.stock < temp.quantity);
            if (hasInvalidItem)
            {
                throw new InvalidOperationException("You have Unavailable/Out Of Stock products. Please remove them");
            }

            return items.Sum(temp => _productService.GetCurrentPrice(temp.variant.product, temp.quantity) * temp.quantity);
        }
    }
}
