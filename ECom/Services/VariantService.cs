using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.VariantDTO;
using ServiceContracts.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class VariantService: IVariantService
    {
        private readonly ApplicationDbContext _dbContext;
        public VariantService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<VariantResponse> AddVariant(string userID, VariantAddRequest request)
        {
            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Error! Please fill required field correctly");
            }
            bool exists = await _dbContext.Product.AsNoTracking().AnyAsync(temp => temp.id == request.productID && !temp.isDeleted);
            if (!exists)
            {
                throw new InvalidOperationException("Error! Product Does not exist");
            }
            bool duplicate = await _dbContext.ProductVariant.AsNoTracking().AnyAsync(temp => temp.productID == request.productID && temp.color == request.color
            && temp.size == request.size && !temp.isDeleted);
            if (duplicate)
            {
                throw new InvalidOperationException("Error! This size and color already exist for the product");
            }

            request.size = request.size.Trim().ToUpper();
            request.color = request.color.Trim().ToLower();

            ProductVariant variant = request.ConvertToVariant();

            variant.createdAt = DateTime.UtcNow;
            variant.createdBy = Guid.Parse(userID);

            await _dbContext.AddAsync(variant);
            await _dbContext.SaveChangesAsync();

            return variant.ConvertToVariantResponse();
        }
        public async Task<VariantResponse?> GetVariantByID(Guid variantID)
        {
            ProductVariant? variant = await _dbContext.ProductVariant.AsNoTracking().FirstOrDefaultAsync(temp => temp.id == variantID && !temp.isDeleted);
            if(variant == null)
            {
                return null;
            }
            return variant.ConvertToVariantResponse();
        }
        public async Task<bool> DeleteVariant(string userID, Guid variantID)
        {
            ProductVariant? variant = await _dbContext.ProductVariant.FirstOrDefaultAsync(temp => temp.id == variantID && !temp.isDeleted);
            if(variant == null)
            {
                throw new InvalidOperationException("Error! Variant cannot be Found");
            }
            variant.isDeleted = true;
            variant.deletedAt = DateTime.UtcNow;
            variant.deletedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<VariantResponse> RestoreVariant(string userID, Guid variantID)
        {
            ProductVariant? variant = await _dbContext.ProductVariant.FirstOrDefaultAsync(temp => temp.id == variantID && temp.isDeleted);
            if (variant == null)
            {
                throw new InvalidOperationException("Error! Deleted variant cannot be found");
            }
            bool productIsActive = await _dbContext.Product.AsNoTracking().AnyAsync(temp => temp.id == variant.productID && !temp.isDeleted);
            if (!productIsActive)
            {
                throw new InvalidOperationException("Error! Product is deleted. Restore the product first");
            }
            bool duplicate = await _dbContext.ProductVariant.AsNoTracking().AnyAsync(temp => temp.productID == variant.productID && temp.size == variant.size
            && temp.color == variant.color && !temp.isDeleted);
            if (duplicate)
            {
                throw new InvalidOperationException("Error! An active variant with the same size and color already exists");
            }
            variant.isDeleted = false;
            variant.deletedAt = null;
            variant.deletedBy = null;

            variant.updatedAt = DateTime.UtcNow;
            variant.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return variant.ConvertToVariantResponse();
        }
        public async Task<VariantResponse> RestockVariant(string userID, Guid variantID, int quantity)
        {
            if(quantity <= 0)
            {
                throw new ArgumentException("Error! Quantity must be greater than 0");
            }
            ProductVariant? variant = await _dbContext.ProductVariant.FirstOrDefaultAsync(temp => temp.id == variantID && !temp.isDeleted);
            if (variant == null)
            {
                throw new InvalidOperationException("Error! Variant cannot be Found");
            }
            variant.stock += quantity;
            variant.updatedAt = DateTime.UtcNow;
            variant.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return variant.ConvertToVariantResponse();
        }
        public async Task<bool> IncreaseStock(Guid variantID, int quantity)
        {
            if(quantity <= 0)
            {
                throw new ArgumentException("Error! Quantity must be greater than 0");
            }
            ProductVariant? variant = await _dbContext.ProductVariant.FirstOrDefaultAsync(temp => temp.id == variantID);
            if (variant == null)
            {
                throw new InvalidOperationException("Error! Variant cannot be Found");
            }
            variant.stock += quantity;
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<bool> DecreaseStock(Guid variantID, int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Error! Quantity must be greater than 0");
            }
            ProductVariant? variant = await _dbContext.ProductVariant.FirstOrDefaultAsync(temp => temp.id == variantID && !temp.isDeleted);
            if (variant == null)
            {
                throw new InvalidOperationException("Error! Variant cannot be Found");
            }
            if(variant.stock < quantity)
            {
                throw new InvalidOperationException("Error! Order Quantity exceeds the current stock");
            }
            variant.stock -= quantity;
            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<VariantResponse> UpdateVariant(string userID, Guid variantID, VariantUpdateRequest request)
        {
            if(string.IsNullOrWhiteSpace(request.color) && string.IsNullOrWhiteSpace(request.size))
            {
                throw new ArgumentException("Error! Please fill at least 1 field");
            }
            ProductVariant? variant = await _dbContext.ProductVariant.FirstOrDefaultAsync(temp => temp.id == variantID && !temp.isDeleted);
            if (variant == null)
            {
                throw new InvalidOperationException("Error! Variant cannot be Found");
            }
            if (!string.IsNullOrWhiteSpace(request.color))
            {
                request.color = request.color.Trim().ToLower();
                variant.color = request.color;
            }
            if (!string.IsNullOrWhiteSpace(request.size))
            {
                request.size = request.size.Trim().ToUpper();
                variant.size = request.size;
            }

            bool duplicate = await _dbContext.ProductVariant.AsNoTracking().AnyAsync(temp => temp.color == variant.color && temp.size == variant.size && temp.id != variant.id && temp.productID == variant.productID && !temp.isDeleted);
            if (duplicate)
            {
                throw new InvalidOperationException("Error! Variant of the same product has same properties");
            }
            variant.updatedAt = DateTime.UtcNow;
            variant.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return variant.ConvertToVariantResponse();
        }
    }
}
