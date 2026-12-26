using Application.Interfaces;
using Application.Models.Requests;
using Application.Services;
using Application.Tests.Fakes;
using Domain.Enums;
using Domain.Exceptions;

namespace Application.Tests.Services;

public class UsuarioServiceTests
{
    private readonly FakeUsuarioRepository _repository = new();
    private readonly UsuarioService _service;

    public UsuarioServiceTests()
    {
        _service = new UsuarioService(_repository, _repository, new HasherDePrueba());
    }

    [Fact]
    public async Task Crear_GuardaElHashYNoLaPassword()
    {
        var creado = await _service.Crear(Request("ana@test.com"));

        var guardado = await _repository.Get(creado.Id);
        Assert.Equal("hash(Password1!)", guardado!.PasswordHash);
        Assert.Equal(Rol.Empleado, creado.Rol);
        Assert.True(creado.Activo);
    }

    [Fact]
    public async Task Crear_ConEmailRepetido_LanzaExcepcionAunqueCambienLasMayusculas()
    {
        await _service.Crear(Request("ana@test.com"));

        await Assert.ThrowsAsync<EntidadDuplicadaException>(() => _service.Crear(Request("ANA@test.com")));
        Assert.Single(await _service.GetAll());
    }

    [Fact]
    public async Task Desactivar_AOtroUsuario_LoDejaInactivo()
    {
        var admin = await _service.Crear(Request("admin@test.com"));
        var empleado = await _service.Crear(Request("ana@test.com"));

        await _service.Desactivar(empleado.Id, usuarioActualId: admin.Id);

        Assert.False((await _service.Get(empleado.Id)).Activo);
    }

    [Fact]
    public async Task Desactivar_ASiMismo_LanzaExcepcion()
    {
        var admin = await _service.Crear(Request("admin@test.com"));

        await Assert.ThrowsAsync<ValidacionException>(() => _service.Desactivar(admin.Id, usuarioActualId: admin.Id));
        Assert.True((await _service.Get(admin.Id)).Activo);
    }

    private static CrearUsuarioRequest Request(string email) =>
        new() { NombreUsuario = "Ana", Email = email, Password = "Password1!", Rol = Rol.Empleado };

    private class HasherDePrueba : IPasswordHasher
    {
        public string Hash(string password) => $"hash({password})";

        public bool Verificar(string password, string hash) => hash == Hash(password);
    }
}
