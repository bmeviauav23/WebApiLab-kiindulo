
using System.Net.Http.Json;
using WebApiLab.Client.Api;

Console.Write("Add meg a kért termék azonosítóját: ");
var id = Console.ReadLine();
if (int.TryParse(id, out var productId) && productId > 0)
{
    using var client = new HttpClient() { BaseAddress = new Uri("http://localhost:5007/") };
    var productClient = new ProductClient(client);
    var p = await productClient.GetAsync(productId);
    Console.WriteLine($"{p.Name} - {p.UnitPrice}");
}

Console.ReadLine();
