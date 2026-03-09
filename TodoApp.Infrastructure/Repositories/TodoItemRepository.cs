using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities;
using TodoApp.Application.Repositories;

namespace TodoApp.Infrastructure.Repositories;

public class TodoItemRepository: ITodoItemRepository
{
    private readonly AppDbContext _dbContext;

    public TodoItemRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public TodoItem Add(TodoItem item)
    {
        _dbContext.TodoItems.Add(item);
        _dbContext.SaveChanges();
        return item;
    }

    public async Task<TodoItem> AddAsync(TodoItem item)
    {
        await _dbContext.TodoItems.AddAsync(item);
        await _dbContext.SaveChangesAsync();
        return item;
    }

    public void Delete(TodoItem item)
    {
        _dbContext.TodoItems.Remove(item);
        _dbContext.SaveChanges();
    }

    public async Task DeleteAsync(TodoItem item)
    {
        _dbContext.TodoItems.Remove(item);
        await _dbContext.SaveChangesAsync();
    }

    public IEnumerable<TodoItem>? GetAll()
    {
        return _dbContext.TodoItems.ToList();
    }

    public async Task<IEnumerable<TodoItem>?> GetAllAsync()
    {
        return await _dbContext.TodoItems.ToListAsync();
    }

    public TodoItem? GetById(Guid id)
    {
        return _dbContext.TodoItems.Find(id);
    }

    public async Task<TodoItem?> GetByIdAsync(Guid id)
    {
        return await _dbContext.TodoItems.FindAsync(id);

    }

    public IEnumerable<TodoItem>? GetByUserId(Guid userId)
    {
        return _dbContext.TodoItems.Where(item => item.UserId == userId).ToList();
    }

    public async Task<IEnumerable<TodoItem>?> GetByUserIdAsync(Guid userId)
    {
        return await _dbContext.TodoItems.Where(item => item.UserId == userId).ToListAsync();
    }

    public void Update(TodoItem item)
    {
        _dbContext.TodoItems.Update(item);
        _dbContext.SaveChanges();
    }

    public async Task UpdateAsync(TodoItem item)
    {
        _dbContext.TodoItems.Update(item);
        await _dbContext.SaveChangesAsync();
    }
}