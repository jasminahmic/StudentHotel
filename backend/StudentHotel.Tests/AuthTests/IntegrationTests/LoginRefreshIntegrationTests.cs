using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using StudentHotel.Application.Modules.Auth.Commands.Login;
using StudentHotel.Application.Modules.Auth.Commands.Refresh;
using StudentHotel.Domain.Entities.Identity;
using StudentHotel.Shared.Dtos;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;

namespace StudentHotel.Tests.AuthTests.IntegrationTests;

/// <summary>
/// Login, refresh and logout through real HTTP calls to api/auth (story #21).
/// </summary>
[Collection(IntegrationTestCollection.Name)]
public class LoginRefreshIntegrationTests(CustomWebApplicationFactory<Program> factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    // ---------------- Login ----------------

    [Theory]
    [InlineData("admin", "is_admin")]
    [InlineData("receptionist", "is_receptionist")]
    [InlineData("student", "is_student")]
    [InlineData("kitchen", "is_kitchen_staff")]
    public async Task Login_ValidCredentials_ReturnsTokensWithOnlyThatRoleClaim(string role, string expectedClaim)
    {
        var user = TestUsers.ByRole(role);

        var response = await _client.PostAsJsonAsync("api/auth/login", new { user.Email, user.Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var tokens = await response.Content.ReadFromJsonAsync<LoginCommandDto>();
        Assert.False(string.IsNullOrWhiteSpace(tokens!.AccessToken));
        Assert.False(string.IsNullOrWhiteSpace(tokens.RefreshToken));

        // The access token carries exactly one role flag set to "true"
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(tokens.AccessToken);
        string[] roleClaims = ["is_admin", "is_receptionist", "is_student", "is_kitchen_staff"];
        foreach (var claim in roleClaims)
        {
            var expected = claim == expectedClaim ? "true" : "false";
            Assert.Equal(expected, jwt.Claims.Single(c => c.Type == claim).Value);
        }
    }

    [Fact]
    public async Task Login_EmailIsCaseInsensitive_ReturnsOk()
    {
        var response = await _client.PostAsJsonAsync("api/auth/login",
            new { Email = "  ADMIN@StudentHotel.local ", TestUsers.Admin.Password });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns409()
    {
        var response = await _client.PostAsJsonAsync("api/auth/login",
            new { TestUsers.Admin.Email, Password = "Wrong123!" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Login_UnknownEmail_GivesSameErrorAsWrongPassword()
    {
        // Nobody can find out which e-mails exist: both cases return the same message
        var wrongPassword = await _client.PostAsJsonAsync("api/auth/login",
            new { TestUsers.Admin.Email, Password = "Wrong123!" });
        var unknownEmail = await _client.PostAsJsonAsync("api/auth/login",
            new { Email = "nobody@studenthotel.local", Password = "Wrong123!" });

        Assert.Equal(HttpStatusCode.Conflict, unknownEmail.StatusCode);
        var error1 = await wrongPassword.Content.ReadFromJsonAsync<ErrorDto>();
        var error2 = await unknownEmail.Content.ReadFromJsonAsync<ErrorDto>();
        Assert.Equal(error1!.Message, error2!.Message);
    }

    [Theory]
    [InlineData("", "Admin123!")]          // no e-mail
    [InlineData("not-an-email", "Admin123!")]
    [InlineData("admin@studenthotel.local", "")] // no password
    public async Task Login_InvalidInput_Returns400(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("api/auth/login", new { Email = email, Password = password });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_UserNotActivatedYet_Returns409()
    {
        // Admin created the user, but the user never opened the activation link (story #6)
        const string email = "not.activated@studenthotel.local";
        await AddUserAsync(email, "Student123!", activated: false);

        var response = await _client.PostAsJsonAsync("api/auth/login", new { Email = email, Password = "Student123!" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // ---------------- Refresh ----------------

    [Fact]
    public async Task Refresh_ValidToken_ReturnsNewPairThatWorks()
    {
        var login = await factory.LoginAsync(TestUsers.Receptionist);

        var response = await _client.PostAsJsonAsync("api/auth/refresh", new { login.RefreshToken });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var refreshed = await response.Content.ReadFromJsonAsync<RefreshTokenCommandDto>();
        Assert.NotEqual(login.RefreshToken, refreshed!.RefreshToken);
        Assert.NotEqual(login.AccessToken, refreshed.AccessToken);
        Assert.True(refreshed.AccessTokenExpiresAtUtc > DateTime.UtcNow);

        // The new access token is accepted by a protected endpoint
        var client = factory.CreateClientWithToken(refreshed.AccessToken);
        var rooms = await client.GetAsync("/Rooms");
        Assert.Equal(HttpStatusCode.OK, rooms.StatusCode);
    }

    [Fact]
    public async Task Refresh_SameTokenTwice_SecondTimeReturns409()
    {
        // Rotation: each refresh token can be used only once
        var login = await factory.LoginAsync(TestUsers.Student);

        var first = await _client.PostAsJsonAsync("api/auth/refresh", new { login.RefreshToken });
        var second = await _client.PostAsJsonAsync("api/auth/refresh", new { login.RefreshToken });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Refresh_AfterLogout_Returns409()
    {
        var login = await factory.LoginAsync(TestUsers.Kitchen);

        var logout = await _client.PostAsJsonAsync("api/auth/logout", new { login.RefreshToken });
        var refresh = await _client.PostAsJsonAsync("api/auth/refresh", new { login.RefreshToken });

        Assert.True(logout.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.Conflict, refresh.StatusCode);
    }

    [Fact]
    public async Task Refresh_UnknownToken_Returns409()
    {
        var response = await _client.PostAsJsonAsync("api/auth/refresh", new { RefreshToken = "made-up-token" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_EmptyToken_Returns400()
    {
        var response = await _client.PostAsJsonAsync("api/auth/refresh", new { RefreshToken = "" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_UserDisabledAfterLogin_Returns409()
    {
        // A user who was disabled by the admin cannot keep the session alive with an old refresh token
        const string email = "disabled.later@studenthotel.local";
        await AddUserAsync(email, "Student123!", activated: true);
        var login = await factory.LoginAsync(new TestUser(email, "Student123!"));

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var user = await db.Users.SingleAsync(x => x.Email == email);
            user.IsEnabled = false;
            await db.SaveChangesAsync();
        }

        var response = await _client.PostAsJsonAsync("api/auth/refresh", new { login.RefreshToken });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    /// <summary>
    /// Adds an extra student straight into the test database (only once, the database is shared).
    /// </summary>
    private async Task AddUserAsync(string email, string password, bool activated)
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
        if (await db.Users.AnyAsync(x => x.Email == email))
            return;

        db.Users.Add(new StudentHotelUserEntity
        {
            Email = email,
            PasswordHash = new PasswordHasher<StudentHotelUserEntity>().HashPassword(null!, password),
            IsStudent = true,
            IsEnabled = true,
            ActivatedAtUtc = activated ? DateTime.UtcNow : null,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }
}
