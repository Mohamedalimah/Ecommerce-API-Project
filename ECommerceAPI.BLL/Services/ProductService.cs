using AutoMapper;
using Microsoft.EntityFrameworkCore;
using ECommerceAPI.Common.DTOs.Product;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.DAL.Entities;
using ECommerceAPI.DAL.UnitOfWork;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.BLL.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<PaginatedResponse<ProductDto>>> GetProductsAsync(ProductQueryParameters queryParameters)
    {
        var query = _unitOfWork.Products.GetProductsQueryable();

        // Filtering by category
        if (queryParameters.CategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == queryParameters.CategoryId.Value);
        }

        // Filtering by name (search)
        if (!string.IsNullOrWhiteSpace(queryParameters.Name))
        {
            query = query.Where(p => p.Name.Contains(queryParameters.Name));
        }

        var totalCount = await query.CountAsync();

        var products = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((queryParameters.PageNumber - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .ToListAsync();

        var productDtos = _mapper.Map<List<ProductDto>>(products);

        var paginatedResult = new PaginatedResponse<ProductDto>
        {
            Items = productDtos,
            PageNumber = queryParameters.PageNumber,
            PageSize = queryParameters.PageSize,
            TotalCount = totalCount
        };

        return ApiResponse<PaginatedResponse<ProductDto>>.Success(paginatedResult, "Products retrieved successfully.");
    }

    public async Task<ApiResponse<ProductDto>> GetProductByIdAsync(int id)
    {
        var product = await _unitOfWork.Products.GetProductWithCategoryAsync(id);
        if (product == null)
        {
            return ApiResponse<ProductDto>.Failure("Product not found.", 404);
        }

        var productDto = _mapper.Map<ProductDto>(product);
        return ApiResponse<ProductDto>.Success(productDto, "Product details retrieved successfully.");
    }

    public async Task<ApiResponse<ProductDto>> CreateProductAsync(CreateProductDto createProductDto)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(createProductDto.CategoryId);
        if (category == null)
        {
            return ApiResponse<ProductDto>.Failure("Specified category does not exist.", 400);
        }

        var product = _mapper.Map<Product>(createProductDto);
        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        // Fetch with category populated
        var createdProduct = await _unitOfWork.Products.GetProductWithCategoryAsync(product.Id);
        var productDto = _mapper.Map<ProductDto>(createdProduct);

        return ApiResponse<ProductDto>.Success(productDto, "Product created successfully.", 201);
    }

    public async Task<ApiResponse<ProductDto>> UpdateProductAsync(int id, UpdateProductDto updateProductDto)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            return ApiResponse<ProductDto>.Failure("Product not found.", 404);
        }

        var category = await _unitOfWork.Categories.GetByIdAsync(updateProductDto.CategoryId);
        if (category == null)
        {
            return ApiResponse<ProductDto>.Failure("Specified category does not exist.", 400);
        }

        _mapper.Map(updateProductDto, product);
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        // Reload with category details
        var updatedProduct = await _unitOfWork.Products.GetProductWithCategoryAsync(product.Id);
        var productDto = _mapper.Map<ProductDto>(updatedProduct);

        return ApiResponse<ProductDto>.Success(productDto, "Product updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            return ApiResponse<bool>.Failure("Product not found.", 404);
        }

        _unitOfWork.Products.Delete(product);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "Product deleted successfully.");
    }

    public async Task<ApiResponse<bool>> UpdateProductImageUrlAsync(int id, string imageUrl)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            return ApiResponse<bool>.Failure("Product not found.", 404);
        }

        product.ImageUrl = imageUrl;
        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "Product image updated successfully.");
    }
}
