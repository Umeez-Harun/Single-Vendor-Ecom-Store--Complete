using ECom.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ServiceContracts;
using ServiceContracts.DTOs.CartDTO;

namespace ECom.Controller.Api
{
    // Guests: the {guestID?} path segment is optional. When it is missing the guestID cookie is used.
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("Cart")]
    public class cartController : ControllerBase
    {
        private readonly ICartService _cartService;
        private readonly ICookieService _cookieService;
        public cartController(ICartService cartService, ICookieService cookieService)
        {
            _cartService = cartService;
            _cookieService = cookieService;
        }

        [AllowAnonymous]
        [HttpPost("{variantID}/{guestID?}")]
        [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddToCart(Guid variantID, Guid? guestID, [FromQuery] int quantity)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null)
            {
                // First item for a new guest: start a new guest cart.
                resolvedGuestID ??= Guid.NewGuid();
            }
            CartResponse response = await _cartService.AddToCart(variantID, userID, resolvedGuestID, quantity);

            // CartService does not write the guestID cookie, so remember the guest here.
            if (userID == null && _cookieService.GetGuestID() != resolvedGuestID)
            {
                _cookieService.SetGuestID(resolvedGuestID!.Value);
            }
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpDelete("items/{itemID}/{guestID?}")]
        [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RemoveFromCart(Guid itemID, Guid? guestID)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null && resolvedGuestID == null)
            {
                return NotFound();
            }
            CartResponse response = await _cartService.RemoveFromCart(userID, resolvedGuestID, itemID);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{guestID?}")]
        [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetCart(Guid? guestID)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null && resolvedGuestID == null)
            {
                return NotFound();
            }
            CartResponse? response = await _cartService.GetCart(userID, resolvedGuestID);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPatch("{itemID}/{guestID?}")]
        [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateCart(Guid itemID, Guid? guestID, [FromQuery] int quantity)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null && resolvedGuestID == null)
            {
                return NotFound();
            }
            CartResponse response = await _cartService.UpdateCart(userID, resolvedGuestID, itemID, quantity);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpDelete("{guestID?}")]
        [ProducesResponseType(typeof(CartResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ClearCart(Guid? guestID)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null && resolvedGuestID == null)
            {
                return NotFound();
            }
            CartResponse response = await _cartService.ClearCart(userID, resolvedGuestID);
            return Ok(response);
        }
    }
}
