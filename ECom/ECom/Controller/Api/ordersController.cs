using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ServiceContracts;
using ServiceContracts.DTOs.OrderDTO;
using ServiceContracts.Enums;
using System.Net.NetworkInformation;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("Order")]
    public class ordersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        public ordersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [AllowAnonymous]
        [HttpPost("{guestID?}")]
        public async Task<IActionResult> PlaceOrder(Guid? guestID, OrderAddRequest request)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;

            OrderResponse response = await _orderService.PlaceOrder(userID, guestID, request);
            return Ok(response);   
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{orderID}")]
        public async Task<IActionResult> GetOrderByID(Guid orderID)
        {
            OrderResponse? response = await _orderService.GetOrderByID(orderID);
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{orderID}/{guestID?}")]
        public async Task<IActionResult> GetMyorderByID(Guid orderID, Guid? guestID)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;

            OrderResponse? response = await _orderService.GetMyOrderByID(userID, guestID,orderID);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("myorders/{guestID?}")]
        public async Task<IActionResult> GetMyOrders(Guid? guestID, [FromQuery] int page, [FromQuery] OrderStatus status)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;

            List<OrderResponse> response = await _orderService.GetMyOrders(userID, guestID, page, status);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAllOrders([FromQuery] int page, [FromQuery] OrderStatus status)
        {
            List<OrderResponse> response = await _orderService.GetAllOrders(page, status);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("cancel/{orderID}/{guestID?}")]
        public async Task<IActionResult> CancelOrder(Guid orderID, Guid? guestID)
        {
            string? id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userID = id != null ? Guid.Parse(id) : null;

            OrderResponse response = await _orderService.CancelOrder(userID, guestID, orderID);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("status/orderID")]
        public async Task<IActionResult> UpdateOrderStatus(Guid orderID)
        {
            OrderResponse response = await _orderService.UpdateOrderStatus(orderID);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("failed/orderID")]
        public async Task<IActionResult> MarkOrderAsFailed(Guid orderID)
        {
            OrderResponse response = await _orderService.MarkOrderAsFailed(orderID);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("/email/{email}")]
        public async Task<IActionResult> GetOrdersByEmail([FromQuery] string email, [FromQuery] int page)
        {
            List<OrderResponse> response = await _orderService.GetOrderByEmail(email, page);
            return Ok(response);
        }
    }
}
