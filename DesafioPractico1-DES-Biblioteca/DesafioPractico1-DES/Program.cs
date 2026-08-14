using Biblioteca.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
// Asegúrate de importar también el espacio de nombres de tu capa DAL o DbContext si es necesario

var builder = WebApplication.CreateBuilder(args);

// Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));

// Registrar servicios de BL y DAL
Biblioteca.BL.Services.ServiceCollectionExtensions.AddServiceConnector(builder.Services);

var app = builder.Build();

// Bloque para aplicar migraciones/crear tablas automáticamente en la base de datos de la nube
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        // Reemplaza 'Biblioteca.DAL.TuDbContextContext' con el nombre exacto de tu clase DbContext
        // var context = services.GetRequiredService<Biblioteca.DAL.TuDbContextContext>();
        // context.Database.Migrate(); // Usa esto si manejas migraciones formales
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al aplicar las migraciones a la base de datos.");
    }
}

app.UseCors("AllowAll");

// Habilitar Swagger siempre (sin el 'if')
app.UseSwagger();
app.UseSwaggerUI();

// Redirección para que al entrar a la raíz se vea Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();