using StudentHotel.Domain.Entities.Admissions;
using StudentHotel.Domain.Entities.Communication;
using StudentHotel.Domain.Entities.Jobs;
using StudentHotel.Domain.Entities.Kitchen;

namespace StudentHotel.Application.Abstractions;

// Application layer
public interface IAppDbContext
{
    DbSet<StudentHotelUserEntity> Users { get; }
    DbSet<RefreshTokenEntity> RefreshTokens { get; }

    DbSet<RoomEntity> Rooms { get; }
    DbSet<ContractEntity> Contracts { get; }
    DbSet<AbsenceNoticeEntity> AbsenceNotices { get; }
    DbSet<BlacklistEntryEntity> BlacklistEntries { get; }

    DbSet<MonthlyChargeEntity> MonthlyCharges { get; }
    DbSet<AppSettingsEntity> AppSettings { get; }
    DbSet<PaymentEntity> Payments { get; }

    DbSet<JobRunEntity> JobRuns { get; }

    // Admissions (Member 1) - tables only, added in #23
    DbSet<FacultyEntity> Faculties { get; }
    DbSet<AdmissionCallEntity> AdmissionCalls { get; }
    DbSet<ApplicationEntity> Applications { get; }
    DbSet<ApplicationDocumentEntity> ApplicationDocuments { get; }

    // Kitchen and communication (Member 3) - tables only, added in #23
    DbSet<MealEntity> Meals { get; }
    DbSet<MenuEntity> Menus { get; }
    DbSet<MealCardEntity> MealCards { get; }
    DbSet<MealServingEntity> MealServings { get; }
    DbSet<NotificationEntity> Notifications { get; }

    Task<int> SaveChangesAsync(CancellationToken ct);
}