using System.Net.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpClient();

var app = builder.Build();

app.MapPost("/orders/{productId}", async (int productId, IHttpClientFactory httpClientFactory, IConfiguration configuration) =>
{
    var productServiceUrl = configuration["ProductServiceUrl"];
    var client = httpClientFactory.CreateClient();

    var response = await client.GetAsync($"{productServiceUrl}/products/{productId}");

    if (response.IsSuccessStatusCode)
    {
        return Results.Ok(new { Message = "Order created successfully", ProductId = productId });
    }

    return Results.BadRequest(new { Message = "Order creation failed. Product unavailable." });
});

app.Run();