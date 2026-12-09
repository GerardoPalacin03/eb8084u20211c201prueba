using eb8084u20211c201prueba.API.Operations.Domain.Model.Entities;
using eb8084u20211c201prueba.API.Operations.Domain.Repositories;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

namespace eb8084u20211c201prueba.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

/// <summary>Entity Framework Core repository of the patients.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public class PatientRepository(AppDbContext context) : BaseRepository<Patient>(context), IPatientRepository;
