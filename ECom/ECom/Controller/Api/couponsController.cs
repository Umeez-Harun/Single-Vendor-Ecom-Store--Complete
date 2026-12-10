using ECom.Middleware;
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
        [ProducesResponseType(typeof(CouponResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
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
        [ProducesResponseType(typeof(List<CouponResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCoupons([FromQuery]int page = 1)
        {
            List<CouponResponse> response = await _couponService.GetCoupons(page);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("deleted")]
        [ProducesResponseType(typeof(List<CouponResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetDeletedCoupons([FromQuery] int page = 1)
        {
            List<CouponResponse> response = await _couponService.GetDeletedCoupons(page);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("search")]
        [ProducesResponseType(typeof(List<CouponResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> SearchCoupons([FromQuery] CouponSearchRequest request, [FromQuery] int page = 1)
        {
            List<CouponResponse> response = await _couponService.SearchCoupon(request, page);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{couponID}")]
        [ProducesResponseType(typeof(CouponResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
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
        [ProducesResponseType(typeof(CouponResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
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
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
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
        [ProducesResponseType(typeof(CouponResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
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
        [ProducesResponseType(typeof(CouponResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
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
        [ProducesResponseType(typeof(CouponResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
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
