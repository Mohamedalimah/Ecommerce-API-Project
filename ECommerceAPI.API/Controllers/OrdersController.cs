using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Common.Constants;
using ECommerceAPI.Common.DTOs.Order;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Policy = AppPolicies.UserOnly)]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IValidator<PlaceOrderDto> _placeOrderValidator;

    public OrdersController(
        IOrderService orderService,
        IValidator<PlaceOrderDto> placeOrderValidator)
    {
        _orderService = orderService;
        _placeOrderValidator = placeOrderValidator;
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderDto placeOrderDto)
    {
        var validationResult = await _placeOrderValidator.ValidateAsync(placeOrderDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<OrderDto>.Failure(errors, "Validation failed.", 400));
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<OrderDto>.Failure("User ID claim not found.", 401));
        }

        var result = await _orderService.PlaceOrderAsync(userId, placeOrderDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetOrdersHistory()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<IEnumerable<OrderDto>>.Failure("User ID claim not found.", 401));
        }

        var result = await _orderService.GetOrdersHistoryAsync(userId);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetOrderDetails(int id)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized(ApiResponse<OrderDto>.Failure("User ID claim not found.", 401));
        }

        var result = await _orderService.GetOrderDetailsAsync(id, userId);
        return StatusCode(result.StatusCode, result);
    }
}
