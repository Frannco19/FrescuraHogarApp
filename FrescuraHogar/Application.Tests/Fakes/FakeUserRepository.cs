using Domain.Entities;
using Domain.Enums;
using Domain.Interfaces;

namespace Application.Tests.Fakes;

public class FakeUserRepository : FakeRepository<User>, IUserRepository
{
    public Task<User?> GetByEmail(string email) =>
        Task.FromResult(_items.Find(u => u.Email == email.Trim().ToLowerInvariant()));

    public Task<bool> ActiveAdminExists() =>
        Task.FromResult(_items.Exists(u => u is { Role: Role.Admin, IsActive: true }));
}
