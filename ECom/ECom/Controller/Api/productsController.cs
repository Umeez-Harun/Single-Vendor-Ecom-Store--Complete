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
        [HttpGet("category/{categoryID}")]
        public async Task<IActionResult> GetProducts([FromQuery] int page, Guid categoryID, ProductSearchRequest request)
        {
            List<ProductResponse> response = await _productService.GetProducts(categoryID,page, request);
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
    }
}
