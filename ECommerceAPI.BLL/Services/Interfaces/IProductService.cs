using ECommerceAPI.Common.DTOs.Product;
using ECommerceAPI.Common.Responses;

namespace ECommerceAPI.BLL.Services.Interfaces;

public interface IProductService
{
    Task<ApiResponse<PaginatedResponse<ProductDto>>> GetProductsAsync(ProductQueryParameters queryParameters);
    Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id);
    Task<ApiResponse<ProductDto>> CreateProductAsync(CreateProductDto createProductDto);
    Task<ApiResponse<ProductDto>> UpdateProductAsync(int id, UpdateProductDto updateProductDto);
    Task<ApiResponse<bool>> DeleteProductAsync(int id);
    Task<ApiResponse<bool>> UpdateProductImageUrlAsync(int id, string imageUrl);
}
