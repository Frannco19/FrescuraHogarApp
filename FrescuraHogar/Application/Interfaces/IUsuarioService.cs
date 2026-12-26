using Application.Models.Requests;
using Application.Models.Responses;

namespace Application.Interfaces;

public interface IUsuarioService
{
    Task<List<UsuarioResponse>> GetAll();
    Task<UsuarioResponse> Get(int id);
    Task<UsuarioResponse> Crear(CrearUsuarioRequest request);
    Task Activar(int id);

    /// <param name="id">Usuario que se da de baja.</param>
    /// <param name="usuarioActualId">Admin que hace el pedido.</param>
    Task Desactivar(int id, int usuarioActualId);
}
