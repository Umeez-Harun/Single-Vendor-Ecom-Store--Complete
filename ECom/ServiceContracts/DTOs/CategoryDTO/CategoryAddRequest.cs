using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.CategoryDTO
{
    public class CategoryAddRequest
    {
        [Required]
        public string name { get; set; } = string.Empty;

        [Required]
        public string description { get; set; } = string.Empty;

        public Category ConvertToCategory()
        {
            return new Category
            {
                name = name,
                description = description,
            };
        }
    }
}
