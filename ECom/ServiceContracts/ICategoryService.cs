using ServiceContracts.DTOs.CategoryDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface ICategoryService
    {
        Task<CategoryResponse> AddCategory(string userID, CategoryAddRequest request);
        Task<CategoryResponse?> GetCategoryByID(Guid categoryID);
        Task<bool> DeleteCategory(string userID, Guid categoryID);
        Task<List<CategoryResponse>> GetCategories();
        Task<CategoryResponse> UpdateCategory(string userID, Guid categoryID,  CategoryUpdateRequest request);
        Task<List<CategoryResponse>> GetDeletedCategories();
        Task<CategoryResponse> RestoreCategory(string userID, Guid categoryID);
    }
}
