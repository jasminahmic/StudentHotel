using FluentValidation.TestHelper;
using Microsoft.Extensions.Time.Testing;
using StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.Generate;

namespace StudentHotel.Tests.MonthlyChargeTests.UnitTests;

/// <summary>
/// Input checks for "generate monthly charges": past months are allowed (a forgotten month),
/// at most one month ahead.
/// </summary>
public class GenerateMonthlyChargesValidatorUnitTests
{
    private static TestValidationResult<GenerateMonthlyChargesCommand> Validate(int year, int month, DateTimeOffset? now = null)
    {
        // Default "today": 20 Oct 2026
        var clock = new FakeTimeProvider(now ?? new DateTimeOffset(2026, 10, 20, 10, 0, 0, TimeSpan.Zero));

        return new GenerateMonthlyChargesCommandValidator(clock)
            .TestValidate(new GenerateMonthlyChargesCommand { Year = year, Month = month });
    }

    [Theory]
    [InlineData(2026, 10)] // this month
    [InlineData(2026, 11)] // next month
    [InlineData(2025, 1)]  // a month in the past
    [InlineData(2020, 1)]  // first allowed month
    public void ValidMonth_HasNoErrors(int year, int month)
    {
        Validate(year, month).ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void MonthOutOfRange_HasError(int month)
    {
        Validate(2026, month).ShouldHaveValidationErrorFor(x => x.Month);
    }

    [Fact]
    public void YearBefore2020_HasError()
    {
        Validate(2019, 12).ShouldHaveValidationErrorFor(x => x.Year);
    }

    [Theory]
    [InlineData(2026, 12)] // two months ahead
    [InlineData(2027, 10)] // a year ahead
    public void MoreThanOneMonthAhead_HasError(int year, int month)
    {
        Validate(year, month).ShouldHaveValidationErrorFor(nameof(GenerateMonthlyChargesCommand.Month));
    }

    [Fact]
    public void InDecember_JanuaryOfNextYear_IsAllowed()
    {
        var december = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);

        Validate(2027, 1, december).ShouldNotHaveAnyValidationErrors();
        Validate(2027, 2, december).ShouldHaveValidationErrorFor(nameof(GenerateMonthlyChargesCommand.Month));
    }
}
