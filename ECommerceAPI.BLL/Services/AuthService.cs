using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ECommerceAPI.Common.Constants;
using ECommerceAPI.Common.DTOs.Auth;
using ECommerceAPI.Common.Responses;
using ECommerceAPI.DAL.Entities;
using ECommerceAPI.BLL.Services.Interfaces;

namespace ECommerceAPI.BLL.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public AuthService(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto registerDto)
    {
        var userExists = await _userManager.FindByEmailAsync(registerDto.Email);
        if (userExists != null)
        {
            return ApiResponse<AuthResponseDto>.Failure("User already exists with this email.", 400);
        }

        var user = new ApplicationUser
        {
            Email = registerDto.Email,
            UserName = registerDto.Email,
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            SecurityStamp = Guid.NewGuid().ToString()
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return ApiResponse<AuthResponseDto>.Failure(errors, "User registration failed.", 400);
        }

        // Assign default User role
        await _userManager.AddToRoleAsync(user, AppRoles.User);

        var roles = await _userManager.GetRolesAsync(user);
        var tokenResponse = GenerateJwtToken(user, roles);

        return ApiResponse<AuthResponseDto>.Success(tokenResponse, "User registered successfully.", 201);
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
        {
            return ApiResponse<AuthResponseDto>.Failure("Invalid email or password.", 401);
        }

        var roles = await _userManager.GetRolesAsync(user);
        var tokenResponse = GenerateJwtToken(user, roles);

        return ApiResponse<AuthResponseDto>.Success(tokenResponse, "Logged in successfully.", 200);
    }

    private AuthResponseDto GenerateJwtToken(ApplicationUser user, IList<string> roles)
    {
        var authClaims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("FullName", $"{user.FirstName} {user.LastName}")
        };

        foreach (var role in roles)
        {
            authClaims.Add(new Claim(ClaimTypes.Role, role));
        }

        var jwtKey = _configuration["Jwt:Key"] ?? "SuperSecretKeyNeedToChangeThisAtLeast32BytesLong!";
        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        
        var expireMinutesStr = _configuration["Jwt:ExpireMinutes"] ?? "60";
        double.TryParse(expireMinutesStr, out var expireMinutes);
        if (expireMinutes <= 0) expireMinutes = 60;

        var expiration = DateTime.UtcNow.AddMinutes(expireMinutes);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"] ?? "ECommerceAPI",
            audience: _configuration["Jwt:Audience"] ?? "ECommerceAPI",
            expires: expiration,
            claims: authClaims,
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
        );

        return new AuthResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            Expiration = expiration,
            Email = user.Email ?? string.Empty,
            FullName = $"{user.FirstName} {user.LastName}",
            Roles = roles
        };
    }
}
