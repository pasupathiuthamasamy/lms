using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FluentAssertions;
using LoanManagementSystem.Api.Configurations;
using LoanManagementSystem.Api.Models;
using LoanManagementSystem.Api.Security.Implementations;
using LoanManagementSystem.Core.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Razorpay.Api;

namespace LoanManagementSystem.Api.XUnitTests;

public class TokenGenerationTests
{
    public readonly SecurityService _securityService;
    public readonly JwtOptions _jwtOptions;
    public readonly User _user;

    public TokenGenerationTests()
    {
        _jwtOptions = new JwtOptions
        {
            Key = "TestKeyForJwtTokenGeneration12345",
            Issuer = "TestIssuer",
            Audience = "TestAudience",
            DurationInMinutes = 5,
        };

        var options = Options.Create(_jwtOptions);
        _securityService = new SecurityService(options);

        _user = new User
        {
            User_Id = Guid.NewGuid(),
            FullName = "Test User",
            Email = "test@example.com",
            Role = UserRole.Customer,
            PasswordHash = "TestPasswordHash",
            DateOfBirth = new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc),
        };
    }

    private static JwtSecurityToken DecodeToken(string token)
    {
        return new JwtSecurityTokenHandler().ReadJwtToken(token);
    }

    [Fact]
    public async Task GenerateTokenAsync_WithValidUser_ShouldReturnNonEmptyToken()
    {
        var token = await _securityService.GenerateTokenAsync(_user);

        token.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GenerateTokenAsync_WithValidUser_ShouldReturnWellFormedJwtTokenWithThreeParts()
    {
        var tokne = await _securityService.GenerateTokenAsync(_user);
        var parts = tokne.Split('.');

        parts.Should().HaveCount(3, "Token should have three parts separated by dots");
    }

    [Fact]
    public async Task GenerateTokenAsync_WithValidUser_ShouldContainValidSubJtiandIatClaims()
    {
        var token = await _securityService.GenerateTokenAsync(_user);
        var jwtToken = DecodeToken(token);

        var sub = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub)?.Value;
        var jti = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Jti)?.Value;
        var iat = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Iat)?.Value;

        sub.Should().NotBeNullOrEmpty("Sub claim should be present and not empty");
        sub.Should().NotBeNullOrWhiteSpace("Sub claim should not be whitespace");
        sub.Should().Be(_user.User_Id.ToString(), "Sub claim should match the user's ID");

        jti.Should().NotBeNullOrEmpty("Jti claim should be present and not empty");
        jti.Should().NotBeNullOrWhiteSpace("Jti claim should be present and not empty");
        Guid.TryParse(jti, out _).Should().BeTrue("Jti claim should be a valid GUID");

        iat.Should().NotBeNullOrEmpty("Iat claim should be present and not empty");
        iat.Should().NotBeNullOrWhiteSpace("Iat claim should not be whitespace");
        long.TryParse(iat, out _).Should().BeTrue("Iat claim should be a valid Unix timestamp");
    }

    [Fact]
    public async Task GenerateTokenAsync_WithValidUser_ShouldContainExpectedClaims()
    {
        var token = await _securityService.GenerateTokenAsync(_user);
        var jwtToken = DecodeToken(token);

        var name = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;
        var email = jwtToken
            .Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email)
            ?.Value;
        var role = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

        name.Should().Be(_user.FullName, "Name claim should match the user's full name");
        email.Should().Be(_user.Email, "Email claim should match the user's email");
        role.Should().Be(_user.Role.ToString(), "Role claim should match the user's role");
    }

    [Fact]
    public async Task GenerateTokenAsync_ShouldHaveCorrectIssuer()
    {
        var token = await _securityService.GenerateTokenAsync(_user);
        var jwtToken = DecodeToken(token);

        jwtToken
            .Issuer.Should()
            .Be(_jwtOptions.Issuer, "Issuer should match the configured issuer");
    }

    [Fact]
    public async Task GenerateTokenAsync_ShouldHaveCorrectAudience()
    {
        var token = await _securityService.GenerateTokenAsync(_user);
        var jwtToken = DecodeToken(token);

        jwtToken
            .Audiences.Should()
            .Contain(_jwtOptions.Audience, "Audience should match the configured audience");
    }

    [Fact]
    public async Task GeneratedToken_ShouldBeVerifiableWithCorrectKey()
    {
        var token = await _securityService.GenerateTokenAsync(_user);

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = _jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var act = () => tokenHandler.ValidateToken(token, validationParameters, out _);

        act.Should().NotThrow("Token should be valid and verifiable with the correct key");
    }

    [Fact]
    public async Task GeneratedToken_ShouldNotBeVerifiableWithWrongKey()
    {
        var token = await _securityService.GenerateTokenAsync(_user);

        var validationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = _jwtOptions.Issuer,
            ValidateAudience = true,
            ValidAudience = _jwtOptions.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("WrongKeyForTesting12345")
            ),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var act = () => tokenHandler.ValidateToken(token, validationParameters, out _);

        act.Should()
            .Throw<SecurityTokenInvalidSignatureException>(
                "Token should not be valid with an incorrect signing key"
            );
    }

    [Fact]
    public async Task GenerateTokenAsync_CalledTwice_ShouldGenerateDifferentTokensDueToUniqueJti()
    {
        var token1 = await _securityService.GenerateTokenAsync(_user);
        var token2 = await _securityService.GenerateTokenAsync(_user);

        token1
            .Should()
            .NotBe(
                token2,
                "Tokens generated at different times should be different due to unique Jti claim"
            );
    }

    [Fact]
    public async Task GenerateRefreshTokenAsync_ShouldNotReturnEmptyString()
    {
        var refreshToken = await _securityService.GenerateRefreshTokenAsync();

        refreshToken
            .Should()
            .NotBeNullOrWhiteSpace("Refresh token should not be null, empty, or whitespace");
        refreshToken.Should().NotBeNullOrEmpty("Refresh token should not be null or empty");
    }

    [Fact]
    public async Task GenerateRefreshTokenAsync_ShouldReturnValidBase64String()
    {
        var refreshToken = await _securityService.GenerateRefreshTokenAsync();

        var act = () => Convert.FromBase64String(refreshToken);
        act.Should().NotThrow("Refresh token should be a valid Base64 string");
    }

    [Theory]
    [InlineData(UserRole.Customer)]
    [InlineData(UserRole.Manager)]
    [InlineData(UserRole.Admin)]
    public async Task GenerateTokenAsync_ShouldIncludeCorrectRoleClaim(UserRole role)
    {
        _user.Role = role;

        var token = await _securityService.GenerateTokenAsync(_user);
        var jwtToken = DecodeToken(token);

        var roleClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
        roleClaim.Should().Be(role.ToString());
    }
}
