using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API de Produtos",
        Version = "v1",
        Description = "API RESTful demonstrando operações CRUD",
        Contact = new OpenApiContact
        {
            Name = "Seu Nome",
            Email = "seu@email.com"
        }
    });

    // Incluir comentários XML (opcional)
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, xmlFile);
    if (System.IO.File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// CORS - Permitir requisições de outras origens
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
        c.RoutePrefix = string.Empty; // Swagger na raiz
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Endpoint de health check
app.MapGet("/health", () => new
{
    status = "healthy",
    timestamp = DateTime.Now
});

// Mensagem de boas-vindas
Console.WriteLine("╔════════════════════════════════════════╗");
Console.WriteLine("║   API RESTful iniciada com sucesso!   ║");
Console.WriteLine("╚════════════════════════════════════════╝");
Console.WriteLine();
Console.WriteLine("📚 Swagger UI: https://localhost:5001");
Console.WriteLine("🔍 Endpoints:");
Console.WriteLine("   GET    /api/produtos");
Console.WriteLine("   GET    /api/produtos/{id}");
Console.WriteLine("   POST   /api/produtos");
Console.WriteLine("   PUT    /api/produtos/{id}");
Console.WriteLine("   DELETE /api/produtos/{id}");
Console.WriteLine();

app.Run();
