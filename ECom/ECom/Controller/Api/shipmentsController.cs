using ECom.Middleware;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTOs.ShippingDTO;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class shipmentsController : ControllerBase
    {
        private readonly IShipmentService _shipmentService;
        private readonly ICookieService _cookieService;
        public shipmentsController(IShipmentService shipmentService, ICookieService cookieService)
        {
            _shipmentService = shipmentService;
            _cookieService = cookieService;
        }

        // Admin only: the service does not check who owns the shipment.
        [Authorize(Roles = "Admin")]
        [HttpGet("{shipmentID}")]
        [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetshipmentByID(Guid shipmentID)
        {
            ShipmentResponse? response = await _shipmentService.GetShipmentByID(shipmentID);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("tracking/{trackingNo}")]
        [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetshipmentByTrackingNo(string trackingNo)
        {
            ShipmentResponse? response = await _shipmentService.GetShipmentByTrackingNo(trackingNo);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        // Admin only: moves the shipment one step (Processing -> Shipped -> Delivered).
        [Authorize(Roles = "Admin")]
        [HttpPatch("{shipmentID}")]
        [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateShipmentStatus(Guid shipmentID)
        {
            ShipmentResponse response = await _shipmentService.UpdateShipmentStatus(shipmentID);
            return Ok(response);
        }

        // Was GET {orderID}/{guestID?}, which clashed with GET {shipmentID} above.
        // Guests: the {guestID?} path segment is optional. When it is missing the guestID cookie is used.
        [AllowAnonymous]
        [HttpGet("order/{orderID}/{guestID?}")]
        [ProducesResponseType(typeof(ShipmentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetShipmentByOrderID(Guid orderID, Guid? guestID)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null && resolvedGuestID == null)
            {
                return NotFound();
            }
            ShipmentResponse? response = await _shipmentService.GetShipmentByOrderID(userID, resolvedGuestID, orderID);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }
    }
}
