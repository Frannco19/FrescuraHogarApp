namespace Infrastructure.ExternalApis;

public class DolarApiOptions
{
    public const string SectionName = "DolarApi";

    public string BaseUrl { get; set; } = "https://dolarapi.com/";

    /// <summary>Durante este tiempo se reutiliza la cotización, sin volver a consultar la API.</summary>
    public int CacheMinutes { get; set; } = 10;

    /// <summary>Espera antes del primer reintento. Se duplica en cada uno.</summary>
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(1);
}
