using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.StoreSettingsDTO;
using ServiceContracts.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class SettingsService : ISettingsService
    {
        private readonly ApplicationDbContext _dbContext;
        public SettingsService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<StoreResponse> ConfigureStore(string userID, StoreAddRequest request)
        {
            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Error! Please Fill in all required fields");
            }
            if(request.shippingWithinCity <= 0 || request.shippingWithinCountry <= 0 || request.shippingOutsideCountry <= 0)
            {
                throw new ArgumentException("Error! Please ensure shipping prices are greater than 0");
            }
            if(request.shippingWithinCity > request.shippingWithinCountry || request.shippingWithinCountry > request.shippingOutsideCountry || request.shippingWithinCity > request.shippingOutsideCountry)
            {
                throw new ArgumentException("Error! Please ensure that Shipping charges are filled correctly");
            }
            StoreSettings settings = await _dbContext.StoreSettings.FirstAsync();

            settings.storeName = request.storeName;
            settings.email = request.email;
            settings.phoneNo = request.phoneNo;
            settings.country = request.country;
            settings.city = request.city;
            settings.shippingWithinCity = request.shippingWithinCity;
            settings.shippingWithinCountry = request.shippingWithinCountry;
            settings.shippingOutsideCountry = request.shippingOutsideCountry;
            settings.updatedAt = DateTime.UtcNow;
            settings.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return settings.ConvertToStoreResponse();
        }
        public async Task<StoreResponse> UpdateShippingCharges(string userID, ShippingChargesUpdateRequest request)
        {
            if(request.shippingWithinCity == null && request.shippingWithinCountry == null && request.shippingOutsideCountry == null)
            {
                throw new ArgumentException("Please Provide at least 1 field");
            }
            if ((request.shippingWithinCity.HasValue && request.shippingWithinCity < 0) || (request.shippingWithinCountry.HasValue && request.shippingWithinCountry < 0)|| (request.shippingOutsideCountry.HasValue && request.shippingOutsideCountry < 0))
            {
                throw new ArgumentException("Shipping charges cannot be negative");
            }
            StoreSettings settings = await _dbContext.StoreSettings.FirstAsync();
            if(request.shippingWithinCity != null && request.shippingWithinCity >= 0)
            {
                settings.shippingWithinCity = request.shippingWithinCity.Value;
            }
            if (request.shippingWithinCountry != null && request.shippingWithinCountry >= 0)
            {
                settings.shippingWithinCountry = request.shippingWithinCountry.Value;
            }
            if (request.shippingOutsideCountry != null && request.shippingOutsideCountry >= 0)
            {
                settings.shippingOutsideCountry = request.shippingOutsideCountry.Value;
            }

            if (settings.shippingWithinCity > settings.shippingWithinCountry || settings.shippingWithinCountry > settings.shippingOutsideCountry || settings.shippingWithinCity > settings.shippingOutsideCountry)
            {
                throw new ArgumentException("Error! Please ensure that Shipping charges are filled correctly");
            }
            settings.updatedAt = DateTime.UtcNow;
            settings.updatedBy = Guid.Parse(userID);

            await _dbContext.SaveChangesAsync();
            return settings.ConvertToStoreResponse();
        }
        public async Task<StoreResponse> GetStoreSettings()
        {
            return (await _dbContext.StoreSettings.AsNoTracking().FirstAsync()).ConvertToStoreResponse();
        }
    }
}
