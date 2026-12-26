using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interfaces;

public interface IUserService
{
    Task<List<UserResponse>> GetAll();
    Task<UserResponse> Get(int id);
    Task<UserResponse> Create(CreateUserRequest request);
    Task Activate(int id);

    /// <param name="id">Usuario que se da de baja.</param>
    /// <param name="currentUserId">Admin que hace el pedido.</param>
    Task Deactivate(int id, int currentUserId);
}
