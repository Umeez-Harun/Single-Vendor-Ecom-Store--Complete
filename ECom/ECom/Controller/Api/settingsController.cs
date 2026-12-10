using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTOs.StoreSettingsDTO;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class settingsController : ControllerBase
    {
        private readonly ISettingsService _settingsService;
        public settingsController(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> StoreSetUp(StoreAddRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userID == null)
            {
                return Unauthorized();
            }
            StoreResponse response = await _settingsService.ConfigureStore(userID, request);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetStoreInfo()
        {
            StoreResponse response = await _settingsService.GetStoreSettings();
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> StoreSetUp(ShippingChargesUpdateRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            StoreResponse response = await _settingsService.UpdateShippingCharges(userID, request);
            return Ok(response);
        }
    }
}
