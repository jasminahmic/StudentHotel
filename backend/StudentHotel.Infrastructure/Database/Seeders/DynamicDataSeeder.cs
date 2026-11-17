using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using StudentHotel.Domain.Entities.Accommodation;
using StudentHotel.Domain.Entities.Identity;
using StudentHotel.Domain.Entities.Finance;
using StudentHotel.Domain.Entities.Settings;
using StudentHotel.Domain.Entities.Admissions;
using StudentHotel.Domain.Entities.Kitchen;
using StudentHotel.Domain.Entities.Communication;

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

        // Teammates' tables (#23): demo rows only, so the tables are not empty
        await SeedAdmissionsAsync(context);
        await SeedKitchenAsync(context);
        await SeedNotificationsAsync(context);
    }

    /// <summary>
    /// Admissions demo data (Member 1's tables): faculties, one published call for the
    /// current academic year, and two applications with a document each.
    /// </summary>
    private static async Task SeedAdmissionsAsync(DatabaseContext context)
    {
        if (!await context.Faculties.IgnoreQueryFilters().AnyAsync())
        {
            context.Faculties.AddRange(
                new FacultyEntity { Name = "Faculty of Information Technologies", ShortName = "FIT", City = "Mostar" },
                new FacultyEntity { Name = "Faculty of Economics", ShortName = "EF", City = "Mostar" },
                new FacultyEntity { Name = "Faculty of Civil Engineering", ShortName = "GF", City = "Mostar" },
                new FacultyEntity { Name = "Faculty of Humanities", ShortName = "FHN", City = "Mostar" });
            await context.SaveChangesAsync();
        }

        if (await context.AdmissionCalls.IgnoreQueryFilters().AnyAsync())
            return;

        var faculties = await context.Faculties.OrderBy(x => x.Id).ToListAsync();

        var admin = await context.Users.FirstOrDefaultAsync(x => x.Email == "admin@studenthotel.local");
        var receptionist = await context.Users.FirstOrDefaultAsync(x => x.Email == "reception@studenthotel.local");
        var student = await context.Users.FirstOrDefaultAsync(x => x.Email == "student@studenthotel.local");

        // The second applicant is the test student, or any other student in an older dev database
        var testStudent = await context.Users.FirstOrDefaultAsync(x => x.Email == "test@studenthotel.local")
            ?? await context.Users.OrderBy(x => x.Id).FirstOrDefaultAsync(x => x.IsStudent && x.Email != "student@studenthotel.local");

        if (admin is null || student is null || testStudent is null || faculties.Count < 2)
        {
            Console.WriteLine("⚠️  Demo users not found. Skipping admission calls and applications seed.");
            return;
        }

        var today = DateTime.Today;
        int startYear = today.Month >= 10 ? today.Year : today.Year - 1;

        var call = new AdmissionCallEntity
        {
            AcademicYear = $"{startYear}/{(startYear + 1) % 100:D2}",
            Title = $"Admission to the student hotel {startYear}/{startYear + 1}",
            OpenFromDate = new DateOnly(startYear, 7, 1),
            OpenToDate = new DateOnly(startYear, 8, 31),
            AvailableBeds = 40,
            IsPublished = true,
            CreatedByUserId = admin.Id
        };
        context.AdmissionCalls.Add(call);
        await context.SaveChangesAsync();

        var submittedAt = new DateTime(startYear, 7, 15, 10, 0, 0, DateTimeKind.Utc);

        // The demo student got a bed (lives in room 101), so the application is approved
        var approved = new ApplicationEntity
        {
            AdmissionCallId = call.Id,
            StudentId = student.Id,
            FacultyId = faculties[0].Id,
            StudyYear = 2,
            GradeAverage = 8.75m,
            IncomePerMember = 420m,
            HomeCity = "Bihac",
            DistanceKm = 320,
            Status = ApplicationStatus.Approved,
            Points = 86.50m,
            RankPosition = 3,
            SubmittedAtUtc = submittedAt,
            ReviewedByUserId = receptionist?.Id,
            ReviewNote = "All documents are valid."
        };

        var waiting = new ApplicationEntity
        {
            AdmissionCallId = call.Id,
            StudentId = testStudent.Id,
            FacultyId = faculties[1].Id,
            StudyYear = 1,
            GradeAverage = 7.90m,
            IncomePerMember = 650m,
            HomeCity = "Tuzla",
            DistanceKm = 240,
            Status = ApplicationStatus.Submitted,
            Points = 0m,
            SubmittedAtUtc = submittedAt.AddDays(10)
        };

        context.Applications.AddRange(approved, waiting);
        await context.SaveChangesAsync();

        context.ApplicationDocuments.AddRange(
            new ApplicationDocumentEntity
            {
                ApplicationId = approved.Id,
                DocumentType = DocumentType.Transcript,
                FileName = "transcript.pdf",
                StoragePath = $"documents/applications/{approved.Id}/transcript.pdf",
                ContentType = "application/pdf",
                SizeBytes = 184_320,
                UploadedAtUtc = submittedAt,
                IsVerified = true
            },
            new ApplicationDocumentEntity
            {
                ApplicationId = waiting.Id,
                DocumentType = DocumentType.IncomeCertificate,
                FileName = "income-certificate.pdf",
                StoragePath = $"documents/applications/{waiting.Id}/income-certificate.pdf",
                ContentType = "application/pdf",
                SizeBytes = 96_256,
                UploadedAtUtc = submittedAt.AddDays(10)
            });
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: faculties, admission call, applications and documents added.");
    }

    /// <summary>
    /// Kitchen demo data (Member 3's tables): meals, menus for today and the next two days,
    /// a meal card for the demo student and one served breakfast.
    /// </summary>
    private static async Task SeedKitchenAsync(DatabaseContext context)
    {
        if (await context.Meals.IgnoreQueryFilters().AnyAsync())
            return;

        var meals = new[]
        {
            new MealEntity { Name = "Scrambled eggs with bread", MealType = MealType.Breakfast, IsVegetarian = true, Allergens = "eggs, gluten" },
            new MealEntity { Name = "Oatmeal with fruit", MealType = MealType.Breakfast, IsVegetarian = true, Allergens = "gluten, milk" },
            new MealEntity { Name = "Chicken with rice and salad", MealType = MealType.Lunch },
            new MealEntity { Name = "Bean stew", MealType = MealType.Lunch, IsVegetarian = true, Description = "Traditional bean stew with bread.", Allergens = "gluten" },
            new MealEntity { Name = "Vegetable pasta", MealType = MealType.Dinner, IsVegetarian = true, Allergens = "gluten" },
            new MealEntity { Name = "Meat pie with yoghurt", MealType = MealType.Dinner, Allergens = "gluten, milk" }
        };
        context.Meals.AddRange(meals);
        await context.SaveChangesAsync();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var menus = new List<MenuEntity>();

        for (int day = 0; day < 3; day++)
        {
            // Alternate the two meals of each type day by day
            foreach (var type in new[] { MealType.Breakfast, MealType.Lunch, MealType.Dinner })
            {
                var options = meals.Where(m => m.MealType == type).ToArray();
                menus.Add(new MenuEntity
                {
                    Date = today.AddDays(day),
                    MealType = type,
                    MealId = options[day % options.Length].Id
                });
            }
        }
        context.Menus.AddRange(menus);
        await context.SaveChangesAsync();

        var student = await context.Users.FirstOrDefaultAsync(x => x.Email == "student@studenthotel.local");
        var kitchenStaff = await context.Users.FirstOrDefaultAsync(x => x.Email == "kitchen@studenthotel.local");

        if (student is null || kitchenStaff is null)
        {
            Console.WriteLine("⚠️  Demo student or kitchen user not found. Skipping meal cards seed.");
            return;
        }

        var card = new MealCardEntity
        {
            StudentId = student.Id,
            CardNumber = "MC-000001",
            IssuedAtUtc = DateTime.UtcNow.AddMonths(-1),
            IsActive = true
        };
        context.MealCards.Add(card);
        await context.SaveChangesAsync();

        var todaysBreakfast = menus.First(m => m.Date == today && m.MealType == MealType.Breakfast);
        context.MealServings.Add(new MealServingEntity
        {
            MealCardId = card.Id,
            MenuId = todaysBreakfast.Id,
            ServedAtUtc = DateTime.UtcNow,
            ServedByUserId = kitchenStaff.Id
        });
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: meals, menus, meal card and a served meal added.");
    }

    /// <summary>
    /// Two notifications for the demo student (Member 3's table): one unread, one read.
    /// </summary>
    private static async Task SeedNotificationsAsync(DatabaseContext context)
    {
        if (await context.Notifications.IgnoreQueryFilters().AnyAsync())
            return;

        var student = await context.Users.FirstOrDefaultAsync(x => x.Email == "student@studenthotel.local");
        var receptionist = await context.Users.FirstOrDefaultAsync(x => x.Email == "reception@studenthotel.local");

        if (student is null)
            return;

        context.Notifications.AddRange(
            new NotificationEntity
            {
                UserId = student.Id,
                Title = "Monthly charge",
                Message = "Your charge for this month is ready. You can pay it online on the My charges page.",
                Type = NotificationType.Payment
            },
            new NotificationEntity
            {
                UserId = student.Id,
                Title = "Welcome to the student hotel",
                Message = "Your room is 101. Reception is open every day from 8:00 to 20:00.",
                Type = NotificationType.Info,
                IsRead = true,
                ReadAtUtc = DateTime.UtcNow.AddDays(-5),
                CreatedByUserId = receptionist?.Id
            });
        await context.SaveChangesAsync();

        Console.WriteLine("✅ Dynamic seed: demo notifications added.");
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