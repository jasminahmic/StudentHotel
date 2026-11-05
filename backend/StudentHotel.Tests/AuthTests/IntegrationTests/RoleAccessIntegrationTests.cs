using Microsoft.IdentityModel.Tokens;
using System.Net;
using System.Net.Http.Json;

namespace StudentHotel.Tests.AuthTests.IntegrationTests;

/// <summary>
/// Role policies through real HTTP calls (story #21):
/// no token = 401, a token of the wrong role = 403, the right role gets in.
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class RoleAccessIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    // ---------------- Not logged in -> 401 ----------------

    [Theory]
    [InlineData("/Rooms")]
    [InlineData("/Users")]
    [InlineData("/MonthlyCharges/my")]
    [InlineData("/Jobs")]
    public async Task NoToken_Returns401(string url)
    {
        var response = await factory.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task StudentMakesOwnTokenAdmin_Returns401()
    {
        // A student edits the payload of their own JWT to is_admin = true and keeps the old signature.
        // The signature no longer matches the payload, so the API rejects the token.
        var tokens = await factory.LoginAsync(TestUsers.Student);
        var parts = tokens.AccessToken.Split('.'); // header.payload.signature

        var payload = Base64UrlEncoder.Decode(parts[1]);
        Assert.Contains("\"is_admin\":\"false\"", payload);
        var forgedPayload = payload.Replace("\"is_admin\":\"false\"", "\"is_admin\":\"true\"");
        var forged = $"{parts[0]}.{Base64UrlEncoder.Encode(forgedPayload)}.{parts[2]}";

        var response = await factory.CreateClientWithToken(forged).GetAsync("/Users");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GarbageToken_Returns401()
    {
        var response = await factory.CreateClientWithToken("not-a-jwt").GetAsync("/Rooms");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ---------------- Wrong role -> 403 ----------------

    [Theory]
    // Admin-only pages
    [InlineData("receptionist", "GET", "/Users")]
    [InlineData("student", "GET", "/Users")]
    [InlineData("kitchen", "GET", "/Users")]
    [InlineData("receptionist", "GET", "/Jobs")]
    [InlineData("receptionist", "POST", "/Jobs/monthly-charges/run")]
    [InlineData("receptionist", "POST", "/Rooms")]   // reception sees rooms read-only
    [InlineData("receptionist", "DELETE", "/Rooms/1")]
    // Admin + reception pages
    [InlineData("student", "GET", "/Rooms")]
    [InlineData("kitchen", "GET", "/Rooms")]
    [InlineData("student", "GET", "/Contracts")]
    [InlineData("kitchen", "GET", "/Contracts")]
    [InlineData("student", "GET", "/Payments")]
    [InlineData("student", "GET", "/Blacklist")]
    [InlineData("student", "POST", "/MonthlyCharges/generate")]
    // Reception only (admin is not allowed)
    [InlineData("admin", "GET", "/Dashboard/charts?months=6")]
    [InlineData("admin", "POST", "/Payments/charges/1/mark-paid")]
    // Student only
    [InlineData("admin", "GET", "/MonthlyCharges/my")]
    [InlineData("receptionist", "GET", "/MonthlyCharges/my")]
    [InlineData("kitchen", "POST", "/Payments/checkout")]
    // Staff only (the kitchen's "is paid?" check)
    [InlineData("student", "GET", "/Payments/is-paid?studentId=1")]
    public async Task WrongRole_Returns403(string role, string method, string url)
    {
        var client = await factory.CreateClientAsAsync(TestUsers.ByRole(role));

        var response = await SendAsync(client, method, url);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    // ---------------- Right role -> allowed ----------------

    [Theory]
    [InlineData("admin", "/Users")]
    [InlineData("admin", "/Jobs")]
    [InlineData("admin", "/Rooms")]
    [InlineData("receptionist", "/Rooms")]
    [InlineData("receptionist", "/Contracts")]
    [InlineData("receptionist", "/Payments")]
    [InlineData("receptionist", "/Dashboard/charts?months=6")]
    [InlineData("student", "/MonthlyCharges/my")]
    [InlineData("kitchen", "/Payments/is-paid?studentId=1")]
    public async Task RightRole_Returns200(string role, string url)
    {
        var client = await factory.CreateClientAsAsync(TestUsers.ByRole(role));

        var response = await client.GetAsync(url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AnyLoggedInUser_GetsPastAuthorizationOnChangePassword()
    {
        // [Authorize] without a policy: every role gets past authorization.
        // A wrong current password then gives 409 (not 401/403), so nothing is changed.
        var client = await factory.CreateClientAsAsync(TestUsers.Kitchen);

        var response = await client.PostAsJsonAsync("api/auth/change-password", new
        {
            CurrentPassword = "Wrong123!",
            NewPassword = "Kitchen456!"
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string method, string url)
    {
        // Empty JSON body for POST/PUT: authorization runs before the body is validated,
        // so a wrong role gets 403 before any 400 could happen
        var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (method is "POST" or "PUT")
            request.Content = JsonContent.Create(new { });
        return client.SendAsync(request);
    }
}
