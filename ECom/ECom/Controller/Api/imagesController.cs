using ECom.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServiceContracts;
using ServiceContracts.DTOs.ImageDTO;
using static System.Net.Mime.MediaTypeNames;

namespace ECom.Controller.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class imagesController : ControllerBase
    {
        private readonly IImageService _imageService;

        public imagesController(IImageService imageService)
        {
            _imageService = imageService;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ProducesResponseType(typeof(ImageResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddImage([FromForm] ImageAddRequest request)
        {
            ImageResponse response = await _imageService.AddImage(request);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{imageID}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteImage(Guid imageID)
        {
            await _imageService.DeleteImage(imageID);
            return NoContent();

        }
    }
}
