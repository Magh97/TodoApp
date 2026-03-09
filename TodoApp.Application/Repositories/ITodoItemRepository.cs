using TodoApp.Domain.Entities;

namespace TodoApp.Application.Repositories;

public interface ITodoItemRepository
{
    public TodoItem? GetById(Guid id);
    public Task<TodoItem?> GetByIdAsync(Guid id);

    public IEnumerable<TodoItem>? GetByUserId(Guid userId);
    public Task<IEnumerable<TodoItem>?> GetByUserIdAsync(Guid userId);

    public IEnumerable<TodoItem>? GetAll();
    public Task<IEnumerable<TodoItem>?> GetAllAsync();

    public TodoItem Add(TodoItem item);
    public Task<TodoItem> AddAsync(TodoItem item);

    public void Update(TodoItem item);
    public Task UpdateAsync(TodoItem item);

    public void Delete(TodoItem item);
    public Task DeleteAsync(TodoItem item);
}
