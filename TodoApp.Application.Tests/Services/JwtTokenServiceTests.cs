using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TodoApp.Application.Services;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.Tests.Services;

public class JwtTokenServiceTests
{
	[Fact]
	public void GenerateToken_ShouldReturnValidJwtWithExpectedClaims()
	{
		var settings = CreateSettings();
		var service = new JwtTokenService(settings);
		var user = new User
		{
			Id = Guid.NewGuid(),
			Name = "Alice",
			Email = "alice@example.com",
			PasswordHash = "hashed"
		};

		var token = service.GenerateToken(user);
		var handler = new JwtSecurityTokenHandler();
		var jwt = handler.ReadJwtToken(token);
		var principal = handler.ValidateToken(token, CreateValidationParameters(settings), out _);

		Assert.Equal(settings.Issuer, jwt.Issuer);
		Assert.Contains(settings.Audience, jwt.Audiences);
		Assert.Equal(user.Id.ToString(), principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
		Assert.Equal(user.Email, principal.FindFirst(ClaimTypes.Email)?.Value);
		Assert.Equal(user.Name, principal.FindFirst(ClaimTypes.Name)?.Value);
		Assert.True(jwt.ValidTo > DateTime.UtcNow);
	}

	[Fact]
	public void GenerateToken_ShouldPassValidationWithConfiguredKeyIssuerAndAudience()
	{
		var settings = CreateSettings();
		var service = new JwtTokenService(settings);
		var user = new User
		{
			Id = Guid.NewGuid(),
			Name = "Bob",
			Email = "bob@example.com",
			PasswordHash = "hashed"
		};

		var token = service.GenerateToken(user);
		var handler = new JwtSecurityTokenHandler();

		var principal = handler.ValidateToken(token, CreateValidationParameters(settings), out var validatedToken);

		Assert.NotNull(validatedToken);
		Assert.Equal(user.Email, principal.FindFirst(ClaimTypes.Email)!.Value);
	}

	private static TokenValidationParameters CreateValidationParameters(JwtTokenSettings settings)
	{
		return new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidIssuer = settings.Issuer,
			ValidateAudience = true,
			ValidAudience = settings.Audience,
			ValidateLifetime = true,
			ClockSkew = TimeSpan.Zero,
			ValidateIssuerSigningKey = true,
			IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.SecretKey))
		};
	}

	private static JwtTokenSettings CreateSettings()
	{
		return new JwtTokenSettings
		{
			SecretKey = "JwtUnitTestSecretKeyAtLeast32Characters!",
			Issuer = "TodoApp.Tests",
			Audience = "TodoApp.Tests.Client",
			ExpirationMinutes = 30
		};
	}
}
