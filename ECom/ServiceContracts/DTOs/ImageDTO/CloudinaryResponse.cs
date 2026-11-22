using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts.DTOs.ImageDTO
{
    public class CloudinaryResponse
    {
        public string public_id { get; set; } = string.Empty;
        public string secure_url { get; set; } = string.Empty;
    }
}
