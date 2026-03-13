using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using BooksSocialNetworkApi.Models;
using BooksSocialNetworkApi.Services;
using BooksSocialNetworkApi.Middleware;

var builder = WebApplication.CreateBuilder(args);
var inMemoryDatabaseRoot = new InMemoryDatabaseRoot();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<BooksSocialNetworkContext>(options =>
{
    options.UseInMemoryDatabase("BooksNetwork", inMemoryDatabaseRoot);
});

builder.Services.AddScoped<UserService>();
builder.Services.AddExceptionHandler<GlobalExceptionHandlerMiddleware>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
