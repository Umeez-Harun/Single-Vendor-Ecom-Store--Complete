using ECom.Middleware;
using Azure;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTOs.AddressDTO;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class addressesController : ControllerBase
    {
        private readonly IAddressService _addressService;
        public addressesController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [Authorize]
        [HttpPost]
        [ProducesResponseType(typeof(AddressResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> AddAddress(AddressAddRequest request)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;

            AddressResponse response = await _addressService.AddAddress(userID, request);
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [Authorize]
        [HttpGet("{addressID}")]
        [ProducesResponseType(typeof(AddressResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAddressByID(Guid addressID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userID == null)
            {
                return Unauthorized();
            }
            AddressResponse? response = await _addressService.GetAddressByID(userID, addressID);
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(List<AddressResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAddresses()
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            List<AddressResponse> response = await _addressService.GetUserAddresses(userID);
            return Ok(response);
        }

        [Authorize]
        [HttpPut("{addressID}")]
        [ProducesResponseType(typeof(AddressResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> UpdateAddress(Guid addressID, AddressUpdateRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            AddressResponse response = await _addressService.UpdateAddress(userID, addressID, request);
            return Ok(response);
        }

        [Authorize]
        [HttpDelete("{addressID}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> DeleteAddress(Guid addressID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            bool response = await _addressService.DeleteAddress(userID, addressID);
            return NoContent();
        }
    }
}
