using TodoApp.Application.DTOs.Auth;
using TodoApp.Application.Helpers;
using TodoApp.Application.Repositories;
using TodoApp.Application.Services;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.Tests.Services;

public class AuthServiceTests
{
	[Fact]
	public void Register_ShouldCreateUserAndReturnToken_WhenEmailIsAvailable()
	{
		var repository = new InMemoryUserRepository();
		var authService = CreateAuthService(repository);
		var registerDto = new RegisterDto
		{
			UserName = "Alice",
			Email = "alice@example.com",
			Password = "P@ssw0rd123!"
		};

		var result = authService.Register(registerDto);

		Assert.False(string.IsNullOrWhiteSpace(result.Token));
		Assert.True(result.Expiration > DateTime.UtcNow);

		var createdUser = repository.GetByEmail(registerDto.Email);
		Assert.NotNull(createdUser);
		Assert.Equal(registerDto.UserName, createdUser!.Name);
		Assert.NotEqual(registerDto.Password, createdUser.PasswordHash);
		Assert.True(PasswordHasher.VerifyPassword(registerDto.Password, createdUser.PasswordHash));
	}

	[Fact]
	public void Register_ShouldThrow_WhenEmailAlreadyExists()
	{
		var repository = new InMemoryUserRepository();
		repository.Add(new User
		{
			Id = Guid.NewGuid(),
			Name = "Existing User",
			Email = "existing@example.com",
			PasswordHash = PasswordHasher.HashPassword("ExistingPassword123!")
		});
		var authService = CreateAuthService(repository);

		var registerDto = new RegisterDto
		{
			UserName = "New User",
			Email = "existing@example.com",
			Password = "P@ssw0rd123!"
		};

		var exception = Assert.Throws<Exception>(() => authService.Register(registerDto));

		Assert.Equal("Email is already taken.", exception.Message);
	}

	[Fact]
	public void Login_ShouldReturnToken_WhenCredentialsAreValid()
	{
		var repository = new InMemoryUserRepository();
		var user = new User
		{
			Id = Guid.NewGuid(),
			Name = "Bob",
			Email = "bob@example.com",
			PasswordHash = PasswordHasher.HashPassword("ValidPassword123!")
		};
		repository.Add(user);
		var authService = CreateAuthService(repository);

		var loginDto = new LoginDto
		{
			Email = "bob@example.com",
			Password = "ValidPassword123!"
		};

		var result = authService.Login(loginDto);

		Assert.False(string.IsNullOrWhiteSpace(result.Token));
		Assert.True(result.Expiration > DateTime.UtcNow);
	}

	[Fact]
	public void Login_ShouldThrow_WhenPasswordIsInvalid()
	{
		var repository = new InMemoryUserRepository();
		repository.Add(new User
		{
			Id = Guid.NewGuid(),
			Name = "Charlie",
			Email = "charlie@example.com",
			PasswordHash = PasswordHasher.HashPassword("RightPassword123!")
		});
		var authService = CreateAuthService(repository);

		var loginDto = new LoginDto
		{
			Email = "charlie@example.com",
			Password = "WrongPassword!"
		};

		var exception = Assert.Throws<Exception>(() => authService.Login(loginDto));

		Assert.Equal("Invalid email or password.", exception.Message);
	}

	[Fact]
	public void Login_ShouldThrow_WhenEmailDoesNotExist()
	{
		var repository = new InMemoryUserRepository();
		var authService = CreateAuthService(repository);

		var loginDto = new LoginDto
		{
			Email = "unknown@example.com",
			Password = "AnyPassword123!"
		};

		var exception = Assert.Throws<Exception>(() => authService.Login(loginDto));

		Assert.Equal("Invalid email or password.", exception.Message);
	}

	private static AuthService CreateAuthService(IUserRepository repository)
	{
		var jwtSettings = new JwtTokenSettings
		{
			SecretKey = "UnitTestSuperSecretKeyAtLeast32Chars!",
			Issuer = "TodoApp.Tests",
			Audience = "TodoApp.Tests.Client",
			ExpirationMinutes = 60
		};

		var jwtService = new JwtTokenService(jwtSettings);
		return new AuthService(repository, jwtService);
	}

	private sealed class InMemoryUserRepository : IUserRepository
	{
		private readonly List<User> _users = new();

		public User? GetById(Guid userId)
		{
			return _users.FirstOrDefault(u => u.Id == userId);
		}

		public Task<User?> GetByIdAsync(Guid userId)
		{
			return Task.FromResult(GetById(userId));
		}

		public User? GetByEmail(string email)
		{
			return _users.FirstOrDefault(u =>
				string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));
		}

		public Task<User?> GetByEmailAsync(string email)
		{
			return Task.FromResult(GetByEmail(email));
		}

		public User Add(User user)
		{
			_users.Add(user);
			return user;
		}

		public Task<User> AddAsync(User user)
		{
			_users.Add(user);
			return Task.FromResult(user);
		}
	}
}
