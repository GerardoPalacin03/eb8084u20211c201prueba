# MedicaCare Health Platform API

RESTful API for the medical facilities and appointments of MedicaCare, built with C#, .NET 10 and ASP.NET Core.

## Authorship

Palacin Lazo Gerardo Valentin (u20211c201), NRC 8084.

link: https://github.com/GerardoPalacin03/eb8084u20211c201prueba

## Bounded contexts

| Context | Content |
|---------|---------|
| `Assets` | `Facility` aggregate |
| `Operations` | `Appointment` aggregate and `Patient` entity |
| `Shared` | Base repository, unit of work, result and error model, persistence and localization |

## Endpoints

| Method | URL | Success |
|--------|-----|---------|
| POST | `/api/v1/facilities` | 201 |
| GET | `/api/v1/facilities/{facilityId}` | 200 |
| POST | `/api/v1/facilities/{facilityId}/appointments` | 201 |

## Run

1. Install the .NET SDK (9 or later) and MySQL 8.
2. Set your MySQL password in `eb8084u20211c201prueba.API/appsettings.json`.
3. Run the `http` profile. The `medicacare_health` schema and the ten patients are created on startup.
4. Open `http://localhost:5294/scalar/v1`.