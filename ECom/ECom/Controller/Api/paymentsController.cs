using ECom.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using ServiceContracts;
using ServiceContracts.DTOs.PaymentDTO;
using ServiceContracts.Enums;
using System.Security.Claims;
using System.Text.Json;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class paymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IPaystackService _paystackService;
        public paymentsController(IPaymentService paymentService, IPaystackService paystackService)
        {
            _paymentService = paymentService;
            _paystackService = paystackService;
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [ProducesResponseType(typeof(List<PaymentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetPayments([FromQuery] int page)
        {
            List<PaymentResponse> response = await _paymentService.GetPayments(page);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("refunds")]
        [ProducesResponseType(typeof(List<PaymentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetRefundRequests([FromQuery] int page, [FromQuery] RefundStatus? status)
        {
            List<PaymentResponse> response = await _paymentService.GetRefundRequests(page, status);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{paymentID}")]
        [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPaymentByID(Guid paymentID)
        {
            PaymentResponse? response = await _paymentService.GetPaymentByID(paymentID);
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("refund/{paymentID}")]
        [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AuthorizeRefund(Guid paymentID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userID == null)
            {
                return Unauthorized();
            }
            PaymentResponse? response = await _paymentService.AuthorizeRefund(paymentID, userID);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("order/{orderID}")]
        [ProducesResponseType(typeof(List<PaymentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetPaymentsByOrderID(Guid orderID)
        {
            List<PaymentResponse> response = await _paymentService.GetPaymentsByOrderID(orderID);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("payment/verify/{paymentID}")]
        [EnableRateLimiting("WebHook")]
        [ProducesResponseType(typeof(PaystackVerifyResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyPayment(string paymentID)
        {
            PaystackVerifyResponse response = await _paystackService.GetPaymentFromPayStack(paymentID);
            return Ok(response);
        }


        [AllowAnonymous]
        [HttpPost("payment/verify")]
        [EnableRateLimiting("WebHook")]
        [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> PaymentWebhook()
        {
            using StreamReader reader = new StreamReader(Request.Body);
            string requestBody = await reader.ReadToEndAsync();
            string signature = Request.Headers["X-Paystack-Signature"].ToString();

            if (!_paystackService.VerifyPayStackSignature(requestBody, signature))
            {
                return Unauthorized();
            }
            PaystackWebhookRequest? request = JsonSerializer.Deserialize<PaystackWebhookRequest>(requestBody);
            if (request == null)
            {
                return BadRequest();
            }
            PaymentResponse response = await _paystackService.ValidateWebhook(request);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("refund/verify")]
        [EnableRateLimiting("WebHook")]
        [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefundWebhook()
        {
            using StreamReader reader = new StreamReader(Request.Body);
            string requestBody = await reader.ReadToEndAsync();
            string signature = Request.Headers["X-Paystack-Signature"].ToString();

            if (!_paystackService.VerifyPayStackSignature(requestBody, signature))
            {
                return Unauthorized();
            }
            PaystackRefundRequest? request = JsonSerializer.Deserialize<PaystackRefundRequest>(requestBody);
            if (request == null)
            {
                return BadRequest();
            }
            PaymentResponse response = await _paystackService.RefundWebhook(request);
            return Ok(response);
        }
    }
}
