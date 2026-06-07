using ECommerceAPI.Common.DTOs.Order;
using ECommerceAPI.Common.Responses;

namespace ECommerceAPI.BLL.Services.Interfaces;

public interface IOrderService
{
    Task<ApiResponse<OrderDto>> PlaceOrderAsync(string userId, PlaceOrderDto placeOrderDto);
    Task<ApiResponse<IEnumerable<OrderDto>>> GetOrdersHistoryAsync(string userId);
    Task<ApiResponse<OrderDto>> GetOrderDetailsAsync(int orderId, string userId);
}
