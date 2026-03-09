using TodoApp.Application.Repositories;
using TodoApp.Application.DTOs;
using TodoApp.Application.DTOs.Tasks;

namespace TodoApp.Application.Services;

public class TodoService
{
    private readonly IUserRepository _userRepository;
    private readonly ITodoItemRepository _todoItemRepository;

    public TodoService(IUserRepository userRepository, ITodoItemRepository todoItemRepository)
    {
        _userRepository = userRepository;
        _todoItemRepository = todoItemRepository;
    }

    public TodoItemResponseDto CreateTodoItem(Guid userId, TodoItemCreateDto itemCreateDto)
    {
        var user = _userRepository.GetById(userId);
        if (user == null)
        {
            throw new Exception("User not found.");
        }

        var todoItem = new Domain.Entities.TodoItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = itemCreateDto.Title,
            Description = itemCreateDto.Description,
            DueDate = itemCreateDto.DueDate
        };

        _todoItemRepository.Add(todoItem);

        return new TodoItemResponseDto
        {
            Id = todoItem.Id,
            Title = todoItem.Title,
            Description = todoItem.Description,
            IsCompleted = todoItem.IsCompleted,
            CreatedAt = todoItem.CreatedAt,
            DueDate = todoItem.DueDate
        };

    }

    public async Task<TodoItemResponseDto> CreateTodoItemAsync(Guid userId, TodoItemCreateDto itemCreateDto)
    {
        var user  = await _userRepository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new Exception("User not found.");
        }

        var todoItem = new Domain.Entities.TodoItem
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = itemCreateDto.Title,
            Description = itemCreateDto.Description,
            DueDate = itemCreateDto.DueDate
        };

        await _todoItemRepository.AddAsync(todoItem);

        return new TodoItemResponseDto
        {
            Id = todoItem.Id,
            Title = todoItem.Title,
            Description = todoItem.Description,
            IsCompleted = todoItem.IsCompleted,
            CreatedAt = todoItem.CreatedAt,
            DueDate = todoItem.DueDate
        };
    }

    public IEnumerable<TodoItemResponseDto> GetTodoItems(Guid userId)
    {
        var items = _todoItemRepository.GetByUserId(userId);
        return items!.Select(item => new TodoItemResponseDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            CreatedAt = item.CreatedAt,
            DueDate = item.DueDate
        });
    }

    public async Task<IEnumerable<TodoItemResponseDto>> GetTodoItemsAsync(Guid userId)
    {
        var items = await _todoItemRepository.GetByUserIdAsync(userId);
        return items!.Select(item => new TodoItemResponseDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            CreatedAt = item.CreatedAt,
            DueDate = item.DueDate
        });
    }

    public TodoItemResponseDto UpdateTodoItem(Guid userId, Guid itemId, TodoItemUpdateDto itemUpdateDto)
    {
        var item = _todoItemRepository.GetById(itemId);
        if (item == null || item.UserId != userId)
        {
            throw new Exception("Todo item not found.");
        }

        item.Title = itemUpdateDto.Title;
        item.Description = itemUpdateDto.Description!;
        item.IsCompleted = itemUpdateDto.IsCompleted;
        item.DueDate = itemUpdateDto.DueDate;

        _todoItemRepository.Update(item);

        return new TodoItemResponseDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            CreatedAt = item.CreatedAt,
            DueDate = item.DueDate
        };
    }

    public async Task<TodoItemResponseDto> UpdateTodoItemAsync(Guid userId, Guid itemId, TodoItemUpdateDto itemUpdateDto)
    {
        var item = await _todoItemRepository.GetByIdAsync(itemId);
        if (item == null || item.UserId != userId)
        {
            throw new Exception("Todo item not found.");
        }

        item.Title = itemUpdateDto.Title;
        item.Description = itemUpdateDto.Description!;
        item.IsCompleted = itemUpdateDto.IsCompleted;
        item.DueDate = itemUpdateDto.DueDate;

        await _todoItemRepository.UpdateAsync(item);

        return new TodoItemResponseDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            CreatedAt = item.CreatedAt,
            DueDate = item.DueDate
        };
    }

    public void DeleteTodoItem(Guid userId, Guid itemId)
    {
        var item = _todoItemRepository.GetById(itemId);
        if (item == null || item.UserId != userId)
        {
            throw new Exception("Todo item not found.");
        }

        _todoItemRepository.Delete(item);
    }

    public async Task DeleteTodoItemAsync(Guid userId, Guid itemId)
    {
        var item = await _todoItemRepository.GetByIdAsync(itemId);
        if (item == null || item.UserId != userId)
        {
            throw new Exception("Todo item not found.");
        }

        await _todoItemRepository.DeleteAsync(item);
    }
}