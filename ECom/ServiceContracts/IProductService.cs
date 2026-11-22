using Entities;
using ServiceContracts.DTOs.ProductDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IProductService
    {
        Task<ProductResponse> AddProduct(string userID, ProductAddRequest request);
        Task<ProductResponse?> GetProductByID(Guid productID);
        Task<List<ProductResponse>> GetProducts(int page);
        Task<List<ProductResponse>> GetDeletedProducts(int page);
        Task<ProductResponse> SetOffer(string userID, Guid productID,  ProductOfferRequest request);
        Task<ProductResponse> RemoveOffer(string userID, Guid productID);
        Task<bool> DeleteProduct(string userID,  Guid productID);
        Task<ProductResponse> RestoreProduct(string userID, Guid productID);
        Task<List<ProductResponse>> searchProduct();
        Task<ProductResponse> UpdateProduct(string userID, Guid productID, ProductUpdateRequest request);
        decimal GetCurrentPrice(Product product, int quantity);
    }
}
