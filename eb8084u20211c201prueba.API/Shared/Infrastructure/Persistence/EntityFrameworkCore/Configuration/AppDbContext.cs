using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using eb8084u20211c201prueba.API.Assets.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using eb8084u20211c201prueba.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using eb8084u20211c201prueba.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Seeding;


namespace eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>Database context of the MedicaCare platform.</summary>
/// <remarks>Gerardo Palacin</remarks>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Sets the CreatedAt and UpdatedAt audit values
        builder.AddCreatedUpdatedInterceptor();
        builder.UseSeeding((context, _) => PatientSeeder.Seed(context));
        builder.UseAsyncSeeding((context, _, cancellationToken) => PatientSeeder.SeedAsync(context, cancellationToken));
        base.OnConfiguring(builder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyAssetsConfiguration();
        builder.ApplyOperationsConfiguration();
        // Must be the last call
        builder.UseSnakeCaseNamingConvention();
    }
}