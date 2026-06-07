using AutoMapper;
using ECommerceAPI.Common.DTOs.Order;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.DAL.Entities;
using ECommerceAPI.DAL.UnitOfWork;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.BLL.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public OrderService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<OrderDto>> PlaceOrderAsync(string userId, PlaceOrderDto placeOrderDto)
    {
        var cart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
        {
            return ApiResponse<OrderDto>.Failure("Your cart is empty. Cannot place an order.", 400);
        }

        var orderItems = new List<OrderItem>();
        decimal totalAmount = 0;

        foreach (var cartItem in cart.CartItems)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(cartItem.ProductId);
            if (product == null)
            {
                return ApiResponse<OrderDto>.Failure($"Product with ID {cartItem.ProductId} not found.", 404);
            }

            if (product.StockQuantity < cartItem.Quantity)
            {
                return ApiResponse<OrderDto>.Failure($"In stock quantity for '{product.Name}' is insufficient. Available: {product.StockQuantity}.", 400);
            }

            // Deduct stock
            product.StockQuantity -= cartItem.Quantity;
            _unitOfWork.Products.Update(product);

            var orderItem = new OrderItem
            {
                ProductId = product.Id,
                Quantity = cartItem.Quantity,
                UnitPrice = product.Price
            };

            orderItems.Add(orderItem);
            totalAmount += orderItem.UnitPrice * orderItem.Quantity;
        }

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            Status = "Pending",
            ShippingAddress = placeOrderDto.ShippingAddress,
            OrderItems = orderItems
        };

        await _unitOfWork.Orders.AddAsync(order);

        // Clear user's cart
        cart.CartItems.Clear();
        _unitOfWork.Carts.Update(cart);

        await _unitOfWork.SaveChangesAsync();

        // Reload order with items loaded for response DTO
        var createdOrder = await _unitOfWork.Orders.GetOrderWithDetailsAsync(order.Id, userId);
        var orderDto = _mapper.Map<OrderDto>(createdOrder);

        return ApiResponse<OrderDto>.Success(orderDto, "Order placed successfully.", 201);
    }

    public async Task<ApiResponse<IEnumerable<OrderDto>>> GetOrdersHistoryAsync(string userId)
    {
        var orders = await _unitOfWork.Orders.GetOrdersByUserIdAsync(userId);
        var orderDtos = _mapper.Map<IEnumerable<OrderDto>>(orders);
        return ApiResponse<IEnumerable<OrderDto>>.Success(orderDtos, "Orders history retrieved successfully.");
    }

    public async Task<ApiResponse<OrderDto>> GetOrderDetailsAsync(int orderId, string userId)
    {
        var order = await _unitOfWork.Orders.GetOrderWithDetailsAsync(orderId, userId);
        if (order == null)
        {
            return ApiResponse<OrderDto>.Failure("Order not found.", 404);
        }

        var orderDto = _mapper.Map<OrderDto>(order);
        return ApiResponse<OrderDto>.Success(orderDto, "Order details retrieved successfully.");
    }
}
