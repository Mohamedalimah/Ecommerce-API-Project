using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Common.Constants;
using ECommerceAPI.Common.DTOs.Category;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IImageService _imageService;
    private readonly IValidator<CreateCategoryDto> _createValidator;
    private readonly IValidator<UpdateCategoryDto> _updateValidator;
    private readonly IWebHostEnvironment _env;

    public CategoriesController(
        ICategoryService categoryService,
        IImageService imageService,
        IValidator<CreateCategoryDto> createValidator,
        IValidator<UpdateCategoryDto> updateValidator,
        IWebHostEnvironment env)
    {
        _categoryService = categoryService;
        _imageService = imageService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _categoryService.GetAllCategoriesAsync();
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _categoryService.GetCategoryByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public async Task<IActionResult> Create([FromBody] CreateCategoryDto createCategoryDto)
    {
        var validationResult = await _createValidator.ValidateAsync(createCategoryDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<CategoryDto>.Failure(errors, "Validation failed.", 400));
        }

        var result = await _categoryService.CreateCategoryAsync(createCategoryDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto updateCategoryDto)
    {
        var validationResult = await _updateValidator.ValidateAsync(updateCategoryDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<CategoryDto>.Failure(errors, "Validation failed.", 400));
        }

        var result = await _categoryService.UpdateCategoryAsync(id, updateCategoryDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _categoryService.DeleteCategoryAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("{id:int}/image")]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        var uploadResult = await _imageService.UploadImageAsync(file, _env.WebRootPath);
        if (!uploadResult.IsSuccess)
        {
            return StatusCode(uploadResult.StatusCode, uploadResult);
        }

        var imageUrl = uploadResult.Data!;
        var updateResult = await _categoryService.UpdateCategoryImageUrlAsync(id, imageUrl);
        if (!updateResult.IsSuccess)
        {
            return StatusCode(updateResult.StatusCode, updateResult);
        }

        return Ok(ApiResponse<string>.Success(imageUrl, "Category image uploaded and updated successfully."));
    }
}
