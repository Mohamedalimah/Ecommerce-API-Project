using Microsoft.AspNetCore.Http;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.BLL.Services;

public class ImageService : IImageService
{
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    public async Task<ApiResponse<string>> UploadImageAsync(IFormFile file, string webRootPath)
    {
        if (file == null || file.Length == 0)
        {
            return ApiResponse<string>.Failure("No file uploaded or file is empty.", 400);
        }

        if (file.Length > MaxFileSize)
        {
            return ApiResponse<string>.Failure("File size exceeds the limit of 5MB.", 400);
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return ApiResponse<string>.Failure("Invalid file type. Allowed: JPG, JPEG, PNG, GIF, WEBP.", 400);
        }

        // Generate safe unique filename
        var fileName = $"{Guid.NewGuid()}{extension}";

        // Save path inside wwwroot/images
        var imagesFolder = Path.Combine(webRootPath, "images");
        if (!Directory.Exists(imagesFolder))
        {
            Directory.CreateDirectory(imagesFolder);
        }

        var filePath = Path.Combine(imagesFolder, fileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        var relativeUrl = $"/images/{fileName}";
        return ApiResponse<string>.Success(relativeUrl, "Image uploaded successfully.", 200);
    }
}
