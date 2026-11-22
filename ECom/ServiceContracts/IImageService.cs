using ServiceContracts.DTOs.ImageDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IImageService
    {
        Task<ImageResponse> AddImage(ImageAddRequest request);
        Task<bool> DeleteImage(Guid imageID);
    }
}
