using Application.Interfaces;
using Application.Models.Requests;
using Application.Services;
using Application.Tests.Fakes;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Tests.Services;

public class UserServiceTests
{
    private readonly FakeUserRepository _repository = new();
    private readonly UserService _service;

    public UserServiceTests()
    {
        _service = new UserService(_repository, new FakeUnitOfWork(), new TestHasher());
    }

    [Fact]
    public async Task Create_StoresHashInsteadOfPassword()
    {
        var created = await _service.Create(Request("ana@test.com"));

        var saved = await _repository.Get(created.Id);
        Assert.Equal("hash(Password1!)", saved!.PasswordHash);
        Assert.Equal(Role.Employee, created.Role);
        Assert.True(created.IsActive);
    }

    [Fact]
    public async Task Create_WithDuplicateEmail_ThrowsIgnoringCase()
    {
        await _service.Create(Request("ana@test.com"));

        await Assert.ThrowsAsync<DuplicateEntityException>(() => _service.Create(Request("ANA@test.com")));
        Assert.Single(await _service.GetAll());
    }

    [Fact]
    public async Task Deactivate_AnotherUser_SetsInactive()
    {
        var admin = await _service.Create(Request("admin@test.com"));
        var employee = await _service.Create(Request("ana@test.com"));

        await _service.Deactivate(employee.Id, currentUserId: admin.Id);

        Assert.False((await _service.Get(employee.Id)).IsActive);
    }

    [Fact]
    public async Task Deactivate_Self_Throws()
    {
        var admin = await _service.Create(Request("admin@test.com"));

        await Assert.ThrowsAsync<DomainValidationException>(() => _service.Deactivate(admin.Id, currentUserId: admin.Id));
        Assert.True((await _service.Get(admin.Id)).IsActive);
    }

    private static CreateUserRequest Request(string email) =>
        new() { Username = "Ana", Email = email, Password = "Password1!", Role = Role.Employee };

    private class TestHasher : IPasswordHasher
    {
        public string Hash(string password) => $"hash({password})";

        public bool Verify(string password, string hash) => hash == Hash(password);
    }
}
