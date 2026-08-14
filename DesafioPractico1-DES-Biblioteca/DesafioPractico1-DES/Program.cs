using Biblioteca.Common;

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