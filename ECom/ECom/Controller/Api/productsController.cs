using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using ServiceContracts;
using ServiceContracts.DTOs.PaymentDTO;
using ServiceContracts.DTOs.ProductDTO;
using System.Security.Claims;
using System.Text.Json;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class productsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IPaystackService _paystackService;
        public productsController(IProductService productService, IPaystackService paystackService)
        {
            _productService = productService;
            _paystackService = paystackService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddProduct(ProductAddRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if(userID == null)
            {
                return Unauthorized();
            }
            ProductResponse response = await _productService.AddProduct(userID, request);
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] int page)
        {
            List<ProductResponse> response = await _productService.GetProducts(page);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("deleted")]
        public async Task<IActionResult> GetDeletedProducts([FromQuery] int page)
        {
            List<ProductResponse> response = await _productService.GetDeletedProducts(page);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{productID}")]
        public async Task<IActionResult> GetProductByID(Guid productID)
        {
            ProductResponse? response = await _productService.GetProductByID(productID);
            if(response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{productID}")]
        public async Task<IActionResult> UpdateProduct(Guid productID, ProductUpdateRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            ProductResponse response = await _productService.UpdateProduct(userID, productID, request);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{productID}")]
        public async Task<IActionResult> DeleteProduct(Guid productID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            await _productService.DeleteProduct(userID, productID);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{productID}/restore")]
        public async Task<IActionResult> RestoreProduct(Guid productID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            ProductResponse response = await _productService.RestoreProduct(userID, productID);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{productID}/offer/setup")]
        public async Task<IActionResult> SetOffer(Guid productID, ProductOfferRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            ProductResponse response = await _productService.SetOffer(userID, productID, request);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{productID}/offer/remove")]
        public async Task<IActionResult> RemoveOffer(Guid productID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            ProductResponse response = await _productService.RemoveOffer(userID, productID);
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("search")]
        public async Task<IActionResult> SearchProduct()
        {
            List<ProductResponse> response = await _productService.searchProduct();
            return Ok(response);
        }


        //all these methods below should be in payments controller, not here
        [AllowAnonymous]
        [HttpPost("payment")]
        public async Task<IActionResult> MakePayment()
        {
            PaystackInitializeResponse response = await _paystackService.InitiatePayment(5, Guid.NewGuid());
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("payment/verify/{paymentID}")]
        public async Task<IActionResult> MakePayment(string paymentID)
        {
            PaystackVerifyResponse response = await _paystackService.GetPaymentFromPayStack(paymentID);
            return Ok(response);
        }


        [AllowAnonymous]
        [HttpPost("payment/verify")]
        public async Task<IActionResult> ReceivePaymentResult()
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
    }
}
