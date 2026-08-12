using Biblioteca.Common;

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar CORS para permitir peticiones de Swagger/Navegador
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

// 2. Habilitar CORS antes del enrutamiento
app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();