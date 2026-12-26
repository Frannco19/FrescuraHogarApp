using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(FrescuraHogarDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<User?> GetByEmail(string email)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
    }

    public async Task<bool> ActiveAdminExists()
    {
        return await _dbContext.Users.AnyAsync(u => u.Role == Role.Admin && u.IsActive);
    }
}
