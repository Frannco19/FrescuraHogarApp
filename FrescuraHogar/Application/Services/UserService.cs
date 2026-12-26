using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(
        IUserRepository userRepository, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<UserResponse>> GetAll()
    {
        var users = await _userRepository.GetAll();
        return users.Select(UserResponse.From).ToList();
    }

    public async Task<UserResponse> Get(int id)
    {
        return UserResponse.From(await Search(id));
    }

    public async Task<UserResponse> Create(CreateUserRequest request)
    {
        if (await _userRepository.GetByEmail(request.Email) is not null)
            throw new DuplicateEntityException($"Ya existe un usuario con el email {request.Email}.");

        var role = request.Role ?? throw new DomainValidationException("El rol es obligatorio.");
        var user = new User(
            request.Username, request.Email, _passwordHasher.Hash(request.Password), role);

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync();

        return UserResponse.From(user);
    }

    public async Task Activate(int id)
    {
        var user = await Search(id);
        user.Activate();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task Deactivate(int id, int currentUserId)
    {
        // Así siempre queda al menos un Admin activo.
        if (id == currentUserId)
            throw new DomainValidationException("No podés desactivar tu propio usuario.");

        var user = await Search(id);
        user.Deactivate();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<User> Search(int id)
    {
        return await _userRepository.Get(id) ?? throw new EntityNotFoundException("el usuario", id);
    }
}
