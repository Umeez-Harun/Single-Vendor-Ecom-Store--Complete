using ECom.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ServiceContracts;
using ServiceContracts.DTOs.OrderDTO;
using ServiceContracts.Enums;

namespace ECom.Controller.Api
{
    // Guests: the {guestID?} path segment is optional. When it is missing the guestID cookie is used.
    // The strict "Order" limit (5/min) is for placing and cancelling; reads use "General".
    [Route("api/[controller]")]
    [ApiController]
    [EnableRateLimiting("Order")]
    public class ordersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICookieService _cookieService;
        public ordersController(IOrderService orderService, ICookieService cookieService)
        {
            _orderService = orderService;
            _cookieService = cookieService;
        }

        [AllowAnonymous]
        [HttpPost("{guestID?}")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> PlaceOrder(Guid? guestID, OrderAddRequest request)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null && resolvedGuestID == null)
            {
                return ApiErrors.Result(HttpContext, StatusCodes.Status400BadRequest, "No cart found for this guest.",
                    "Add items to your cart first.", "Cart is empty");
            }
            OrderResponse response = await _orderService.PlaceOrder(userID, resolvedGuestID, request);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{orderID}")]
        [EnableRateLimiting("General")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetOrderByID(Guid orderID)
        {
            OrderResponse? response = await _orderService.GetOrderByID(orderID);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        // Was GET {orderID}/{guestID?}, which clashed with the admin GET {orderID} above.
        [AllowAnonymous]
        [HttpGet("mine/{orderID}/{guestID?}")]
        [EnableRateLimiting("General")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetMyorderByID(Guid orderID, Guid? guestID)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null && resolvedGuestID == null)
            {
                return NotFound();
            }
            OrderResponse? response = await _orderService.GetMyOrderByID(userID, resolvedGuestID, orderID);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("myorders/{guestID?}")]
        [EnableRateLimiting("General")]
        [ProducesResponseType(typeof(List<OrderResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetMyOrders(Guid? guestID, [FromQuery] int page, [FromQuery] OrderStatus? status)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null && resolvedGuestID == null)
            {
                // A guest with no guestID has no orders.
                return Ok(new List<OrderResponse>());
            }
            List<OrderResponse> response = await _orderService.GetMyOrders(userID, resolvedGuestID, page, status);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [EnableRateLimiting("General")]
        [ProducesResponseType(typeof(List<OrderResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetAllOrders([FromQuery] int page, [FromQuery] OrderStatus? status)
        {
            List<OrderResponse> response = await _orderService.GetAllOrders(page, status);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("cancel/{orderID}/{guestID?}")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CancelOrder(Guid orderID, Guid? guestID)
        {
            (Guid? userID, Guid? resolvedGuestID) = User.ResolveCaller(guestID, _cookieService);
            if (userID == null && resolvedGuestID == null)
            {
                return NotFound();
            }
            OrderResponse response = await _orderService.CancelOrder(userID, resolvedGuestID, orderID);
            return Ok(response);
        }

        // Moves the order one step forward: Processing -> Shipped -> Delivered (and its shipment with it).
        // There is no way to choose the status; any other current status gives 400.
        [Authorize(Roles = "Admin")]
        [HttpPatch("status/{orderID}")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> UpdateOrderStatus(Guid orderID)
        {
            OrderResponse response = await _orderService.UpdateOrderStatus(orderID);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("failed/{orderID}")]
        [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> MarkOrderAsFailed(Guid orderID)
        {
            OrderResponse response = await _orderService.MarkOrderAsFailed(orderID);
            return Ok(response);
        }

        // Admin only: it lists every order placed with an email address.
        [Authorize(Roles = "Admin")]
        [HttpGet("email/{email}")]
        [EnableRateLimiting("General")]
        [ProducesResponseType(typeof(List<OrderResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetOrdersByEmail(string email, [FromQuery] int page)
        {
            List<OrderResponse> response = await _orderService.GetOrderByEmail(email, page);
            return Ok(response);
        }
    }
}
