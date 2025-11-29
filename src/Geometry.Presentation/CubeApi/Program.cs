using Geometry.Application;
using Geometry.Domain.CubeModel;
using Geometry.Domain.Cylinder;
using Geometry.Infrastructure.Persistence.EFCore;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add Swagger/OpenAPI UI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Cube API",
        Version = "v1",
        Description = "A REST API for managing geometric entities (cubes and cylinders).",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Geometry API Support"
        }
    });
});

// Configure database context
// For this assignment, we use an in-memory database so it runs
// without needing a real SQL Server or PostgreSQL instance.
builder.Services.AddDbContext<GeometryDbContext>(options =>
    options.UseInMemoryDatabase("GeometryDb"));

// Register repository implementations
builder.Services.AddScoped<ICubeRepository, CubeRepository>();
builder.Services.AddScoped<ICylinderRepository, CylinderRepository>();

// Register application services
builder.Services.AddScoped<CubeService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Enable Swagger UI for API documentation
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Cube API v1");
        c.RoutePrefix = "swagger"; // Swagger UI will be available at /swagger
    });
}

// If you want HTTPS later, you can uncomment this:
// app.UseHttpsRedirection();

// If you add auth later, you can uncomment this:
// app.UseAuthorization();

app.MapControllers();

app.Run();
