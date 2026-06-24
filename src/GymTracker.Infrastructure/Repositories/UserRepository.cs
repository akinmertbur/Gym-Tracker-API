using GymTracker.Domain.Entities;
using GymTracker.Domain.Interfaces;
using GymTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GymTracker.Infrastructure.Repositories;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public Task<User?> GetByUsernameAsync(string username) =>
        context.Users.FirstOrDefaultAsync(u => u.Username == username);

    public Task<bool> ExistsAsync(string username) =>
        context.Users.AnyAsync(u => u.Username == username);

    public async Task AddAsync(User user) => await context.Users.AddAsync(user);

    public Task SaveChangesAsync() => context.SaveChangesAsync();
}
