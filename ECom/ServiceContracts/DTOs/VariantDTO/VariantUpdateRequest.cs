using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ServiceContracts.DTOs.VariantDTO
{
    public class VariantUpdateRequest
    {
        [StringLength(5)]
        public string? size { get; set; } = string.Empty;

        [StringLength(30)]
        public string? color { get; set; } = string.Empty;
    }
}
