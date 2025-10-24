using Microsoft.OpenApi.Models;
using SalesAnalysisAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configurar puertos - Solo HTTP para evitar problemas de certificados
if (builder.Environment.IsDevelopment())
{
    builder.WebHost.UseUrls("http://localhost:5000");
}
else
{
    builder.WebHost.UseUrls("http://localhost:5000", "https://localhost:5001");
}

// Add services to the container.
builder.Services.AddControllers();

// Registrar el repositorio con inyección de dependencias e interfaz
builder.Services.AddScoped<ISalesAnalysisRepository, SalesAnalysisRepository>();

// Configurar CORS para localhost
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalhost", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configurar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Sales Analysis API",
        Version = "v1",
        Description = "API REST para proceso ETL de análisis de ventas utilizando ADO.NET",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Sales Analysis Team"
        }
    });
});

var app = builder.Build();

// Habilitar CORS antes de todo
app.UseCors("AllowLocalhost");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Sales Analysis API v1");
        c.RoutePrefix = string.Empty; // Swagger UI en la raíz (http://localhost:5000/)
    });
}

// Deshabilitar redirección HTTPS para evitar problemas con Swagger
// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Log de inicio
var urls = builder.Environment.IsDevelopment() 
    ? "http://localhost:5000" 
    : "http://localhost:5000, https://localhost:5001";
    
app.Logger.LogInformation("=================================================");
app.Logger.LogInformation("   Sales Analysis API - RUNNING");
app.Logger.LogInformation("=================================================");
app.Logger.LogInformation($"   URLs: {urls}");
app.Logger.LogInformation($"   Swagger UI: http://localhost:5000");
app.Logger.LogInformation($"   Environment: {builder.Environment.EnvironmentName}");
app.Logger.LogInformation("=================================================");

app.Run();
