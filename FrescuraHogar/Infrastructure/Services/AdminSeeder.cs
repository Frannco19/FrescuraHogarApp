using Application.Interfaces;
using Application.Models.Requests;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class AdminInicialOptions
{
    public const string Seccion = "AdminInicial";

    public string NombreUsuario { get; set; } = "Admin";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

/// <summary>Crea el primer Admin al arrancar, porque no hay registro público de usuarios.</summary>
public class AdminSeeder
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IUsuarioService _usuarioService;
    private readonly AdminInicialOptions _options;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        IUsuarioRepository usuarioRepository,
        IUsuarioService usuarioService,
        IOptions<AdminInicialOptions> options,
        ILogger<AdminSeeder> logger)
    {
        _usuarioRepository = usuarioRepository;
        _usuarioService = usuarioService;
        _options = options.Value;
        _logger = logger;
    }

    public async Task CrearSiHaceFalta()
    {
        if (string.IsNullOrWhiteSpace(_options.Email) || string.IsNullOrWhiteSpace(_options.Password))
            return;

        try
        {
            if (await _usuarioRepository.ExisteAdminActivo())
                return;

            if (_options.Password.Length < 8)
                throw new ValidacionException("AdminInicial:Password debe tener al menos 8 caracteres.");

            await _usuarioService.Crear(new CrearUsuarioRequest
            {
                NombreUsuario = _options.NombreUsuario,
                Email = _options.Email,
                Password = _options.Password,
                Rol = Rol.Admin
            });

            _logger.LogInformation("Se creó el primer Admin: {Email}", _options.Email);
        }
        catch (Exception exception)
        {
            // La API arranca igual, para que /health y /health/db ayuden a encontrar el problema.
            _logger.LogError(exception,
                "No se pudo crear el primer Admin. Revisá la conexión a PostgreSQL y que la migración esté aplicada.");
        }
    }
}
