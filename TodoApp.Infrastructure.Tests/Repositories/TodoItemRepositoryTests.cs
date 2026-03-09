using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities;
using TodoApp.Infrastructure.Repositories;

namespace TodoApp.Infrastructure.Tests.Repositories;

public class TodoItemRepositoryTests
{
	[Fact]
	public void AddAndGetById_ShouldPersistAndReturnTodo()
	{
		using var context = CreateContext();
		var user = CreateUser("alice@example.com", "Alice");
		context.Users.Add(user);
		context.SaveChanges();
		var repository = new TodoItemRepository(context);
		var todo = CreateTodo(user.Id, "Write tests");

		var added = repository.Add(todo);
		var fetched = repository.GetById(added.Id);

		Assert.NotNull(fetched);
		Assert.Equal("Write tests", fetched!.Title);
	}

	[Fact]
	public async Task AddAsyncAndGetByIdAsync_ShouldPersistAndReturnTodo()
	{
		await using var context = CreateContext();
		var user = CreateUser("bob@example.com", "Bob");
		await context.Users.AddAsync(user);
		await context.SaveChangesAsync();
		var repository = new TodoItemRepository(context);
		var todo = CreateTodo(user.Id, "Async test");

		var added = await repository.AddAsync(todo);
		var fetched = await repository.GetByIdAsync(added.Id);

		Assert.NotNull(fetched);
		Assert.Equal("Async test", fetched!.Title);
	}

	[Fact]
	public void GetByUserId_ShouldReturnOnlyItemsForGivenUser()
	{
		using var context = CreateContext();
		var user1 = CreateUser("u1@example.com", "U1");
		var user2 = CreateUser("u2@example.com", "U2");
		context.Users.AddRange(user1, user2);
		context.TodoItems.AddRange(
			CreateTodo(user1.Id, "U1 Task 1"),
			CreateTodo(user1.Id, "U1 Task 2"),
			CreateTodo(user2.Id, "U2 Task"));
		context.SaveChanges();
		var repository = new TodoItemRepository(context);

		var result = repository.GetByUserId(user1.Id)!.ToList();

		Assert.Equal(2, result.Count);
		Assert.All(result, item => Assert.Equal(user1.Id, item.UserId));
	}

	[Fact]
	public void Update_ShouldPersistChanges()
	{
		using var context = CreateContext();
		var user = CreateUser("update@example.com", "Updater");
		context.Users.Add(user);
		var todo = CreateTodo(user.Id, "Old title");
		context.TodoItems.Add(todo);
		context.SaveChanges();
		var repository = new TodoItemRepository(context);

		todo.Title = "New title";
		todo.IsCompleted = true;
		repository.Update(todo);

		var updated = context.TodoItems.Find(todo.Id);
		Assert.NotNull(updated);
		Assert.Equal("New title", updated!.Title);
		Assert.True(updated.IsCompleted);
	}

	[Fact]
	public async Task DeleteAsync_ShouldRemoveItem()
	{
		await using var context = CreateContext();
		var user = CreateUser("delete@example.com", "Deleter");
		await context.Users.AddAsync(user);
		var todo = CreateTodo(user.Id, "To delete");
		await context.TodoItems.AddAsync(todo);
		await context.SaveChangesAsync();
		var repository = new TodoItemRepository(context);

		await repository.DeleteAsync(todo);

		var deleted = await context.TodoItems.FindAsync(todo.Id);
		Assert.Null(deleted);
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

	private static TodoItem CreateTodo(Guid userId, string title)
	{
		return new TodoItem
		{
			Id = Guid.NewGuid(),
			UserId = userId,
			Title = title,
			Description = "Description",
			CreatedAt = DateTime.UtcNow,
			IsCompleted = false
		};
	}
}
