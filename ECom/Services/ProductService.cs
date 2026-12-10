using Azure.Core;
using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.ProductDTO;
using ServiceContracts.Enums;
using ServiceContracts.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _dbContext;

        public ProductService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ProductResponse> AddProduct(string userID, ProductAddRequest request)
        {
            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Error! Please fill the required fields correctly");
            }
            if(request.wholeSalePrice > request.unitPrice)
            {
                throw new ArgumentException("Error! WholeSale Price is greater than Retail Price");
            }
            bool categoryExists = await _dbContext.Category.AsNoTracking().AnyAsync(temp => temp.id == request.categoryID && !temp.isDeleted);
            if (!categoryExists)
            {
                throw new InvalidOperationException("Error! Selected Category cannot be found");
            }
            request.name = request.name.Trim();
            request.description = request.description.Trim();

            Product product = request.ConvertToProduct();
            product.createdAt = DateTime.UtcNow;
            product.createdBy = Guid.Parse(userID);

            await _dbContext.Product.AddAsync(product);
            await _dbContext.SaveChangesAsync();
            return product.ConvertToProductResponse();
        }
        public async Task<ProductResponse> SetOffer(string userID, Guid productID, ProductOfferRequest request)
        {
            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Error! Please fill the required fields correctly");
            }
            if (request.offerStart > request.offerEnd)
            {
                throw new ArgumentException("Error! Offer End date cannot be before it can start");
            }
            if(request.offerStart < DateOnly.FromDateTime(DateTime.UtcNow))
            {
                throw new ArgumentException("Error! Offer dates cannot be in the past");
            }
            Product? product = await _dbContext.Product.FirstOrDefaultAsync(temp => temp.id == productID && !temp.isDeleted);
            if(product == null)
            {
                throw new InvalidOperationException("Error! Product cannot be found");
            }
            if(request.salePrice >= product.unitPrice)
            {
                throw new ArgumentException("Error! Sale price must be lower than the retail price");
            }
            if(request.salePrice <= product.wholeSalePrice)
            {
                throw new ArgumentException("Error! Sale price cannot be lower than the wholesale price");
            }
            product.offerStart = request.offerStart;
            product.offerEnd = request.offerEnd;
            product.salePrice = request.salePrice;

            product.updatedAt = DateTime.UtcNow;
            product.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return product.ConvertToProductResponse();
        }
        public async Task<ProductResponse> RemoveOffer(string userID, Guid productID)
        {
            Product? product = await _dbContext.Product.FirstOrDefaultAsync(temp => temp.id == productID && !temp.isDeleted);
            if (product == null)
            {
                throw new InvalidOperationException("Error! Product cannot be found");
            }
            product.offerStart = null;
            product.offerEnd = null;
            product.salePrice = null;

            product.updatedAt = DateTime.UtcNow;
            product.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return product.ConvertToProductResponse();
        }
        public async Task<List<ProductResponse>> GetProducts(Guid categoryID, int page,ProductSearchRequest request)
        {
            page = Math.Max(1, page);
            int pageSize = 24;
            DateOnly today = DateOnly.FromDateTime(DateTime.UtcNow);

            IQueryable<Product> query = _dbContext.Product.AsNoTracking().Where(temp => !temp.isDeleted && temp.categoryID == categoryID);
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(temp => temp.name.Contains(request.SearchTerm));
            }

            if (request.PriceDescending)
            {
                query = query.OrderByDescending(temp => temp.salePrice != null && temp.offerStart <= today && temp.offerEnd >= today ?
                temp.salePrice : temp.unitPrice).ThenByDescending(temp => temp.createdAt).ThenBy(temp => temp.id);
            }
            else
            {
                query = query.OrderByDescending(temp => temp.createdAt).ThenBy(temp => temp.id);
            }
            query = query.Include(temp => temp.images.Where(image => image.isPrimary).OrderBy(image => image.id).Take(1));
            return await query.Skip((page - 1) * pageSize).Take(pageSize).Select(temp => temp.ConvertToProductResponse()).ToListAsync();
        }
        public async Task<ProductResponse?> GetProductByID(Guid productID)
        {
            Product? product = await _dbContext.Product.AsNoTracking()
                .Include(temp => temp.variants.Where(temp => !temp.isDeleted)).Include(temp => temp.images)
                .FirstOrDefaultAsync(temp => temp.id == productID && !temp.isDeleted);
            if(product == null)
            {
                return null;
            }
            return product.ConvertToProductResponse();
        }
        public async Task<bool> DeleteProduct(string userID, Guid productID)
        {
            Product? product = await _dbContext.Product.FirstOrDefaultAsync(temp => temp.id == productID && !temp.isDeleted);
            if (product == null)
            {
                throw new InvalidOperationException("Error! Product cannot be found");
            }
            product.isDeleted = true;
            product.deletedAt = DateTime.UtcNow;
            product.deletedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<List<ProductResponse>> GetDeletedProducts(int page)
        {
            page = Math.Max(1, page);
            int pageSize = 10;
            return await _dbContext.Product.AsNoTracking().Where(temp => temp.isDeleted).OrderBy(temp => temp.deletedAt).ThenBy(temp => temp.id).
                Skip((page - 1) * pageSize).Take(pageSize).Select(temp => temp.ConvertToProductResponse()).ToListAsync();
        }
        public async Task<ProductResponse> RestoreProduct(string userID, Guid productID)
        {
            Product? product = await _dbContext.Product.FirstOrDefaultAsync(temp => temp.id == productID && temp.isDeleted);
            if (product == null)
            {
                throw new InvalidOperationException("Error! Deleted product cannot be found");
            }
            bool categoryIsActive = await _dbContext.Category.AsNoTracking().AnyAsync(temp => temp.id == product.categoryID && !temp.isDeleted);
            if (!categoryIsActive)
            {
                throw new InvalidOperationException("Error! Product's category is deleted. Restore it");
            }
            product.isDeleted = false;
            product.deletedAt = null;
            product.deletedBy = null;

            product.updatedAt = DateTime.UtcNow;
            product.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return product.ConvertToProductResponse();
        }
        public async Task<ProductResponse> UpdateProduct(string userID, Guid productID, ProductUpdateRequest request)
        {
            if(String.IsNullOrWhiteSpace(request.name) && String.IsNullOrWhiteSpace(request.description) && request.unitPrice == null
                && request.wholeSalePrice == null && request.categoryID == null)
            {
                throw new ArgumentException("Error! Please provide at least 1 field to update product");
            }
            Product? product = await _dbContext.Product.FirstOrDefaultAsync(temp => temp.id == productID && !temp.isDeleted);
            if (product == null)
            {
                throw new InvalidOperationException("Error! Product cannot be found");
            }
            if (!String.IsNullOrWhiteSpace(request.name))
            {
                request.name = request.name.Trim();
                product.name = request.name;
            }
            if (!String.IsNullOrWhiteSpace(request.description))
            {
                request.description = request.description.Trim();
                product.description = request.description;
            }
            
            if (request.unitPrice != null)
            {
                if (product.salePrice != null && product.offerEnd >= DateOnly.FromDateTime(DateTime.UtcNow))
                {
                    throw new InvalidOperationException("Error! Product Prices cannot be changed in the Middle of a Sale. Remove the Sale first");
                }
                product.unitPrice = request.unitPrice.Value;
            }
            if(request.wholeSalePrice != null)
            {
                if (product.salePrice != null && product.offerEnd >= DateOnly.FromDateTime(DateTime.UtcNow))
                {
                    throw new InvalidOperationException("Error! Product Prices cannot be changed in the Middle of a Sale. Remove the Sale first");
                }
                product.wholeSalePrice = request.wholeSalePrice.Value;
            }
            if(request.categoryID != null)
            {
                bool isValid = await _dbContext.Category.AsNoTracking().AnyAsync(temp => temp.id == request.categoryID && !temp.isDeleted);
                if (!isValid)
                {
                    throw new InvalidOperationException("Error! Selected Category cannot be found");
                }
                product.categoryID = request.categoryID.Value;
            }
            if(product.unitPrice < product.wholeSalePrice)
            {
                throw new ArgumentException("Error! WholeSale Price is greater than Retail Price");
            }

            product.updatedAt = DateTime.UtcNow;
            product.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return product.ConvertToProductResponse();
        }
        public decimal GetCurrentPrice(Product product, int quantity)
        {
            if (quantity > 10)
            {
                return product.wholeSalePrice;
            }
            if (product.salePrice != null && product.offerStart <= DateOnly.FromDateTime(DateTime.UtcNow) && product.offerEnd >= DateOnly.FromDateTime(DateTime.UtcNow))
            {
                return product.salePrice.Value;
            }
            return product.unitPrice;
        }
    }
}
