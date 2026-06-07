using Microsoft.AspNetCore.Http;
using ECommerceAPI.Common.Responses;

namespace ECommerceAPI.BLL.Services.Interfaces;

public interface IImageService
{
    Task<ApiResponse<string>> UploadImageAsync(IFormFile file, string webRootPath);
}
