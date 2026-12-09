using Microsoft.EntityFrameworkCore;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Aggregates;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Entities;
using eb8084u20211c201prueba.API.Shared.Domain.Model.ValueObjects;

namespace eb8084u20211c201prueba.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>Object-relational mapping of the operations context.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public static class ModelBuilderExtensions
{
    public static void ApplyOperationsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Patient>().HasKey(p => p.Id);
        builder.Entity<Patient>().Property(p => p.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Patient>().Property(p => p.FirstName).IsRequired().HasMaxLength(50);
        builder.Entity<Patient>().Property(p => p.LastName).IsRequired().HasMaxLength(50);
        builder.Entity<Patient>().Property(p => p.CareClinicId)
            .HasConversion(id => id.Value, value => new CareClinicId(value))
            .IsRequired();
        builder.Entity<Patient>().Property(p => p.InsurancePlanId).IsRequired();

        builder.Entity<Appointment>().HasKey(a => a.Id);
        builder.Entity<Appointment>().Property(a => a.Id).IsRequired().ValueGeneratedOnAdd();
        builder.Entity<Appointment>().Property(a => a.PatientId).IsRequired();
        builder.Entity<Appointment>().Property(a => a.FacilityId).IsRequired();
        builder.Entity<Appointment>().Property(a => a.ScheduledAt).IsRequired();
        // One appointment per patient
        builder.Entity<Appointment>().HasIndex(a => a.PatientId).IsUnique();
        builder.Entity<Appointment>().HasOne<Patient>().WithMany().HasForeignKey(a => a.PatientId);
        // The facility belongs to another bounded context, so it is referenced only by its id
        builder.Entity<Appointment>().HasIndex(a => a.FacilityId);
    }
}
