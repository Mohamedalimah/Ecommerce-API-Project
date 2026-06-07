using AutoMapper;
using ECommerceAPI.Common.DTOs.Category;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.DAL.Entities;
using ECommerceAPI.DAL.UnitOfWork;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.BLL.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ApiResponse<IEnumerable<CategoryDto>>> GetAllCategoriesAsync()
    {
        var categories = await _unitOfWork.Categories.GetAllAsync();
        var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);
        return ApiResponse<IEnumerable<CategoryDto>>.Success(categoryDtos, "Categories retrieved successfully.");
    }

    public async Task<ApiResponse<CategoryDto>> GetCategoryByIdAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetCategoryWithProductsAsync(id);
        if (category == null)
        {
            return ApiResponse<CategoryDto>.Failure("Category not found.", 404);
        }

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return ApiResponse<CategoryDto>.Success(categoryDto, "Category details retrieved successfully.");
    }

    public async Task<ApiResponse<CategoryDto>> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
    {
        var exists = await _unitOfWork.Categories.ExistsByNameAsync(createCategoryDto.Name);
        if (exists)
        {
            return ApiResponse<CategoryDto>.Failure("Category with the same name already exists.", 400);
        }

        var category = _mapper.Map<Category>(createCategoryDto);
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return ApiResponse<CategoryDto>.Success(categoryDto, "Category created successfully.", 201);
    }

    public async Task<ApiResponse<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryDto updateCategoryDto)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
        {
            return ApiResponse<CategoryDto>.Failure("Category not found.", 404);
        }

        var exists = await _unitOfWork.Categories.ExistsByNameAsync(updateCategoryDto.Name, id);
        if (exists)
        {
            return ApiResponse<CategoryDto>.Failure("Category with the same name already exists.", 400);
        }

        _mapper.Map(updateCategoryDto, category);
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        var categoryDto = _mapper.Map<CategoryDto>(category);
        return ApiResponse<CategoryDto>.Success(categoryDto, "Category updated successfully.");
    }

    public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
    {
        var category = await _unitOfWork.Categories.GetCategoryWithProductsAsync(id);
        if (category == null)
        {
            return ApiResponse<bool>.Failure("Category not found.", 404);
        }

        if (category.Products != null && category.Products.Any())
        {
            return ApiResponse<bool>.Failure("Cannot delete category because it contains active products.", 400);
        }

        _unitOfWork.Categories.Delete(category);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "Category deleted successfully.");
    }

    public async Task<ApiResponse<bool>> UpdateCategoryImageUrlAsync(int id, string imageUrl)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
        {
            return ApiResponse<bool>.Failure("Category not found.", 404);
        }

        category.ImageUrl = imageUrl;
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true, "Category image updated successfully.");
    }
}
