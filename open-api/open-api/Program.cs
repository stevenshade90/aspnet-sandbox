using System.Collections.Concurrent;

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
                x.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo()
                { 
                    Title = "Fruits",
                    Description = "An API for interacting with various types of fruit in stock",
                    Version = "1.0.0.0"
                }));

            WebApplication app = builder.Build();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.MapGet("/name/{name}", (string name) =>
                _fruit.TryGetValue(name, out Fruit? fruit)
                    ? Results.Ok(fruit)
                    : Results.ValidationProblem(new Dictionary<string, string[]>
                    {
                        { "name", new[] { "Fruit with this name does not exist." } }
                    }));

            app.MapGet("/fruit/{id}", (string id) =>
                _fruit.TryGetValue(id, out Fruit? fruit)
                    ? Results.Ok(fruit)
                    : Results.Problem(statusCode: 404))
                .WithTags("fruit")
                .Produces<Fruit>()
                .ProducesProblem(404);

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