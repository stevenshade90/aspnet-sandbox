using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection; 
using Microsoft.OpenApi.Models;

namespace open_api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var _fruit = new ConcurrentDictionary<string, Fruit>()
            {
                ["1"] = new Fruit("Apple", 10),
                ["2"] = new Fruit("Banana", 20),
                ["3"] = new Fruit("Orange", 30)
            };

            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(x =>
                x.SwaggerDoc("v1", new OpenApiInfo() 
                { 
                    Title = "Fruits",
                    Description = "An API for interacting with various types of fruit in stock",
                    Version = "1.0.0.0"
                }));

            WebApplication app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.MapGet("/name/{name}", 
                [EndpointNameAttribute("GetName")]
                [EndpointSummaryAttribute("Gets a fruit by key")]
                [EndpointDescriptionAttribute("Fetches a fruit by key or returns a validation error if no fruit is found")]
                [ProducesResponseType(typeof(Fruit), 200)]
                [ProducesResponseType(typeof(HttpValidationProblemDetails), 404, "application/problem+json")]
                [Tags("fruit")]
            (string name) =>
                _fruit.TryGetValue(name, out Fruit? fruit)
                    ? TypedResults.Ok(fruit)
                    : Results.ValidationProblem(new Dictionary<string, string[]>
                    {
                        { "name", new[] { "Fruit with this name does not exist." } }
                    }));

            app.MapGet("/fruit/{id}", (string id) =>
                _fruit.TryGetValue(id, out Fruit? fruit)
                    ? Results.Ok(fruit)
                    : TypedResults.Problem(statusCode: 404))
                .WithName("GetFruit")
                .WithTags("fruit")
                .Produces<Fruit>()
                .ProducesProblem(404)
                .WithSummary("Gets a fruit by its ID") // In the SwaggerUI, this will be a description next to the endpoint route
                .WithDescription("Fetches a fruit by id or returns a 404 error if no fruit is found") // Description right below the endpoint route
                .WithOpenApi(o =>
                {
                    o.Parameters[0].Description = "The id of the fruit you want";
                    return o;
                });

            app.MapPost("/fruit/{id}", (string id, Fruit fruit) =>
                _fruit.TryAdd(id, fruit)
                    ? TypedResults.Created($"/fruit/{id}", fruit)
                    : Results.ValidationProblem(new Dictionary<string, string[]>
                    {
                        { "id", new[] { "Fruit with this id already exists." } }
                    }))
                .WithTags("fruit")
                .Produces<Fruit>(StatusCodes.Status201Created)
                .ProducesValidationProblem();

            app.Run();
        }
        record Fruit(string Name, int Stock);
    }
}