using eb8084u20211c201prueba.API.Operations.Domain.Model.Entities;
using eb8084u20211c201prueba.API.Shared.Domain.Repositories;

namespace eb8084u20211c201prueba.API.Operations.Domain.Repositories;

/// <summary>Persistence contract of the patients.</summary>
/// <remarks>APELLIDOS_NOMBRES</remarks>
public interface IPatientRepository : IBaseRepository<Patient>;
