using ECommerceAPI.Common.DTOs.Cart;
using ECommerceAPI.Common.Responses;

namespace ECommerceAPI.BLL.Services.Interfaces;

public interface ICartService
{
    Task<ApiResponse<CartDto>> GetUserCartAsync(string userId);
    Task<ApiResponse<CartDto>> AddToCartAsync(string userId, AddToCartDto addToCartDto);
    Task<ApiResponse<CartDto>> UpdateCartItemQuantityAsync(string userId, UpdateCartItemDto updateCartItemDto);
    Task<ApiResponse<CartDto>> RemoveFromCartAsync(string userId, int productId);
}
