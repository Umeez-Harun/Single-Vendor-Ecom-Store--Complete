using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTOs.CouponDTO;
using ServiceContracts.Enums;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class couponsController : ControllerBase
    {
        private readonly ICouponService _couponService;
        public couponsController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddCoupon(CouponAddRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userID == null)
            {
                return Unauthorized();
            }
            CouponResponse response = await _couponService.AddCoupon(userID, request);
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetCoupons([FromQuery]int page = 1)
        {
            List<CouponResponse> response = await _couponService.GetCoupons(page);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("deleted")]
        public async Task<IActionResult> GetDeletedCoupons([FromQuery] int page = 1)
        {
            List<CouponResponse> response = await _couponService.GetDeletedCoupons(page);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> SearchCoupons(CouponSearchRequest request, [FromQuery] int page = 1)
        {
            List<CouponResponse> response = await _couponService.SearchCoupon(request, page);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{couponID}")]
        public async Task<IActionResult> GetCouponByID(Guid couponID)
        {
            CouponResponse? response = await _couponService.GetCouponByID(couponID);
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{couponID}")]
        public async Task<IActionResult> UpdateCoupon(Guid couponID, CouponUpdateRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            CouponResponse response = await _couponService.UpdateCoupon(userID, couponID, request);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{couponID}")]
        public async Task<IActionResult> DeleteCoupon(Guid couponID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            await _couponService.DeleteCoupon(userID, couponID);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{couponID}/deactivate")]
        public async Task<IActionResult> DeactivateCoupon(Guid couponID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            CouponResponse response = await _couponService.DeactivateCoupon(userID, couponID);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{couponID}/reactivate")]
        public async Task<IActionResult> ReactivateCoupon(Guid couponID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            CouponResponse response = await _couponService.ReactivateCoupon(userID, couponID);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{couponID}/restore")]
        public async Task<IActionResult> RestoreCoupon(Guid couponID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            CouponResponse response = await _couponService.RestoreCoupon(userID, couponID);
            return Ok(response);
        }
    }
}
