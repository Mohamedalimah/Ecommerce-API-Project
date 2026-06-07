using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Common.Constants;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/image")]
public class ImageController : ControllerBase
{
    private readonly IImageService _imageService;
    private readonly IWebHostEnvironment _env;

    public ImageController(IImageService imageService, IWebHostEnvironment env)
    {
        _imageService = imageService;
        _env = env;
    }

    [HttpPost("upload")]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public async Task<IActionResult> UploadImage(IFormFile file)
    {
        var result = await _imageService.UploadImageAsync(file, _env.WebRootPath);
        return StatusCode(result.StatusCode, result);
    }
}
