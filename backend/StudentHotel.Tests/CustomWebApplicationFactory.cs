using StudentHotel.Application.Modules.Auth.Commands.Login;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace StudentHotel.Tests;

/// <summary>
/// Starts the real API in memory (environment "IntegrationTests" = InMemory database + seeded users),
/// so tests can send real HTTP requests through routing, JWT authentication and role policies.
/// </summary>
public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<Program>
{
    private static string? _cachedToken;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTests");
    }

    /// <summary>
    /// Client logged in as the test student (used by the template's ProductCategory test).
    /// </summary>
    public async Task<HttpClient> GetAuthenticatedClientAsync()
    {
        if (string.IsNullOrEmpty(_cachedToken))
        {
            var tokens = await LoginAsync(TestUsers.TestStudent);
            _cachedToken = tokens.AccessToken;
        }

        return CreateClientWithToken(_cachedToken);
    }

    /// <summary>
    /// Logs in through POST api/auth/login and returns the access + refresh token.
    /// </summary>
    public async Task<LoginCommandDto> LoginAsync(TestUser user)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("api/auth/login", new { user.Email, user.Password });
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<LoginCommandDto>())!;
    }

    /// <summary>
    /// Client that sends the given user's access token with every request.
    /// </summary>
    public async Task<HttpClient> CreateClientAsAsync(TestUser user)
    {
        var tokens = await LoginAsync(user);
        return CreateClientWithToken(tokens.AccessToken);
    }

    public HttpClient CreateClientWithToken(string accessToken)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        return client;
    }
}

/// <summary>
/// A seeded login (see DynamicDataSeeder).
/// </summary>
public sealed record TestUser(string Email, string Password)
{
    public override string ToString() => Email; // readable test names in Theory cases
}

public static class TestUsers
{
    public static readonly TestUser Admin = new("admin@studenthotel.local", "Admin123!");
    public static readonly TestUser Receptionist = new("reception@studenthotel.local", "Reception123!");
    public static readonly TestUser Student = new("student@studenthotel.local", "Student123!");
    public static readonly TestUser Kitchen = new("kitchen@studenthotel.local", "Kitchen123!");
    public static readonly TestUser TestStudent = new("test@studenthotel.local", "test123");

    public static TestUser ByRole(string role) => role switch
    {
        "admin" => Admin,
        "receptionist" => Receptionist,
        "student" => Student,
        "kitchen" => Kitchen,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, null)
    };
}

/// <summary>
/// All auth/role integration tests share ONE running API (one factory, one in-memory database)
/// and run one after another, so they never seed or change the database at the same time.
/// </summary>
[CollectionDefinition(Name)]
public sealed class IntegrationTestCollection : ICollectionFixture<CustomWebApplicationFactory<Program>>
{
    public const string Name = "Integration tests";
}
