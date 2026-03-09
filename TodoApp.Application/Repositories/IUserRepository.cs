using TodoApp.Domain.Entities;

namespace TodoApp.Application.Repositories;

public interface IUserRepository
{
    public User? GetById(Guid userId);
    public Task<User?> GetByIdAsync(Guid userId);

    public User? GetByEmail(string email);
    public Task<User?> GetByEmailAsync(string email);

    public User Add(User user);
    public Task<User> AddAsync(User user);
}
