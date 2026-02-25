using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/products/{id}", (int id) =>
{
    if (id == 1)
    {
        return Results.Ok(new { Id = 1, Name = "Laptop", Price = 1500.00 });
    }
    
    return Results.NotFound(new { Message = "Product not found" });
});

app.Run();