using ServiceContracts.DTOs.VariantDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IVariantService
    {
        Task<VariantResponse> AddVariant(string userID, VariantAddRequest request);
        Task<VariantResponse?> GetVariantByID(Guid variantID);
        Task<bool> DeleteVariant(string userID, Guid variantID);
        Task<VariantResponse> RestoreVariant(string userID, Guid variantID);
        Task<VariantResponse> RestockVariant(string userID, Guid variantID, int quantity);
        Task<bool> IncreaseStock(Guid variantID, int quantity);
        Task<bool> DecreaseStock(Guid variantID, int quantity);
        Task<VariantResponse> UpdateVariant(string userID, Guid variantID,VariantUpdateRequest request);
    }
}
