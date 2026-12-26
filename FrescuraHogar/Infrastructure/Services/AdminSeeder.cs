using Application.Interfaces;
using Application.Models.Requests;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class InitialAdminOptions
{
    public const string SectionName = "InitialAdmin";

    public string Username { get; set; } = "Admin";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}

/// <summary>Crea el primer Admin al arrancar, porque no hay registro público de usuarios.</summary>
public class AdminSeeder
{
    private readonly IUserRepository _userRepository;
    private readonly IUserService _userService;
    private readonly InitialAdminOptions _options;
    private readonly ILogger<AdminSeeder> _logger;

    public AdminSeeder(
        IUserRepository userRepository,
        IUserService userService,
        IOptions<InitialAdminOptions> options,
        ILogger<AdminSeeder> logger)
    {
        _userRepository = userRepository;
        _userService = userService;
        _options = options.Value;
        _logger = logger;
    }

    public async Task CreateIfNeeded()
    {
        if (string.IsNullOrWhiteSpace(_options.Email) || string.IsNullOrWhiteSpace(_options.Password))
            return;

        try
        {
            if (await _userRepository.ActiveAdminExists())
                return;

            if (_options.Password.Length < 8)
                throw new DomainValidationException("InitialAdmin:Password debe tener al menos 8 caracteres.");

            await _userService.Create(new CreateUserRequest
            {
                Username = _options.Username,
                Email = _options.Email,
                Password = _options.Password,
                Role = Role.Admin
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
