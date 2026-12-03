using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.ImageDTO;
using ServiceContracts.Helper;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Services
{
    public class ImageService: IImageService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ICloudinaryService _cloudinaryService;

        public ImageService(ApplicationDbContext dbContext, ICloudinaryService cloudinaryService    )
        {
            _dbContext = dbContext;
            _cloudinaryService = cloudinaryService;
        }

        public async Task<ImageResponse> AddImage(ImageAddRequest request)
        {
            bool isValid = InputValidator.validateInput( request );
            if (!isValid)
            {
                throw new ArgumentException("Error! Please fill all required fields correctly");
            }
            if(request.image.Length > 5 * 1024 * 1024 )
            {
                throw new ArgumentException("Image cannot exceed 5 MB.");           
            }
            if(request.image.Length == 0)
            {
                throw new ArgumentException("Image must be between 1 byte and 5 MB");         
            }
            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
            string[] allowedTypes = { "image/jpeg", "image/png", "image/webp" };
            string extension = Path.GetExtension(request.image.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension) || !allowedTypes.Contains(request.image.ContentType))
            {
                throw new ArgumentException("Error! Only JPEG, PNG or WebP images are allowed");
            }

            Product? existingProduct = await _dbContext.Product.Include(temp => temp.images).FirstOrDefaultAsync(temp => temp.id == request.productID && !temp.isDeleted);
            if (existingProduct == null)
            {
                throw new InvalidOperationException("Error! Product Not Found");
            }
            int count = existingProduct.images.Count;
            if(count >= 10)
            {
                throw new InvalidOperationException("Error! The product has 10 images, Please remove some first");
            }
            bool makePrimary = count == 0 || request.isPrimary;
            if (makePrimary)
            {
                ProductImage? currentPrimary = existingProduct.images.FirstOrDefault(temp => temp.isPrimary);
                if (currentPrimary != null)
                {
                    currentPrimary.isPrimary = false;
                }
            }
            ProductImage image = request.ConvertToImage();
            CloudinaryResponse response = await _cloudinaryService.UploadImage(request.image);
            image.publicID = response.public_id;
            image.imageUrl = response.secure_url;
            image.isPrimary = makePrimary;
            try
            {
                await _dbContext.ProductImage.AddAsync(image);
                await _dbContext.SaveChangesAsync();
            }
            catch
            {
                await _cloudinaryService.DeleteImage(response.public_id);
                throw;
            }
            return image.ConvertToImageResponse();
        }
        public async Task<bool> DeleteImage(Guid imageID)
        {
            ProductImage? image = await _dbContext.ProductImage.FirstOrDefaultAsync(temp => temp.id == imageID); 
            if(image == null)
            {
                throw new InvalidOperationException("Error! Image Not Found");
            }
            bool isDeleted = await _cloudinaryService.DeleteImage(image.publicID);
            if (!isDeleted)
            {
                throw new InvalidOperationException("Error! Image Could not be deleted");
            }
            _dbContext.ProductImage.Remove(image);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
