using Microsoft.Extensions.Options;

namespace configuration_builder
{
    public class Program
    {
        public static void Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

            /*<configuration_process>
             * 1. Load in the JSON file on the builder.Configuration property and build a custom POCO object with property fields 
             * matching the key values in the settings 
             * 
             * 2a. Use builder.Services.Configure<T>() to map the class to the settings 
             * 2b. Add a builder.Configuration.GetSection("") into the 2a method call 
             * 
             * 3. Call the requsted IOptions<T> in an endpoint handler -- steps 2a and 2b will execute, providing the object with 
             * the settings mapped to the object's matching properties 
             * 
             * 4. In the method body, assign the IOptions object to the type being created using the Value property: T obj = options.Value
             * 
             * 5. Work with the T obj values as needed 
             * </configuration_process>
             */

            builder.Configuration.Sources.Clear();
            builder.Configuration
                .AddJsonFile("appsettings.json", 
                optional: true,
                reloadOnChange: true);
            //builder.Configuration.AddEnvironmentVariables();

            if (builder.Environment.IsDevelopment())
            {
                builder.Configuration.AddUserSecrets<Program>();
            }
            
            // This will map <T> to the selected settings 
            builder.Services.Configure<UserInfo>(builder.Configuration.GetSection("UserInfo"));
            builder.Services.Configure<RandomClass>(builder.Configuration.GetSection("RandomInfo"));

            // DI alternative
            builder.Services.AddSingleton<UserInfo>(provider =>
                provider.GetRequiredService<IOptions<UserInfo>>().Value);
            builder.Services.AddSingleton<RandomClass>(provider =>
                provider.GetRequiredService<IOptions<RandomClass>>().Value);

            WebApplication app = builder.Build();

            app.MapGet("/", (IConfiguration config) => config.AsEnumerable());
            app.MapGet("/GetName", (IConfiguration config) =>
            {
                string? name = config["CustomSettings:DefaultName:first"];
                return name;
            });
            app.MapGet("/GetSecret", (IConfiguration config) =>
            {
                return config.GetSection("UserId")["secretVal"];
            });
            app.MapGet("/GetProfession", (IOptions<UserInfo> options) =>
            {
                UserInfo user = options.Value;
                return user.Profession;
            });
            app.MapGet("/GetRandom", (IOptions<RandomClass> options) => 
            {
                RandomClass random = options.Value;
                return random;
            });
            app.MapGet("/GetProfessionWithDi", (UserInfo info) => info.Profession);
            app.MapGet("/GetRandomWithDi", (RandomClass random) => random.Random3);

            app.Run();
        }
    }

    public class UserInfo
    {
        public string? Age { get; set; }
        public string? Profession {  get; set; }
        public string? Salary {  get; set; }

        public UserInfo() { }
    }

    public class RandomClass
    {
        public string? Random1 { get; set; }
        public string? Random2 { get; set; }
        public int? Random3 {  get; set; }
        public RandomClass() { }
    }
}