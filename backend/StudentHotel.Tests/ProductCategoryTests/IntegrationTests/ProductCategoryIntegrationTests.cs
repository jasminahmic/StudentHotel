using System.Net.Http.Json;

namespace StudentHotel.Tests.ProductCategoryTests.IntegrationTests;

// Same collection as the auth tests: one shared API host, so two hosts never start in parallel
[Collection(IntegrationTestCollection.Name)]
public class ProductCategoryIntegrationTests
{
    private readonly HttpClient _client;

    public ProductCategoryIntegrationTests(CustomWebApplicationFactory<Program> factory)
    {
        _client = factory.GetAuthenticatedClientAsync().Result;
    }

    [Fact]
    public async Task Post_CreateProductCategory_ShouldReturnCreated()
    {
        // Arrange
        var request = new
        {
            Name = "Integration Test Category"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/ProductCategories", request);

        // Assert
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>();
        Assert.NotNull(result);
        Assert.True(result.ContainsKey("id"));

        var categoryId = result["id"];
        Assert.NotEqual(0, categoryId);
    }
}