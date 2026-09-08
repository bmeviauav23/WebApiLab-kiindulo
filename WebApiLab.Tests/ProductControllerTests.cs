using System.Text.Json;
using Bogus;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Logging;
using WebApiLab.Bll.Dtos;
using WebApiLab.Dal.Entities;
using Xunit.Abstractions;

namespace WebApiLab.Tests;

public partial class ProductControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly WebApplicationFactory<Program> _appFactory;
    private readonly Faker<NewProductRequest> _dtoFaker;
    private readonly JsonSerializerOptions _serializerOptions;
    private readonly ITestOutputHelper _testOutput;

    public ProductControllerTests(
        CustomWebApplicationFactory appFactory,
        ITestOutputHelper output)
    {
        _testOutput = output;
        output.WriteLine("ProductControllerTests ctor");

        _serializerOptions = appFactory.SerializerOptions;

        _appFactory = appFactory
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureLogging(logging =>
                {
                    logging.ClearProviders();
                    logging.AddXUnit(output);
                });
            });

        _dtoFaker = new Faker<NewProductRequest>()
            .RuleFor(p => p.Name, f => f.Commerce.Product())
            .RuleFor(p => p.UnitPrice, f => f.Random.Int(200, 20000))
            .RuleFor(p => p.ShipmentRegion, f => f.PickRandom<ShipmentRegion>())
            .RuleFor(p => p.CategoryId, 1)
            .RuleFor(p => p.RowVersion, f => f.Random.Bytes(5));
    }
}
