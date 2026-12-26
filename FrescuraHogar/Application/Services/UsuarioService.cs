using Application.Interfaces;
using Application.Models.Requests;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;

    public UsuarioService(
        IUsuarioRepository usuarioRepository, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
    {
        _usuarioRepository = usuarioRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }

    public async Task<List<UsuarioResponse>> GetAll()
    {
        var usuarios = await _usuarioRepository.GetAll();
        return usuarios.Select(UsuarioResponse.Desde).ToList();
    }

    public async Task<UsuarioResponse> Get(int id)
    {
        return UsuarioResponse.Desde(await Buscar(id));
    }

    public async Task<UsuarioResponse> Crear(CrearUsuarioRequest request)
    {
        if (await _usuarioRepository.GetByEmail(request.Email) is not null)
            throw new EntidadDuplicadaException($"Ya existe un usuario con el email {request.Email}.");

        var rol = request.Rol ?? throw new ValidacionException("El rol es obligatorio.");
        var usuario = new Usuario(
            request.NombreUsuario, request.Email, _passwordHasher.Hash(request.Password), rol);

        _usuarioRepository.Add(usuario);
        await _unitOfWork.SaveChangesAsync();

        return UsuarioResponse.Desde(usuario);
    }

    public async Task Activar(int id)
    {
        var usuario = await Buscar(id);
        usuario.Activar();
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task Desactivar(int id, int usuarioActualId)
    {
        // Así siempre queda al menos un Admin activo.
        if (id == usuarioActualId)
            throw new ValidacionException("No podés desactivar tu propio usuario.");

        var usuario = await Buscar(id);
        usuario.Desactivar();
        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<Usuario> Buscar(int id)
    {
        return await _usuarioRepository.Get(id) ?? throw new EntidadNoEncontradaException("Usuario", id);
    }
}
