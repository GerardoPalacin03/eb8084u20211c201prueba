using Microsoft.EntityFrameworkCore;
using eb8084u20211c201prueba.API.Assets.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Assets.Domain.Model.ValueObjects;
using eb8084u20211c201prueba.API.Shared.Domain.Model.ValueObjects;

namespace eb8084u20211c201prueba.API.Assets.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>Object-relational mapping of the assets context.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public static class ModelBuilderExtensions
{
    public static void ApplyAssetsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Facility>().HasKey(f => f.Id);
        builder.Entity<Facility>().Property(f => f.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Facility>().Property(f => f.MedicalUnitCode)
            .HasConversion(code => code.Value, value => new MedicalUnitCode(value))
            .IsRequired()
            .HasMaxLength(8);
        builder.Entity<Facility>().HasIndex(f => f.MedicalUnitCode).IsUnique();
        builder.Entity<Facility>().Property(f => f.FacilityType)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(1);
        builder.Entity<Facility>().Property(f => f.CareClinicId)
            .HasConversion(id => id.Value, value => new CareClinicId(value))
            .IsRequired();
        builder.Entity<Facility>().Property(f => f.Capacity)
            .HasConversion(capacity => capacity.Value, value => new FacilityCapacity(value))
            .IsRequired();
    }
}
