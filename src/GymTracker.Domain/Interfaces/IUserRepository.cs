using GymTracker.Domain.Entities;

namespace GymTracker.Domain.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username);
    Task<bool> ExistsAsync(string username);
    Task AddAsync(User user);
    Task SaveChangesAsync();
}
