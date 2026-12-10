using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.CategoryDTO;
using ServiceContracts.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _dbContext;
        public CategoryService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        //Run a migration, to create uniqueness of a combination of name + isDeleted, to ensure no duplicates
        public async Task<CategoryResponse> AddCategory(string userID, CategoryAddRequest request)
        {
            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Please fill all required fields correctly");
            }
            string name = request.name.Trim().ToLower();
            bool any = await _dbContext.Category.AsNoTracking().AnyAsync(temp => temp.name == name && !temp.isDeleted);
            if (any)
            {
                throw new ArgumentException("Category already exists");
            }
            Category category = request.ConvertToCategory();
            category.name = name;
            category.createdBy = Guid.Parse(userID);

            await _dbContext.AddAsync(category);
            await _dbContext.SaveChangesAsync();

            return category.ConvertToCategoryResponse();
        }
        public async Task<CategoryResponse?> GetCategoryByID(Guid categoryID)
        {
            Category? category = await _dbContext.Category.AsNoTracking().FirstOrDefaultAsync(temp => temp.id == categoryID && !temp.isDeleted);
            if(category == null)
            {
                return null;
            }
            return category.ConvertToCategoryResponse();
        }
        public async Task<bool> DeleteCategory(string userID, Guid categoryID)
        {
            Category? category = await _dbContext.Category.FirstOrDefaultAsync(temp => temp.id == categoryID && !temp.isDeleted);
            if (category == null)
            {
                throw new InvalidOperationException("Error! Category could not be found");
            }
            bool hasProducts = await _dbContext.Product.AsNoTracking().AnyAsync(temp => temp.categoryID == categoryID && !temp.isDeleted);
            if (hasProducts)
            {
                throw new InvalidOperationException("Error! Category cannot be deleted because it references active products");
            }
            category.isDeleted = true;
            category.deletedBy = Guid.Parse(userID);
            category.deletedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<List<CategoryResponse>> GetCategories()
        {
            return await _dbContext.Category.AsNoTracking().Where(temp => !temp.isDeleted).OrderBy(temp => temp.name)
            .Select(temp => new CategoryResponse
            {
                id = temp.id,
                name = temp.name,
                imageUrl = temp.products.Where(product => !product.isDeleted).SelectMany(product => product.images)
                .Where(image => image.isPrimary).Select(image => image.imageUrl).FirstOrDefault()
            }).ToListAsync();     
        }
        public async Task<CategoryResponse> UpdateCategory(string userID, Guid categoryID, CategoryUpdateRequest request)
        {
            request.name = request.name?.Trim().ToLower();
            request.description = request.description?.Trim();

            if(string.IsNullOrWhiteSpace(request.name) && string.IsNullOrWhiteSpace(request.description))
            {
                throw new ArgumentException("Please fill at least 1 field to update category");
            }
            Category? category = await _dbContext.Category.FirstOrDefaultAsync(temp => temp.id == categoryID && !temp.isDeleted);  
            if(category == null)
            {
                throw new InvalidOperationException("Error! Category could not be found");
            }
            if (!string.IsNullOrWhiteSpace(request.name))
            {
                bool duplicate = await _dbContext.Category.AsNoTracking().AnyAsync(temp => temp.name == request.name && !temp.isDeleted && temp.id != categoryID);
                if (duplicate)
                {
                    throw new ArgumentException("Error! A category with same name exists already");
                }
                category.name = request.name;
            }
            if (!string.IsNullOrWhiteSpace(request.description))
            {
                category.description = request.description;
            }
            category.updatedAt = DateTime.UtcNow;
            category.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return category.ConvertToCategoryResponse();
        }
        public async Task<List<CategoryResponse>> GetDeletedCategories()
        {
            List<Category> categories = await _dbContext.Category.AsNoTracking().Where(temp => temp.isDeleted)
                .OrderBy(temp => temp.name).ThenBy(temp => temp.id).ToListAsync();

            return categories.Select(temp => temp.ConvertToCategoryResponse()).ToList();
        }
        public async Task<CategoryResponse> RestoreCategory(string userID, Guid categoryID)
        {
            Category? category = await _dbContext.Category.FirstOrDefaultAsync(temp => temp.id == categoryID && temp.isDeleted);
            if (category == null)
            {
                throw new InvalidOperationException("Error! Category could not be found");
            }
            bool duplicate = await _dbContext.Category.AsNoTracking().AnyAsync(temp => temp.name == category.name && !temp.isDeleted);
            if (duplicate)
            {
                throw new ArgumentException("Error! A category with same name exists already");
            }
            category.isDeleted = false;
            category.deletedAt = null;
            category.deletedBy = null;

            category.updatedAt = DateTime.UtcNow;
            category.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return category.ConvertToCategoryResponse();
        }
    }
}
