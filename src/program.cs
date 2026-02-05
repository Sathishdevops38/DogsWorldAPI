using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// Enable standard IIS integration
app.UseStaticFiles();

// Sample Data
var dogs = new[]
{
    new { Id = 1, Breed = "Golden Retriever", Status = "Healthy" },
    new { Id = 2, Breed = "German Shepherd", Status = "Active" },
    new { Id = 3, Breed = "Indie", Status = "Adoptable" }
};

// API Endpoints
app.MapGet("/", () => "Welcome to DogsWorld API - IIS Deployment Successful!");

app.MapGet("/api/dogs", () => Results.Ok(dogs));

app.MapGet("/api/health", () => new { status = "UP", server = Environment.MachineName });

app.Run();