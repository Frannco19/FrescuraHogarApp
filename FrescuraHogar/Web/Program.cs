var builder = WebApplication.CreateBuilder(args);

// 1. Servicios
builder.Services.AddControllers();
builder.Services.AddHealthChecks();

var app = builder.Build();

// 2. Pipeline HTTP
app.UseHttpsRedirection();
app.UseAuthorization();

// 3. Endpoints
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
