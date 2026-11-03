using StudentHotel.Application.Common.Behaviors;
using StudentHotel.Application.Modules.Finance.MonthlyCharges.Commands.SendReminders;
using StudentHotel.Application.Modules.Finance.Payments;
using StudentHotel.Application.Modules.Jobs;
using StudentHotel.Application.Modules.Jobs.Definitions;
using StudentHotel.Application.Modules.Identity.Users.Activation;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace StudentHotel.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // MediatR only from the Application layer
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

        // FluentValidation from the Application layer
        services.AddValidatorsFromAssembly(assembly);

        // Pipeline behaviors (npr. ValidationBehavior)
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Activation e-mail (used by CreateUser and ResendActivation)
        services.AddScoped<UserActivationMailer>();

        // Saves a paid Stripe session (used by the return page and the webhook, story #11)
        services.AddScoped<StripePaymentRecorder>();

        // Background jobs (story #15). A new job = a new class + one line here.
        // The scheduler and the job status page find them as IEnumerable<IBackgroundJob>.
        services.AddScoped<IBackgroundJob, MonthlyChargesJob>();
        services.AddScoped<IBackgroundJob, PaymentRemindersJob>();
        services.AddScoped<PaymentReminderMailer>();

        // TimeProvider — if used by handlers
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}