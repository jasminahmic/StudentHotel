namespace StudentHotel.Infrastructure.Database.Seeders;

public partial class StaticDataSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        // Static data is added in the migration
        // if it does not exist in the DB at the time of creating the migration.
        // Nothing to seed here for now: roles are boolean flags on the user,
        // and demo data is added at runtime by DynamicDataSeeder.
    }
}