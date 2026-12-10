using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.CategoryDTO
{
    public class CategoryResponse
    {
        public Guid id { get; set; }
        public string name { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public string? imageUrl { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime? updatedAt { get; set; }
        public DateTime? deletedAt { get; set; }
        public Guid? createdBy { get; set; }
        public Guid? updatedBy { get; set; }
        public Guid? deletedBy { get; set; }
        public bool isDeleted { get; set; }
    }
    public static class CategoryExtension
    {
        public static CategoryResponse ConvertToCategoryResponse(this Category category)
        {
            return new CategoryResponse
            {
                id = category.id,
                name = category.name,
                description = category.description,
                createdAt = category.createdAt,
                createdBy = category.createdBy,
                updatedBy = category.updatedBy,
                updatedAt = category.updatedAt,
                deletedAt = category.deletedAt,
                deletedBy = category.deletedBy,
                isDeleted = category.isDeleted,
            };
        }
    }
}
