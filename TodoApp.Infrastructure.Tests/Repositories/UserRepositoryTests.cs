using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Repositories;

namespace TodoApp.Infrastructure.Tests.Repositories;

public class UserRepositoryTests
{
	[Fact]
	public void Add_ShouldPersistUser()
	{
		using var context = CreateContext();
		var repository = new UserRepository(context);
		var user = CreateUser("john@example.com", "John");

		var result = repository.Add(user);

		Assert.Equal(user.Id, result.Id);
		Assert.Equal(1, context.Users.Count());
	}

	[Fact]
	public async Task AddAsync_ShouldPersistUser()
	{
		await using var context = CreateContext();
		var repository = new UserRepository(context);
		var user = CreateUser("anna@example.com", "Anna");

		var result = await repository.AddAsync(user);

		Assert.Equal(user.Id, result.Id);
		Assert.Equal(1, await context.Users.CountAsync());
	}

	[Fact]
	public void GetById_ShouldReturnUser_WhenExists()
	{
		using var context = CreateContext();
		var user = CreateUser("eva@example.com", "Eva");
		context.Users.Add(user);
		context.SaveChanges();
		var repository = new UserRepository(context);

		var result = repository.GetById(user.Id);

		Assert.NotNull(result);
		Assert.Equal(user.Email, result!.Email);
	}

	[Fact]
	public async Task GetByEmailAsync_ShouldReturnUser_WhenExists()
	{
		await using var context = CreateContext();
		var user = CreateUser("mike@example.com", "Mike");
		await context.Users.AddAsync(user);
		await context.SaveChangesAsync();
		var repository = new UserRepository(context);

		var result = await repository.GetByEmailAsync("mike@example.com");

		Assert.NotNull(result);
		Assert.Equal(user.Id, result!.Id);
	}

	[Fact]
	public void GetByEmail_ShouldReturnNull_WhenNotFound()
	{
		using var context = CreateContext();
		var repository = new UserRepository(context);

		var result = repository.GetByEmail("missing@example.com");

		Assert.Null(result);
	}

	private static AppDbContext CreateContext()
	{
		var options = new DbContextOptionsBuilder<AppDbContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString())
			.Options;

		return new AppDbContext(options);
	}

	private static User CreateUser(string email, string name)
	{
		return new User
		{
			Id = Guid.NewGuid(),
			Name = name,
			Email = email,
			PasswordHash = "hashed-password"
		};
	}
}
