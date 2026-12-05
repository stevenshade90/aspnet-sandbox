using entities;
using Microsoft.EntityFrameworkCore;

namespace entity_framework_core
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            var connString = builder.Configuration.GetConnectionString("DefaultConnection");
            builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connString));

            WebApplication app = builder.Build();

            app.MapGet("/", () => "Hello World!");

            app.Run();
        }
    }
}