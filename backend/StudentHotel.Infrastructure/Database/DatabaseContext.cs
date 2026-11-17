using StudentHotel.Application.Abstractions;
using StudentHotel.Domain.Entities.Admissions;
using StudentHotel.Domain.Entities.Communication;
using StudentHotel.Domain.Entities.Jobs;
using StudentHotel.Domain.Entities.Kitchen;

namespace StudentHotel.Infrastructure.Database;

public partial class DatabaseContext : DbContext, IAppDbContext
{
    public DbSet<StudentHotelUserEntity> Users => Set<StudentHotelUserEntity>();
    public DbSet<RefreshTokenEntity> RefreshTokens => Set<RefreshTokenEntity>();

    public DbSet<RoomEntity> Rooms => Set<RoomEntity>();
    public DbSet<ContractEntity> Contracts => Set<ContractEntity>();
    public DbSet<AbsenceNoticeEntity> AbsenceNotices => Set<AbsenceNoticeEntity>();
    public DbSet<BlacklistEntryEntity> BlacklistEntries => Set<BlacklistEntryEntity>();

    public DbSet<MonthlyChargeEntity> MonthlyCharges => Set<MonthlyChargeEntity>();
    public DbSet<AppSettingsEntity> AppSettings => Set<AppSettingsEntity>();
    public DbSet<PaymentEntity> Payments => Set<PaymentEntity>();

    public DbSet<JobRunEntity> JobRuns => Set<JobRunEntity>();

    // Admissions (Member 1) - tables only, added in #23
    public DbSet<FacultyEntity> Faculties => Set<FacultyEntity>();
    public DbSet<AdmissionCallEntity> AdmissionCalls => Set<AdmissionCallEntity>();
    public DbSet<ApplicationEntity> Applications => Set<ApplicationEntity>();
    public DbSet<ApplicationDocumentEntity> ApplicationDocuments => Set<ApplicationDocumentEntity>();

    // Kitchen and communication (Member 3) - tables only, added in #23
    public DbSet<MealEntity> Meals => Set<MealEntity>();
    public DbSet<MenuEntity> Menus => Set<MenuEntity>();
    public DbSet<MealCardEntity> MealCards => Set<MealCardEntity>();
    public DbSet<MealServingEntity> MealServings => Set<MealServingEntity>();
    public DbSet<NotificationEntity> Notifications => Set<NotificationEntity>();

    private readonly TimeProvider _clock;
    public DatabaseContext(DbContextOptions<DatabaseContext> options, TimeProvider clock) : base(options)
    {
        _clock = clock;
    }
}