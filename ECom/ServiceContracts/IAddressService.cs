using ServiceContracts.DTOs.AddressDTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceContracts
{
    public interface IAddressService
    {
        Task<AddressResponse> AddAddress(Guid? userID, AddressAddRequest request);
        Task<AddressResponse?> GetAddressByID(string? userID, Guid addressID);
        Task<List<AddressResponse>> GetUserAddresses(string userID);
        Task<bool> DeleteAddress(string userID, Guid addressID);
        Task<AddressResponse> UpdateAddress(string userID, Guid addressID, AddressUpdateRequest request);
    }
}
