using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTOs.CategoryDTO;
using System.Security.Claims;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddCategory(CategoryAddRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            CategoryResponse response = await _categoryService.AddCategory(userID, request);
            return StatusCode(StatusCodes.Status201Created, response);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            List<CategoryResponse> response = await _categoryService.GetCategories();
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("deleted")]
        public async Task<IActionResult> GetDeletedCategories()
        {
            List<CategoryResponse> response = await _categoryService.GetDeletedCategories();
            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet("{categoryID}")]
        public async Task<IActionResult> GetCategoryByID(Guid categoryID)
        {
            CategoryResponse? response = await _categoryService.GetCategoryByID(categoryID);
            if (response == null)
            {
                return NotFound();
            }
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{categoryID}")]
        public async Task<IActionResult> UpdateCategory(Guid categoryID, CategoryUpdateRequest request)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            CategoryResponse response = await _categoryService.UpdateCategory(userID, categoryID, request);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{categoryID}")]
        public async Task<IActionResult> DeleteCategory(Guid categoryID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            await _categoryService.DeleteCategory(userID, categoryID);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{categoryID}/restore")]
        public async Task<IActionResult> RestoreCategory(Guid categoryID)
        {
            string? userID = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userID == null)
            {
                return Unauthorized();
            }
            CategoryResponse response = await _categoryService.RestoreCategory(userID, categoryID);
            return Ok(response);
        }
    }
}
