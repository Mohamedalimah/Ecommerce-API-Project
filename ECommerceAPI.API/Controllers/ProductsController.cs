using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Common.Constants;
using ECommerceAPI.Common.DTOs.Product;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IImageService _imageService;
    private readonly IValidator<CreateProductDto> _createValidator;
    private readonly IValidator<UpdateProductDto> _updateValidator;
    private readonly IWebHostEnvironment _env;

    public ProductsController(
        IProductService productService,
        IImageService imageService,
        IValidator<CreateProductDto> createValidator,
        IValidator<UpdateProductDto> updateValidator,
        IWebHostEnvironment env)
    {
        _productService = productService;
        _imageService = imageService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] ProductQueryParameters queryParameters)
    {
        var result = await _productService.GetProductsAsync(queryParameters);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _productService.GetProductByIdAsync(id);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPost]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public async Task<IActionResult> Create([FromBody] CreateProductDto createProductDto)
    {
        var validationResult = await _createValidator.ValidateAsync(createProductDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<ProductDto>.Failure(errors, "Validation failed.", 400));
        }

        var result = await _productService.CreateProductAsync(createProductDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto updateProductDto)
    {
        var validationResult = await _updateValidator.ValidateAsync(updateProductDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<ProductDto>.Failure(errors, "Validation failed.", 400));
        }

        var result = await _productService.UpdateProductAsync(id, updateProductDto);
        return StatusCode(result.StatusCode, result);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPolicies.AdminOnly)]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.DeleteProductAsync(id);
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
        var updateResult = await _productService.UpdateProductImageUrlAsync(id, imageUrl);
        if (!updateResult.IsSuccess)
        {
            return StatusCode(updateResult.StatusCode, updateResult);
        }

        return Ok(ApiResponse<string>.Success(imageUrl, "Product image uploaded and updated successfully."));
    }
}
