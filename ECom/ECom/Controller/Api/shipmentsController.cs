
using Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTOs.ShippingDTO;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class shipmentsController : ControllerBase
    {
        private readonly IShipmentService _shipmentService;
        public shipmentsController(IShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        [Authorize]
        [HttpGet("{shipmentID}")]
        public async Task<IActionResult> GetshipmentByID(Guid shipmentID)
        {
            ShipmentResponse? response = await _shipmentService.GetShipmentByID(shipmentID);
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("tracking/{trackingNo}")]
        public async Task<IActionResult> GetshipmentByTrackingNo(string trackingNo)
        {
            ShipmentResponse? response = await _shipmentService.GetShipmentByTrackingNo(trackingNo);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Authorize]
        [HttpPatch("{shipmentID}")]
        public async Task<IActionResult> UpdateShipmentStatus(Guid shipmentID)
        {
            ShipmentResponse response = await _shipmentService.UpdateShipmentStatus(shipmentID);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{orderID}/{guestID?}")]
        public async Task<IActionResult> GetShipmentByOrderID(Guid orderID, Guid? guestID)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;

            ShipmentResponse? response = await _shipmentService.GetShipmentByOrderID(userID, guestID, orderID);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }
    }
}
