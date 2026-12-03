using ServiceContracts.DTOs.StoreSettingsDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface ISettingsService
    {
        Task<StoreResponse> ConfigureStore(string userID, StoreAddRequest request);
        Task<StoreResponse> UpdateShippingCharges(string userID, ShippingChargesUpdateRequest request);
        Task<StoreResponse> GetStoreSettings();
    }
}
