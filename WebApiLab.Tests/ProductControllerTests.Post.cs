using System.Net;
using System.Net.Http.Json;
using System.Transactions;
using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc;
using WebApiLab.Bll.Dtos;
using Xunit.Abstractions;

namespace WebApiLab.Tests;

public partial class ProductControllerTests
{
    public class Post : ProductControllerTests
    {
        public Post(CustomWebApplicationFactory appFactory, ITestOutputHelper output)
            : base(appFactory, output)
        {
        }

        [Fact]
        public async Task Should_Succeded_With_Created()
        {
            // Arrange
            _appFactory.Server.PreserveExecutionContext = true;
            using var tran = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var client = _appFactory.CreateClient();
            var dto = _dtoFaker.Generate();

            // Act
            var response = await client.PostAsJsonAsync("/api/Product", dto, _serializerOptions);
            var p = await response.Content.ReadFromJsonAsync<Product>(_serializerOptions);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            response.Headers.Location
                .Should().Be(
                    new Uri(_appFactory.Server.BaseAddress, $"/api/Product/{p!.Id}")
                );

            p.Should().BeEquivalentTo(
                dto,
                opt => opt.ExcludingMissingMembers()
                    .Excluding(x => x.RowVersion));
            p.Category.Should().NotBeNull();
            p.Category.Id.Should().Be(dto.CategoryId);
            p.Orders.Should().BeEmpty();
            p.Id.Should().BeGreaterThan(0);
            p.RowVersion.Should().NotBeEmpty();
        }

        [Theory]
        [InlineData("", "Product name is required")]
        [InlineData(null, "Product name is required")]
        public async Task Should_Fail_When_Name_Is_Invalid(string? name, string expectedError)
        {
            // Arrange
            _appFactory.Server.PreserveExecutionContext = true;
            using var tran = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            var client = _appFactory.CreateClient();
            var dto = _dtoFaker.RuleFor(x => x.Name, name!).Generate();

            // Act
            var response = await client.PostAsJsonAsync("/api/Product", dto, _serializerOptions);
            var p = await response.Content
                .ReadFromJsonAsync<ValidationProblemDetails>(_serializerOptions);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

            p!.Status.Should().Be(400);
            p.Errors.Should().HaveCount(1);
            p.Errors.Should().ContainKey(nameof(NewProductRequest.Name));
            p.Errors[nameof(NewProductRequest.Name)].Should().ContainSingle(expectedError);
        }
    }
}
