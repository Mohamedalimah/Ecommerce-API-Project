using AutoMapper;
using ECommerceAPI.Common.DTOs.Cart;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.DAL.Entities;
using ECommerceAPI.DAL.UnitOfWork;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.BLL.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CartService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<CartDto>> GetUserCartAsync(string userId)
    {
        var cart = await _unitOfWork.Carts.GetOrCreateCartAsync(userId);
        var cartDto = _mapper.Map<CartDto>(cart);
        return ApiResponse<CartDto>.Success(cartDto, "User cart retrieved successfully.");
    }

    public async Task<ApiResponse<CartDto>> AddToCartAsync(string userId, AddToCartDto addToCartDto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(addToCartDto.ProductId);
        if (product == null)
        {
            return ApiResponse<CartDto>.Failure("Product not found.", 404);
        }

        if (product.StockQuantity < addToCartDto.Quantity)
        {
            return ApiResponse<CartDto>.Failure($"Only {product.StockQuantity} item(s) available in stock.", 400);
        }

        var cart = await _unitOfWork.Carts.GetOrCreateCartAsync(userId);
        var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == addToCartDto.ProductId);

        if (cartItem != null)
        {
            var newQuantity = cartItem.Quantity + addToCartDto.Quantity;
            if (product.StockQuantity < newQuantity)
            {
                return ApiResponse<CartDto>.Failure($"Cannot add more. Only {product.StockQuantity} item(s) available in stock.", 400);
            }
            cartItem.Quantity = newQuantity;
        }
        else
        {
            cart.CartItems.Add(new CartItem
            {
                ProductId = addToCartDto.ProductId,
                Quantity = addToCartDto.Quantity
            });
        }

        await _unitOfWork.SaveChangesAsync();

        // Reload cart
        var updatedCart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        var cartDto = _mapper.Map<CartDto>(updatedCart);

        return ApiResponse<CartDto>.Success(cartDto, "Item added to cart successfully.");
    }

    public async Task<ApiResponse<CartDto>> UpdateCartItemQuantityAsync(string userId, UpdateCartItemDto updateCartItemDto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(updateCartItemDto.ProductId);
        if (product == null)
        {
            return ApiResponse<CartDto>.Failure("Product not found.", 404);
        }

        if (product.StockQuantity < updateCartItemDto.Quantity)
        {
            return ApiResponse<CartDto>.Failure($"Only {product.StockQuantity} item(s) available in stock.", 400);
        }

        var cart = await _unitOfWork.Carts.GetOrCreateCartAsync(userId);
        var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == updateCartItemDto.ProductId);

        if (cartItem == null)
        {
            return ApiResponse<CartDto>.Failure("Item not found in cart.", 404);
        }

        cartItem.Quantity = updateCartItemDto.Quantity;
        await _unitOfWork.SaveChangesAsync();

        // Reload cart
        var updatedCart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        var cartDto = _mapper.Map<CartDto>(updatedCart);

        return ApiResponse<CartDto>.Success(cartDto, "Cart item quantity updated successfully.");
    }

    public async Task<ApiResponse<CartDto>> RemoveFromCartAsync(string userId, int productId)
    {
        var cart = await _unitOfWork.Carts.GetOrCreateCartAsync(userId);
        var cartItem = cart.CartItems.FirstOrDefault(ci => ci.ProductId == productId);

        if (cartItem == null)
        {
            return ApiResponse<CartDto>.Failure("Item not found in cart.", 404);
        }

        cart.CartItems.Remove(cartItem);
        await _unitOfWork.SaveChangesAsync();

        // Reload cart
        var updatedCart = await _unitOfWork.Carts.GetCartByUserIdAsync(userId);
        var cartDto = _mapper.Map<CartDto>(updatedCart);

        return ApiResponse<CartDto>.Success(cartDto, "Item removed from cart successfully.");
    }
}
