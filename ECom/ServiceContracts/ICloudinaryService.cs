using Microsoft.AspNetCore.Http;
using ServiceContracts.DTOs.ImageDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface ICloudinaryService
    {
        Task<CloudinaryResponse> UploadImage(IFormFile image);
        Task<bool> DeleteImage(string publicID);
    }
}
