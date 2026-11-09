using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Identity;
using StudentHotel.Domain.Entities.Finance;
using StudentHotel.Domain.Entities.Settings;

namespace StudentHotel.Infrastructure.Database.Seeders;

/// <summary>
/// Runtime seeder, started when the app starts (see Program.cs).
/// Adds demo/test data that is not part of the migrations.
/// </summary>
public static class DynamicDataSeeder
{
    public static async Task SeedAsync(DatabaseContext context)
    {
        // Make sure the database exists (without migrations)
        await context.Database.EnsureCreatedAsync();

        await SeedUsersAsync(context);
        await SeedRoomsAsync(context);
        await SeedContractsAsync(context);
        await SeedSettingsAsync(context);
        await SeedMonthlyChargesAsync(context);
        await SeedPaymentsAsync(context);
        await SeedAbsenceNoticesAsync(context);
        await SeedBlacklistAsync(context);
    }

    /// <summary>
    /// A former student who left owing rent: one lifted entry (history) and one active
    /// entry, so the blacklist has data and the move-in block can be shown.
    /// The demo students (student@, test@) are left alone so the move-in demo still works.
    /// </summary>
    private static async Task SeedBlacklistAsync(DatabaseContext context)
    {
        if (await context.BlacklistEntries.IgnoreQueryFilters().AnyAsync())
            return;

        const string formerEmail = "former.student@studenthotel.local";

        var former = await context.Users.FirstOrDefaultAsync(x => x.Email == formerEmail);

        // Added here (not in SeedUsersAsync), so it also appears in a database that already has users.
        // No password and not activated, like a user the admin just created. Enabled on purpose:
        // the blacklist is then the only thing that stops this student from moving in.
        if (former is null)
        {
            former = new StudentHotelUserEntity
            {
                Firstname = "Haris",
                Lastname = "Former",
                Email = formerEmail,
                IsStudent = true,
                IsEnabled = true,
                CreatedAtUtc = DateTime.UtcNow.AddMonths(-14)
            };
            context.Users.Add(former);
            await context.SaveChangesAsync();
        }

        var admin = await context.Users.FirstOrDefaultAsync(x => x.Email == "admin@studenthotel.local");
        var receptionist = await context.Users.FirstOrDefaultAsync(x => x.Email == "reception@studenthotel.local");

        var lifted = new BlacklistEntryEntity
        {
            StudentId = former.Id,
            Category = BlacklistCategory.HouseRules,
            Reason = "Repeated loud parties after quiet hours, three written warnings.",
            AddedByUserId = receptionist?.Id,
            LiftedAtUtc = DateTime.UtcNow.AddMonths(-8),
            LiftedByUserId = admin?.Id,
            LiftNote = "Apologised in writing, no further complaints."
        };

        var active = new BlacklistEntryEntity
        {
            StudentId = former.Id,
            Category = BlacklistCategory.UnpaidDebt,
            Reason = "Moved out owing two monthly charges.",
            AddedByUserId = receptionist?.Id
        };

        context.BlacklistEntries.AddRange(lifted, active);
        await context.SaveChangesAsync();

        // The context sets CreatedAtUtc to "now" on insert, so the past "added" dates
        // are set in a second save (an update only touches ModifiedAtUtc)
        lifted.CreatedAtUtc = DateTime.UtcNow.AddMonths(-10);
        active.CreatedAtUtc = DateTime.UtcNow.AddMonths(-2);
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: demo blacklist entries added.");
    }

    /// <summary>
    /// The demo student is away right now, so reception's "who is away" list has data.
    /// </summary>
    private static async Task SeedAbsenceNoticesAsync(DatabaseContext context)
    {
        if (await context.AbsenceNotices.IgnoreQueryFilters().AnyAsync())
            return;

        var contract = await context.Contracts
            .FirstOrDefaultAsync(x => x.Student.Email == "student@studenthotel.local" && x.Status == ContractStatus.Active);

        if (contract is null)
            return;

        var today = DateOnly.FromDateTime(DateTime.Today);

        context.AbsenceNotices.Add(new AbsenceNoticeEntity
        {
            ContractId = contract.Id,
            LeaveDate = today.AddDays(-1),
            ReturnDate = today.AddDays(3),
            Note = "Going home to my family.",
            CreatedAtUtc = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: demo absence notice added.");
    }

    /// <summary>
    /// The demo charges of past months are already paid (see SeedMonthlyChargesAsync).
    /// Each of them gets a cash payment recorded by reception, so every paid charge has a
    /// payment and the payments list has data. New payments in the demo are made with Stripe.
    /// </summary>
    private static async Task SeedPaymentsAsync(DatabaseContext context)
    {
        if (await context.Payments.AnyAsync())
            return;

        var receptionist = await context.Users.FirstOrDefaultAsync(x => x.Email == "reception@studenthotel.local");

        var paidCharges = await context.MonthlyCharges
            .Where(x => x.Status == ChargeStatus.Paid && x.PaidAtUtc != null)
            .ToListAsync();

        foreach (var charge in paidCharges)
        {
            var payment = PaymentEntity.Cash(charge.Id, charge.Amount, receptionist?.Id, "Demo data", charge.PaidAtUtc!.Value);
            payment.CreatedAtUtc = DateTime.UtcNow;
            context.Payments.Add(payment);
        }

        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {paidCharges.Count} payments added for paid demo charges.");
    }

    /// <summary>
    /// Creates the single settings row with the default monthly price and due day.
    /// The admin changes them on the settings page (#14).
    /// </summary>
    private static async Task SeedSettingsAsync(DatabaseContext context)
    {
        if (await context.AppSettings.AnyAsync())
            return;

        context.AppSettings.Add(new AppSettingsEntity
        {
            MonthlyPrice = 150.00m,
            DueDay = 10,
            CreatedAtUtc = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: settings added (monthly price, due day).");
    }

    /// <summary>
    /// Charges for every active contract from its move-in month up to the current month.
    /// Past months are marked as paid and the current month stays unpaid,
    /// so the charges list shows both states in the demo.
    /// </summary>
    private static async Task SeedMonthlyChargesAsync(DatabaseContext context)
    {
        if (await context.MonthlyCharges.AnyAsync())
            return;

        var settings = await context.AppSettings.FirstOrDefaultAsync();
        if (settings is null)
            return;

        var contracts = await context.Contracts
            .Where(x => x.Status == ContractStatus.Active)
            .ToListAsync();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var currentMonth = new DateOnly(today.Year, today.Month, 1);

        foreach (var contract in contracts)
        {
            var month = new DateOnly(contract.StartDate.Year, contract.StartDate.Month, 1);

            for (; month <= currentMonth; month = month.AddMonths(1))
            {
                var charge = MonthlyChargeEntity.Create(contract.Id, month.Year, month.Month, settings);
                charge.CreatedAtUtc = DateTime.UtcNow;

                if (month < currentMonth)
                {
                    charge.Status = ChargeStatus.Paid;
                    charge.PaidAtUtc = charge.DueDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
                }

                context.MonthlyCharges.Add(charge);
            }
        }

        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: monthly charges added for active contracts.");
    }

    /// <summary>
    /// Moves the demo student (student@studenthotel.local) into room 101 for the current
    /// academic year (1 Oct - 30 Jun). test@studenthotel.local stays without a room,
    /// so the move-in form can be shown in the demo.
    /// </summary>
    private static async Task SeedContractsAsync(DatabaseContext context)
    {
        if (await context.Contracts.AnyAsync())
            return;

        var student = await context.Users.FirstOrDefaultAsync(x => x.Email == "student@studenthotel.local");
        var room = await context.Rooms.FirstOrDefaultAsync(x => x.RoomNumber == "101");

        if (student is null || room is null)
        {
            Console.WriteLine("⚠️  Demo student or room 101 not found. Skipping contracts seed.");
            return;
        }

        var today = DateTime.Today;
        int startYear = today.Month >= 10 ? today.Year : today.Year - 1;

        context.Contracts.Add(new ContractEntity
        {
            StudentId = student.Id,
            RoomId = room.Id,
            StartDate = new DateOnly(startYear, 10, 1),
            PlannedEndDate = new DateOnly(startYear + 1, 6, 30),
            Status = ContractStatus.Active,
            CreatedAtUtc = DateTime.UtcNow
        });

        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: demo contract added (student in room 101).");
    }

    /// <summary>
    /// Creates demo rooms: floors 0-3, 6 rooms per floor, mixed capacity and bathrooms.
    /// </summary>
    private static async Task SeedRoomsAsync(DatabaseContext context)
    {
        if (await context.Rooms.AnyAsync())
            return;

        var rooms = new List<RoomEntity>();

        for (int floor = 0; floor <= 3; floor++)
        {
            for (int i = 1; i <= 6; i++)
            {
                rooms.Add(new RoomEntity
                {
                    RoomNumber = $"{floor}{i:D2}",           // 001, 002 ... 306
                    Floor = floor,
                    Capacity = i <= 2 ? 1 : i <= 4 ? 2 : 3,   // 1, 1, 2, 2, 3, 3
                    HasPrivateBathroom = i % 2 == 0,
                    IsActive = true,
                    CreatedAtUtc = DateTime.UtcNow
                });
            }
        }

        // One room under repair, to show the "inactive" filter
        var underRepair = rooms.First(r => r.RoomNumber == "205");
        underRepair.IsActive = false;
        underRepair.Note = "Under repair (water damage).";

        context.Rooms.AddRange(rooms);
        await context.SaveChangesAsync();

        Console.WriteLine($"✅ Dynamic seed: {rooms.Count} rooms added.");
    }

    /// <summary>
    /// Creates the demo users (one per role + the test student) if there are no users yet.
    /// </summary>
    private static async Task SeedUsersAsync(DatabaseContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var hasher = new PasswordHasher<StudentHotelUserEntity>();

        var admin = new StudentHotelUserEntity
        {
            Firstname = "Admin",
            Lastname = "StudentHotel",
            Email = "admin@studenthotel.local",
            PasswordHash = hasher.HashPassword(null!, "Admin123!"),
            IsAdmin = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var receptionist = new StudentHotelUserEntity
        {
            Firstname = "Amra",
            Lastname = "Reception",
            Email = "reception@studenthotel.local",
            PasswordHash = hasher.HashPassword(null!, "Reception123!"),
            IsReceptionist = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var student = new StudentHotelUserEntity
        {
            Firstname = "Emir",
            Lastname = "Student",
            Email = "student@studenthotel.local",
            PasswordHash = hasher.HashPassword(null!, "Student123!"),
            IsStudent = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var kitchenStaff = new StudentHotelUserEntity
        {
            Firstname = "Lejla",
            Lastname = "Kitchen",
            Email = "kitchen@studenthotel.local",
            PasswordHash = hasher.HashPassword(null!, "Kitchen123!"),
            IsKitchenStaff = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        // Second student, without a room, so the move-in form can be shown in the demo.
        // Login requires a valid e-mail address (LoginCommandValidator)
        var testStudent = new StudentHotelUserEntity
        {
            Firstname = "Test",
            Lastname = "Student",
            Email = "test@studenthotel.local",
            PasswordHash = hasher.HashPassword(null!, "test123"),
            IsStudent = true,
            IsEnabled = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var users = new[]
        {
            admin,
            receptionist,
            student,
            kitchenStaff,
            testStudent
        };

        // Seeded users already have a password, so they count as activated (story #6)
        foreach (var user in users)
            user.ActivatedAtUtc = DateTime.UtcNow;

        context.Users.AddRange(users);

        await context.SaveChangesAsync();
        Console.WriteLine("✅ Dynamic seed: demo users added.");
    }
}