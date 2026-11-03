namespace StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.SendReminders;

public sealed class SendPaymentRemindersResultDto
{
    /// <summary>Students who got an e-mail.</summary>
    public required int EmailsSent { get; init; }

    /// <summary>Students whose e-mail could not be sent; they are tried again on the next run.</summary>
    public required int EmailsFailed { get; init; }

    /// <summary>Charges listed in the sent e-mails.</summary>
    public required int ChargesReminded { get; init; }
}
