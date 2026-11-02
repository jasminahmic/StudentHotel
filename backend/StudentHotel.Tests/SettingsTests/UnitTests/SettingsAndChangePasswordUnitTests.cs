using FluentValidation.TestHelper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Abstractions;
using StudentHotel.Application.Common.Exceptions;
using StudentHotel.Application.Modules.Auth.Commands.ChangePassword;
using StudentHotel.Application.Modules.Settings.Commands.Update;
using StudentHotel.Application.Modules.Settings.Queries.Get;
using StudentHotel.Domain.Entities.Identity;
using StudentHotel.Domain.Entities.Settings;
using StudentHotel.Tests.PaymentTests.UnitTests;

namespace StudentHotel.Tests.SettingsTests.UnitTests;

/// <summary>
/// Story #14: hotel settings (monthly price, due day) and "change password".
/// </summary>
public class SettingsAndChangePasswordUnitTests : IDisposable
{
    private const string OldPassword = "Reception123!";
    private const string NewPassword = "NewPassword1";

    private readonly FakeTimeProvider _clock = new(new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero));
    private readonly DatabaseContext _ctx;
    private readonly PasswordHasher<StudentHotelUserEntity> _hasher = new();
    private readonly FakeJwtTokenService _jwt = new();
    private readonly StudentHotelUserEntity _user = new() { Firstname = "Amra", Lastname = "Reception", Email = "reception@studenthotel.local", IsReceptionist = true, IsEnabled = true };

    public SettingsAndChangePasswordUnitTests()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // Each test gets a new database
            .Options;

        _ctx = new DatabaseContext(options, _clock);

        _user.PasswordHash = _hasher.HashPassword(_user, OldPassword);
        _ctx.Users.Add(_user);
        _ctx.AppSettings.Add(new AppSettingsEntity { MonthlyPrice = 150m, DueDay = 10 });
        _ctx.SaveChanges();
    }

    public void Dispose() => _ctx.Dispose();

    // === Settings ===

    [Fact]
    public async Task GetSettings_ReturnsSeededValues()
    {
        var dto = await new GetAppSettingsQueryHandler(_ctx).Handle(new GetAppSettingsQuery(), CancellationToken.None);

        Assert.Equal(150m, dto.MonthlyPrice);
        Assert.Equal(10, dto.DueDay);
    }

    [Fact]
    public async Task UpdateSettings_SavesNewValues()
    {
        await new UpdateAppSettingsCommandHandler(_ctx).Handle(
            new UpdateAppSettingsCommand { MonthlyPrice = 175.50m, DueDay = 15 }, CancellationToken.None);

        var settings = await _ctx.AppSettings.SingleAsync();
        Assert.Equal(175.50m, settings.MonthlyPrice);
        Assert.Equal(15, settings.DueDay);
    }

    [Fact]
    public async Task UpdateSettings_NoRowYet_CreatesIt()
    {
        _ctx.AppSettings.RemoveRange(_ctx.AppSettings);
        await _ctx.SaveChangesAsync();

        await new UpdateAppSettingsCommandHandler(_ctx).Handle(
            new UpdateAppSettingsCommand { MonthlyPrice = 120m, DueDay = 5 }, CancellationToken.None);

        var settings = await _ctx.AppSettings.SingleAsync();
        Assert.Equal(120m, settings.MonthlyPrice);
    }

    [Theory]
    [InlineData(0, 10)]        // free bed
    [InlineData(-5, 10)]       // negative price
    [InlineData(5000.01, 10)]  // above the limit
    [InlineData(150.555, 10)]  // 3 decimals
    [InlineData(150, 0)]       // due day too small
    [InlineData(150, 29)]      // does not exist in February
    public void UpdateSettingsValidator_InvalidValues_Fails(double price, int dueDay)
    {
        var result = new UpdateAppSettingsCommandValidator().TestValidate(
            new UpdateAppSettingsCommand { MonthlyPrice = (decimal)price, DueDay = dueDay });

        Assert.False(result.IsValid);
    }

    [Theory]
    [InlineData(150, 1)]
    [InlineData(99.90, 28)]
    public void UpdateSettingsValidator_ValidValues_Passes(double price, int dueDay)
    {
        var result = new UpdateAppSettingsCommandValidator().TestValidate(
            new UpdateAppSettingsCommand { MonthlyPrice = (decimal)price, DueDay = dueDay });

        result.ShouldNotHaveAnyValidationErrors();
    }

    // === Change password ===

    private ChangePasswordCommandHandler ChangePasswordHandler() =>
        new(_ctx, new FakeCurrentUser { UserId = _user.Id, IsReceptionist = true }, _hasher, _jwt, _clock);

    [Fact]
    public async Task ChangePassword_CorrectCurrentPassword_NewPasswordWorks()
    {
        await ChangePasswordHandler().Handle(
            new ChangePasswordCommand { CurrentPassword = OldPassword, NewPassword = NewPassword }, CancellationToken.None);

        var user = await _ctx.Users.SingleAsync(x => x.Id == _user.Id);
        Assert.NotEqual(PasswordVerificationResult.Failed, _hasher.VerifyHashedPassword(user, user.PasswordHash, NewPassword));
        Assert.Equal(PasswordVerificationResult.Failed, _hasher.VerifyHashedPassword(user, user.PasswordHash, OldPassword));
    }

    [Fact]
    public async Task ChangePassword_WrongCurrentPassword_ThrowsAndKeepsOldPassword()
    {
        var ex = await Assert.ThrowsAsync<StudentHotelBusinessRuleException>(() =>
            ChangePasswordHandler().Handle(
                new ChangePasswordCommand { CurrentPassword = "Wrong12345", NewPassword = NewPassword }, CancellationToken.None));

        Assert.Equal("auth.wrong_password", ex.Code);
        var user = await _ctx.Users.SingleAsync(x => x.Id == _user.Id);
        Assert.NotEqual(PasswordVerificationResult.Failed, _hasher.VerifyHashedPassword(user, user.PasswordHash, OldPassword));
    }

    [Fact]
    public async Task ChangePassword_RevokesOtherSessions_KeepsThisOne()
    {
        _ctx.RefreshTokens.AddRange(
            new RefreshTokenEntity { UserId = _user.Id, TokenHash = _jwt.HashRefreshToken("this-browser"), ExpiresAtUtc = DateTime.UtcNow.AddDays(7) },
            new RefreshTokenEntity { UserId = _user.Id, TokenHash = _jwt.HashRefreshToken("other-device"), ExpiresAtUtc = DateTime.UtcNow.AddDays(7) });
        await _ctx.SaveChangesAsync();

        await ChangePasswordHandler().Handle(
            new ChangePasswordCommand { CurrentPassword = OldPassword, NewPassword = NewPassword, RefreshToken = "this-browser" },
            CancellationToken.None);

        var tokens = await _ctx.RefreshTokens.ToListAsync();
        Assert.False(tokens.Single(x => x.TokenHash == _jwt.HashRefreshToken("this-browser")).IsRevoked);
        Assert.True(tokens.Single(x => x.TokenHash == _jwt.HashRefreshToken("other-device")).IsRevoked);
    }

    [Theory]
    [InlineData("short1")]          // too short
    [InlineData("onlyletters")]     // no digit
    [InlineData("1234567890")]      // no letter
    [InlineData(OldPassword)]       // same as the current one
    public void ChangePasswordValidator_BadNewPassword_Fails(string newPassword)
    {
        var result = new ChangePasswordCommandValidator().TestValidate(
            new ChangePasswordCommand { CurrentPassword = OldPassword, NewPassword = newPassword });

        result.ShouldHaveValidationErrorFor(x => x.NewPassword);
    }

    /// <summary>Only HashRefreshToken is used by the handler.</summary>
    private sealed class FakeJwtTokenService : IJwtTokenService
    {
        public JwtTokenPair IssueTokens(StudentHotelUserEntity user) => throw new NotSupportedException();
        public string HashRefreshToken(string rawToken) => "hash:" + rawToken;
    }
}
