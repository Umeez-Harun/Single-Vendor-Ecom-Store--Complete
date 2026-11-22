using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTOs.VariantDTO;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class variantsController : ControllerBase
    {
        private readonly IVariantService _variantService;
        public variantsController(IVariantService variantService)
        {
            _variantService = variantService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddVariant(VariantAddRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userID == null)
            {
                return Unauthorized();
            }
            VariantResponse response = await _variantService.AddVariant(userID, request);
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [AllowAnonymous]
        [HttpGet("{variantID}")]
        public async Task<IActionResult> GetVariantByID(Guid variantID)
        {
            VariantResponse? response = await _variantService.GetVariantByID(variantID);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{variantID}")]
        public async Task<IActionResult> UpdateVariant(Guid variantID, VariantUpdateRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            VariantResponse response = await _variantService.UpdateVariant(userID, variantID, request);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{variantID}")]
        public async Task<IActionResult> DeleteVariant(Guid variantID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            await _variantService.DeleteVariant(userID, variantID);       
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{variantID}")]
        public async Task<IActionResult> RestoreVariant(Guid variantID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            VariantResponse response = await _variantService.RestoreVariant(userID, variantID);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{variantID}/restock")]
        public async Task<IActionResult> RestockVariant(Guid variantID, [FromQuery] int quantity)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            VariantResponse response = await _variantService.RestockVariant(userID, variantID, quantity);
            return Ok(response);
        }
    }
}
