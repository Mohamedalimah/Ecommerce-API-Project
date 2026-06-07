using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ECommerceAPI.Common.DTOs.Auth;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<RegisterDto> _registerValidator;
    private readonly IValidator<LoginDto> _loginValidator;

    public AuthController(
        IAuthService authService,
        IValidator<RegisterDto> registerValidator,
        IValidator<LoginDto> loginValidator)
    {
        _authService = authService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        var validationResult = await _registerValidator.ValidateAsync(registerDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<AuthResponseDto>.Failure(errors, "Validation failed.", 400));
        }

        var result = await _authService.RegisterAsync(registerDto);
        if (!result.IsSuccess)
        {
            return StatusCode(result.StatusCode, result);
        }

        return StatusCode(result.StatusCode, result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var validationResult = await _loginValidator.ValidateAsync(loginDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(ApiResponse<AuthResponseDto>.Failure(errors, "Validation failed.", 400));
        }

        var result = await _authService.LoginAsync(loginDto);
        if (!result.IsSuccess)
        {
            return StatusCode(result.StatusCode, result);
        }

        return StatusCode(result.StatusCode, result);
    }
}
