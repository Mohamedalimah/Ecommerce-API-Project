using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Common.Constants;
using ECommerceAPI.Common.DTOs.Cart;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize(Policy = AppPolicies.UserOnly)]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;
    private readonly IValidator<AddToCartDto> _addToCartValidator;
    private readonly IValidator<UpdateCartItemDto> _updateCartItemValidator;

    public CartController(
        ICartService cartService,
        IValidator<AddToCartDto> addToCartValidator,
        IValidator<UpdateCartItemDto> updateCartItemValidator)
    {
        _cartService = cartService;
        _addToCartValidator = addToCartValidator;
        _updateCartItemValidator = updateCartItemValidator;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<CartDto>.Failure("User ID claim not found.", 401));
        }

        var result = await _cartService.GetUserCartAsync(userId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartDto addToCartDto)
    {
        var validationResult = await _addToCartValidator.ValidateAsync(addToCartDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<CartDto>.Failure(errors, "Validation failed.", 400));
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<CartDto>.Failure("User ID claim not found.", 401));
        }

        var result = await _cartService.AddToCartAsync(userId, addToCartDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCartItem([FromBody] UpdateCartItemDto updateCartItemDto)
    {
        var validationResult = await _updateCartItemValidator.ValidateAsync(updateCartItemDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<CartDto>.Failure(errors, "Validation failed.", 400));
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<CartDto>.Failure("User ID claim not found.", 401));
        }

        var result = await _cartService.UpdateCartItemQuantityAsync(userId, updateCartItemDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{productId:int}")]
    public async Task<IActionResult> RemoveFromCart(int productId)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<CartDto>.Failure("User ID claim not found.", 401));
        }

        var result = await _cartService.RemoveFromCartAsync(userId, productId);
        return StatusCode(result.StatusCode, result);
    }
}
