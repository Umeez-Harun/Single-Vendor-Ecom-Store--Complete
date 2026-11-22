using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.CategoryDTO
{
    public class CategoryUpdateRequest
    {
        public string? name {  get; set; }
        public string? description { get; set; }
    }
}
