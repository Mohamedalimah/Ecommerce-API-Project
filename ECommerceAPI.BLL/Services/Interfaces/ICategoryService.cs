using ECommerceAPI.Common.DTOs.Category;
using ECommerceAPI.Common.Responses;

namespace ECommerceAPI.BLL.Services.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllCategoriesAsync();
    Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int id);
    Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto);
    Task<ApiResponse<bool>> DeleteCategoryAsync(int id);
    Task<ApiResponse<bool>> UpdateCategoryImageUrlAsync(int id, string imageUrl);
}
