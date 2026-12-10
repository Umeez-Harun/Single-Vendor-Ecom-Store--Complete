using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ServiceContracts;
using ServiceContracts.DTOs.CartDTO;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("Cart")]
    public class cartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public cartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [AllowAnonymous]
        [HttpPost("{variantID}/{guestID?}")]
        public async Task<IActionResult> AddToCart(Guid variantID, Guid? guestID, [FromQuery] int quantity)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;
            if(userID != null)
            {
                guestID = null;
            }
            else
            {
                guestID ??= Guid.NewGuid();
            }
            CartResponse response = await _cartService.AddToCart(variantID, userID, guestID, quantity);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpDelete("items/{itemID}/{guestID?}")]
        public async Task<IActionResult> RemoveFromCart(Guid itemID, Guid? guestID)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;
            if (userID != null)
            {
                guestID = null;
            }
            else if(guestID == null)
            {
                return NotFound();
            }
            CartResponse response = await _cartService.RemoveFromCart(userID, guestID, itemID);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{guestID?}")]
        public async Task<IActionResult> GetCart(Guid? guestID)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;
            if(userID == null && guestID == null)
            {
                return NotFound();
            }
            if (userID != null)
            {
                guestID = null;
            }
            CartResponse? response = await _cartService.GetCart(userID, guestID);
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPatch("{itemID}/{guestID?}")]
        public async Task<IActionResult> UpdateCart(Guid itemID, Guid? guestID, [FromQuery] int quantity)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;
            if (userID == null && guestID == null)
            {
                return NotFound();
            }
            if (userID != null)
            {
                guestID = null;
            }
            CartResponse response = await _cartService.UpdateCart(userID, guestID, itemID, quantity);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpDelete("{guestID?}")]
        public async Task<IActionResult> ClearCart(Guid? guestID)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;
            if (userID == null && guestID == null)
            {
                return NotFound();
            }
            if (userID != null)
            {
                guestID = null;
            }
            CartResponse response = await _cartService.ClearCart(userID, guestID);
            return Ok(response);
        }
    }
}
