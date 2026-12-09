using Microsoft.EntityFrameworkCore;
using eb8084u20211c201prueba.API.Operations.Domain.Model.Entities;

namespace eb8084u20211c201prueba.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Seeding;

/// <summary>Registers the predefined patients that are missing.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public static class PatientSeeder
{
    private static Patient[] PredefinedPatients() =>
    [
        new(1, "Ethan", "Walker", 1, 301),
        new(2, "Lily", "Sinclair", 1, 301),
        new(3, "Benjamin", "Chandler", 1, 302),
        new(4, "Chloe", "Carter", 1, 302),
        new(5, "Grace", "Maddox", 2, 303),
        new(6, "Mason", "Mitchell", 2, 303),
        new(7, "Zoey", "Winslow", 2, 304),
        new(8, "Logan", "Peterson", 2, 304),
        new(9, "Scarlett", "Morgan", 3, 305),
        new(10, "Jackson", "Dempsey", 3, 305)
    ];

    public static void Seed(DbContext context)
    {
        var existingIds = context.Set<Patient>().Select(patient => patient.Id).ToList();
        context.Set<Patient>().AddRange(PredefinedPatients().Where(patient => !existingIds.Contains(patient.Id)));
        context.SaveChanges();
    }

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        var existingIds = await context.Set<Patient>().Select(patient => patient.Id).ToListAsync(cancellationToken);
        context.Set<Patient>().AddRange(PredefinedPatients().Where(patient => !existingIds.Contains(patient.Id)));
        await context.SaveChangesAsync(cancellationToken);
    }
}
