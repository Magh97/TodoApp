using TodoApp.Application.DTOs.Tasks;
using TodoApp.Application.Repositories;
using TodoApp.Application.Services;
using TodoApp.Domain.Entities;

namespace TodoApp.Application.Tests.Services;

public class TodoServiceTests
{
	[Fact]
	public void CreateTodoItem_ShouldCreateAndReturnTodo_WhenUserExists()
	{
		var userRepository = new InMemoryUserRepository();
		var todoRepository = new InMemoryTodoItemRepository();
		var user = CreateUser("alice@example.com", "Alice");
		userRepository.Add(user);
		var service = new TodoService(userRepository, todoRepository);

		var dto = new TodoItemCreateDto
		{
			Title = "Buy groceries",
			Description = "Milk, eggs, bread",
			DueDate = DateTime.UtcNow.AddDays(2)
		};

		var result = service.CreateTodoItem(user.Id, dto);

		Assert.Equal(dto.Title, result.Title);
		Assert.Equal(dto.Description, result.Description);
		Assert.Single(todoRepository.GetByUserId(user.Id)!);
	}

	[Fact]
	public void CreateTodoItem_ShouldThrow_WhenUserDoesNotExist()
	{
		var service = new TodoService(new InMemoryUserRepository(), new InMemoryTodoItemRepository());
		var dto = new TodoItemCreateDto { Title = "Task", Description = "Desc" };

		var exception = Assert.Throws<Exception>(() => service.CreateTodoItem(Guid.NewGuid(), dto));

		Assert.Equal("User not found.", exception.Message);
	}

	[Fact]
	public void GetTodoItems_ShouldReturnOnlyCurrentUserItems()
	{
		var userRepository = new InMemoryUserRepository();
		var todoRepository = new InMemoryTodoItemRepository();
		var user1 = CreateUser("user1@example.com", "User1");
		var user2 = CreateUser("user2@example.com", "User2");
		userRepository.Add(user1);
		userRepository.Add(user2);
		todoRepository.Add(CreateTodo(user1.Id, "U1 Task 1"));
		todoRepository.Add(CreateTodo(user1.Id, "U1 Task 2"));
		todoRepository.Add(CreateTodo(user2.Id, "U2 Task"));
		var service = new TodoService(userRepository, todoRepository);

		var result = service.GetTodoItems(user1.Id).ToList();

		Assert.Equal(2, result.Count);
		Assert.All(result, item => Assert.Contains("U1", item.Title));
	}

	[Fact]
	public void UpdateTodoItem_ShouldUpdateFields_WhenTodoBelongsToUser()
	{
		var userRepository = new InMemoryUserRepository();
		var todoRepository = new InMemoryTodoItemRepository();
		var user = CreateUser("bob@example.com", "Bob");
		userRepository.Add(user);
		var todo = CreateTodo(user.Id, "Old title");
		todo.Description = "Old desc";
		todoRepository.Add(todo);
		var service = new TodoService(userRepository, todoRepository);

		var updateDto = new TodoItemUpdateDto
		{
			Title = "New title",
			Description = "New desc",
			IsCompleted = true,
			DueDate = DateTime.UtcNow.AddDays(5)
		};

		var result = service.UpdateTodoItem(user.Id, todo.Id, updateDto);

		Assert.Equal("New title", result.Title);
		Assert.Equal("New desc", result.Description);
		Assert.True(result.IsCompleted);
	}

	[Fact]
	public void UpdateTodoItem_ShouldThrow_WhenTodoBelongsToAnotherUser()
	{
		var userRepository = new InMemoryUserRepository();
		var todoRepository = new InMemoryTodoItemRepository();
		var owner = CreateUser("owner@example.com", "Owner");
		var otherUser = CreateUser("other@example.com", "Other");
		userRepository.Add(owner);
		userRepository.Add(otherUser);
		var todo = CreateTodo(owner.Id, "Owner task");
		todoRepository.Add(todo);
		var service = new TodoService(userRepository, todoRepository);

		var updateDto = new TodoItemUpdateDto { Title = "Hack" };

		var exception = Assert.Throws<Exception>(() => service.UpdateTodoItem(otherUser.Id, todo.Id, updateDto));

		Assert.Equal("Todo item not found.", exception.Message);
	}

	[Fact]
	public void DeleteTodoItem_ShouldRemoveTodo_WhenTodoBelongsToUser()
	{
		var userRepository = new InMemoryUserRepository();
		var todoRepository = new InMemoryTodoItemRepository();
		var user = CreateUser("charlie@example.com", "Charlie");
		userRepository.Add(user);
		var todo = CreateTodo(user.Id, "Task to delete");
		todoRepository.Add(todo);
		var service = new TodoService(userRepository, todoRepository);

		service.DeleteTodoItem(user.Id, todo.Id);

		Assert.Null(todoRepository.GetById(todo.Id));
	}

	private static User CreateUser(string email, string name)
	{
		return new User
		{
			Id = Guid.NewGuid(),
			Email = email,
			Name = name,
			PasswordHash = "hashed"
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
			IsCompleted = false,
			CreatedAt = DateTime.UtcNow
		};
	}

	private sealed class InMemoryUserRepository : IUserRepository
	{
		private readonly List<User> _users = new();

		public User? GetById(Guid userId) => _users.FirstOrDefault(u => u.Id == userId);

		public Task<User?> GetByIdAsync(Guid userId) => Task.FromResult(GetById(userId));

		public User? GetByEmail(string email) =>
			_users.FirstOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));

		public Task<User?> GetByEmailAsync(string email) => Task.FromResult(GetByEmail(email));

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

	private sealed class InMemoryTodoItemRepository : ITodoItemRepository
	{
		private readonly List<TodoItem> _items = new();

		public TodoItem? GetById(Guid id) => _items.FirstOrDefault(i => i.Id == id);

		public Task<TodoItem?> GetByIdAsync(Guid id) => Task.FromResult(GetById(id));

		public IEnumerable<TodoItem>? GetByUserId(Guid userId) => _items.Where(i => i.UserId == userId).ToList();

		public Task<IEnumerable<TodoItem>?> GetByUserIdAsync(Guid userId) =>
			Task.FromResult<IEnumerable<TodoItem>?>(GetByUserId(userId));

		public IEnumerable<TodoItem>? GetAll() => _items.ToList();

		public Task<IEnumerable<TodoItem>?> GetAllAsync() => Task.FromResult<IEnumerable<TodoItem>?>(GetAll());

		public TodoItem Add(TodoItem item)
		{
			_items.Add(item);
			return item;
		}

		public Task<TodoItem> AddAsync(TodoItem item)
		{
			_items.Add(item);
			return Task.FromResult(item);
		}

		public void Update(TodoItem item)
		{
			var index = _items.FindIndex(i => i.Id == item.Id);
			if (index >= 0)
			{
				_items[index] = item;
			}
		}

		public Task UpdateAsync(TodoItem item)
		{
			Update(item);
			return Task.CompletedTask;
		}

		public void Delete(TodoItem item)
		{
			_items.RemoveAll(i => i.Id == item.Id);
		}

		public Task DeleteAsync(TodoItem item)
		{
			Delete(item);
			return Task.CompletedTask;
		}
	}
}
