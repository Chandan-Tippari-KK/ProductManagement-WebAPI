using ProductManagement.Domain.Entities;

namespace ProductManagement.Application.Interfaces.Users;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task<User?> GetByIdAsync(int id);

    Task<User> CreateAsync(User user);
}
