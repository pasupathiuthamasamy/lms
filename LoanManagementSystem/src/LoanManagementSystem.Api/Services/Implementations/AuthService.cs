using ErrorOr;
using LoanManagementSystem.Api.Configurations;
using LoanManagementSystem.Api.Data;
using LoanManagementSystem.Api.Helpers;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Security.Interfaces;
using LoanManagementSystem.Api.Services.Interfaces;
using LoanManagementSystem.Core.DTOs.Auth;
using LoanManagementSystem.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementSystem.Api.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ISecurityService _securityService;

    public AuthService(
        AppDbContext dbContext,
        ISecurityService securityService,
        IPasswordHasher passwordHasher
    )
    {
        _dbContext = dbContext;
        _securityService = securityService;
        _passwordHasher = passwordHasher;
    }

    public async Task<ErrorOr<AuthResponse>> LoginAsync(LoginRequestDto request)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
        if (user == null)
            return Error.NotFound("User.NotFound", "User not found");

        bool isValid = _passwordHasher.VerifyPassword(
            user.PasswordHash,
            request.Password ?? string.Empty
        );
        if (!isValid)
            return Error.Validation("Authentication.InvalidCredentials", "Invalid credentials");

        var accessToken = await _securityService.GenerateTokenAsync(user);
        var refreshToken = await _securityService.GenerateRefreshTokenAsync();

        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.User_Id,
            Token = SecurityHelper.HashWithSha256(refreshToken),
            Expires = DateTime.UtcNow.AddDays(7),
        };

        await _dbContext.RefreshTokens.AddAsync(refreshTokenEntity);
        await _dbContext.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            RefreshTokenExpiry = refreshTokenEntity.Expires,
            UserId = user.User_Id.ToString(),
            Role = user.Role,
        };
    }

    public async Task<ErrorOr<LoginResponseDto>> SignupAsync(
        SignUpRequestDto request,
        UserRole role
    )
    {
        var existingUser = await _dbContext.Users.AnyAsync(u => u.Email == request.Email);
        if (existingUser)
            return Error.Conflict("User.AlreadyExists", "User with this email already exists");

        var user = await _dbContext.Users.AddAsync(
            new User
            {
                User_Id = Guid.NewGuid(),
                FullName = request.FullName,
                Email = request.Email ?? string.Empty,
                PasswordHash = _passwordHasher.HashPassword(request.Password ?? string.Empty),
                Role = role,
            }
        );
        await _dbContext.SaveChangesAsync();

        var loginResponse = await LoginAsync(
            new LoginRequestDto { Email = request.Email, Password = request.Password }
        );

        if (loginResponse.IsError)
        {
            _dbContext.Users.Remove(user.Entity);
            await _dbContext.SaveChangesAsync();
        }

        return new LoginResponseDto
        {
            AccessToken = loginResponse.Value.AccessToken,
            UserId = user.Entity.User_Id.ToString(),
            Role = user.Entity.Role,
        };
    }

    public async Task<ErrorOr<AuthResponse>> RefreshTokenAsync(string refreshToken)
    {
        var tokenHash = SecurityHelper.HashWithSha256(refreshToken);
        var tokenEntity = await _dbContext
            .RefreshTokens.Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == tokenHash);

        if (tokenEntity == null)
            return Error.Unauthorized("RefreshToken.NotFound", "Refresh token not found");
        if (tokenEntity.Expires < DateTime.UtcNow)
            return Error.Validation("RefreshToken.Expired", "Refresh token has expired");

        var user = tokenEntity.User;
        if (user == null)
            return Error.NotFound("User.NotFound", "User not found");

        var newAccessToken = await _securityService.GenerateTokenAsync(user);
        var newRefreshToken = await _securityService.GenerateRefreshTokenAsync();

        var refreshTokenEntity = new RefreshToken
        {
            UserId = user.User_Id,
            Token = SecurityHelper.HashWithSha256(newRefreshToken),
            Expires = DateTime.UtcNow.AddDays(7),
        };
        await _dbContext.RefreshTokens.AddAsync(refreshTokenEntity);
        await _dbContext.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            RefreshTokenExpiry = tokenEntity.Expires,
            UserId = user.User_Id.ToString(),
            Role = user.Role,
        };
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var logoutTokenHash = SecurityHelper.HashWithSha256(refreshToken);
        var tokenEntity = await _dbContext.RefreshTokens.FirstOrDefaultAsync(rt =>
            rt.Token == logoutTokenHash
        );
        if (tokenEntity != null)
        {
            tokenEntity.IsRevoked = true;
            await _dbContext.SaveChangesAsync();
        }
    }
}
