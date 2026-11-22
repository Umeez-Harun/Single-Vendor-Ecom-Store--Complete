using Entities;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTOs.AddressDTO;
using ServiceContracts.Enums;
using ServiceContracts.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services
{
    public class AddressService: IAddressService
    {
        private readonly ApplicationDbContext _dbContext;
        public AddressService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<AddressResponse> AddAddress(Guid? userID, AddressAddRequest request)
        {
            request.country = request.country?.Trim() ?? string.Empty;
            request.city = request.city?.Trim() ?? string.Empty;
            request.street = request.street?.Trim() ?? string.Empty;
            request.fullName = request.fullName?.Trim() ?? string.Empty;
            request.postalCode = request.postalCode?.Trim();

            bool isValid = InputValidator.validateInput(request);
            if (!isValid)
            {
                throw new ArgumentException("Error! Please fill all required fields correctly");
            }
            if (!Enum.TryParse<Country>(request.country, true, out Country country) || !Enum.IsDefined(country))
            {
                throw new ArgumentException("Sorry, we don't currently deliver to the address you provided.");
            }

            request.country = country.ToString();

            Address address = request.ConvertToAddress();
            address.userID = userID;
            address.createdBy = userID;

            await _dbContext.Address.AddAsync(address);
            await _dbContext.SaveChangesAsync();
            return address.ConvertToAddressResponse();
        }
        public async Task<AddressResponse?> GetAddressByID(string? userID, Guid addressID)
        {
            if(userID == null)
            {
                return null;
            }
           Guid id = Guid.Parse(userID);
           Address? address = await _dbContext.Address.AsNoTracking().FirstOrDefaultAsync(temp => temp.id == addressID && temp.userID == id  && !temp.isDeleted);
           if(address == null)
           {
                return null;
           }
           return address.ConvertToAddressResponse();
        }
        public async Task<List<AddressResponse>> GetUserAddresses(string userID)
        {
            Guid id = Guid.Parse(userID);
            return await _dbContext.Address.AsNoTracking().Where(temp => temp.userID == id && !temp.isDeleted).OrderByDescending(temp => temp.createdAt).Select(temp => temp.ConvertToAddressResponse()).ToListAsync();
        }
        public async Task<bool> DeleteAddress(string userID, Guid addressID)
        {
            Guid id = Guid.Parse(userID);
            Address? address = await _dbContext.Address.FirstOrDefaultAsync(temp => temp.id == addressID && temp.userID == id && !temp.isDeleted);
            if (address == null)
            {
                throw new InvalidOperationException("Error! Address Not Found");
            }

            address.deletedBy = id;
            address.isDeleted = true;
            address.deletedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return true;
        }
        public async Task<AddressResponse> UpdateAddress(string userID, Guid addressID, AddressUpdateRequest request)
        {
            Guid id = Guid.Parse(userID);

            request.fullName = string.IsNullOrWhiteSpace(request.fullName) ? null : request.fullName.Trim();
            request.phoneNo = string.IsNullOrWhiteSpace(request.phoneNo) ? null : request.phoneNo.Trim();
            request.street = string.IsNullOrWhiteSpace(request.street) ? null : request.street.Trim();
            request.city = string.IsNullOrWhiteSpace(request.city) ? null : request.city.Trim();
            request.postalCode = string.IsNullOrWhiteSpace(request.postalCode) ? null : request.postalCode.Trim();
            request.country = string.IsNullOrWhiteSpace(request.country) ? null : request.country.Trim();

            bool locationChanged = request.street != null || request.city != null
                || request.postalCode != null || request.country != null;

            if (request.fullName == null && request.phoneNo == null && !locationChanged)
            {
                throw new ArgumentException("Error! Please fill at least 1 field");
            }
            if ((request.country != null || request.city != null) && request.street == null)
            {
                throw new ArgumentException("Error! Changing the country or city requires a new street");
            }
            if (request.country != null && request.city == null)
            {
                throw new ArgumentException("Error! Changing the country requires a new city");
            }
            if (!InputValidator.validateInput(request))
            {
                throw new ArgumentException("Error! Please fill the fields correctly");
            }

            Address? address = await _dbContext.Address
                .FirstOrDefaultAsync(temp => temp.id == addressID && temp.userID == id && !temp.isDeleted);
            if (address == null)
            {
                throw new InvalidOperationException("Error! Address Not Found");
            }

            if (locationChanged)
            {
                bool inUse = await _dbContext.Shipment.AsNoTracking().AnyAsync(temp =>
                    temp.addressID == addressID &&
                    temp.status != ShipmentStatus.Delivered.ToString() &&
                    temp.status != ShipmentStatus.Returned.ToString() &&
                    temp.status != ShipmentStatus.Cancelled.ToString());
                if (inUse)
                {
                    throw new InvalidOperationException("This address is used by an active shipment. Only the name and phone number can be changed right now");
                }
            }

            if (request.country != null)
            {
                if (!Enum.TryParse<Country>(request.country, true, out Country country) || !Enum.IsDefined(country))
                {
                    throw new ArgumentException("Sorry, we don't currently deliver to the address you provided.");
                }
                address.country = country.ToString();
            }
            if (request.fullName != null) address.fullName = request.fullName;
            if (request.phoneNo != null) address.phoneNo = request.phoneNo;
            if (request.street != null) address.street = request.street;
            if (request.city != null) address.city = request.city.ToLower();
            if (request.postalCode != null) address.postalCode = request.postalCode;

            address.updatedAt = DateTime.UtcNow;
            address.updatedBy = id;

            await _dbContext.SaveChangesAsync();
            return address.ConvertToAddressResponse();
        }
    }
}
