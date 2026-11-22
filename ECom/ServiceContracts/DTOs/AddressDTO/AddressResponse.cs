using Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ServiceContracts.DTOs.AddressDTO
{
    public class AddressResponse
    {
        public Guid id { get; set; }
        public Guid? userID { get; set; }
        public string fullName { get; set; } = string.Empty;
        public string phoneNo { get; set; } = string.Empty;
        public string street { get; set; } = string.Empty;
        public string city { get; set; } = string.Empty;
        public string? postalCode { get; set; }
        public string country { get; set; } = string.Empty;
        public ApplicationUser? user { get; set; }
    }
    public static class AddressExtensions
    {
        public static AddressResponse ConvertToAddressResponse(this Address address)
        {
            return new AddressResponse
            {
                id = address.id,
                userID = address.userID,
                fullName = address.fullName,
                phoneNo = address.phoneNo,
                street = address.street,
                city = address.city,
                postalCode = address.postalCode,
                country = address.country,
                user = address.user,
            };
        }
    }
}
