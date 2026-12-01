using Fruit;
using System.Threading.Tasks;

namespace ConsoleClient
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            // Needs the open-api project running to work, and the port # below comes from the launchSettings.json file in the open-api project
            //FruitClient client = new FruitClient("http://localhost:5150", new HttpClient());
            IFruitClient client = new FruitClient(new HttpClient() { BaseAddress = new Uri("http://localhost:5150") });

            Fruit.Fruit created = await client.FruitPOSTAsync("4", new Fruit.Fruit { Name = "Grape", Stock = 40 });
            Console.WriteLine($"Created fruit: {created.Name}, Stock: {created.Stock}");

            Fruit.Fruit retrieved = await client.FruitGETAsync("4");
            Console.WriteLine($"Retrieved fruit: {retrieved.Name}, Stock: {retrieved.Stock}");

            Console.Write("Press a key to exit...");
            Console.ReadKey();
        }
    }
}
