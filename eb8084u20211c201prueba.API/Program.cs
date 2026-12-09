using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using eb8084u20211c201prueba.API.Assets.Application.Acl;
using eb8084u20211c201prueba.API.Assets.Application.CommandServices;
using eb8084u20211c201prueba.API.Assets.Application.Internal.CommandServices;
using eb8084u20211c201prueba.API.Assets.Application.Internal.QueryServices;
using eb8084u20211c201prueba.API.Assets.Application.QueryServices;
using eb8084u20211c201prueba.API.Assets.Domain.Repositories;
using eb8084u20211c201prueba.API.Assets.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using eb8084u20211c201prueba.API.Assets.Interfaces.Acl;
using eb8084u20211c201prueba.API.Shared.Domain.Repositories;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Interfaces.AspNetCore.Configuration;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using eb8084u20211c201prueba.API.Shared.Infrastructure.Pipeline.Middleware.Components;
using eb8084u20211c201prueba.API.Shared.Interfaces.Rest.ProblemDetails;
using eb8084u20211c201prueba.API.Operations.Application.CommandServices;
using eb8084u20211c201prueba.API.Operations.Application.Internal.CommandServices;
using eb8084u20211c201prueba.API.Operations.Domain.Repositories;
using eb8084u20211c201prueba.API.Operations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Controllers with lowercase kebab-case routes
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddControllers(options => options.Conventions.Add(new KebabCaseRouteNamingConvention()))
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = InvalidRequestResponseFactory.Create);

// Error handling and localization
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddLocalization();
builder.Services.AddSingleton<ProblemDetailsFactory>();

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("The database connection string is not configured.");
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(connectionString));

// OpenAPI documentation
builder.Services.AddOpenApi();

// Shared bounded context
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Assets bounded context
builder.Services.AddScoped<IFacilityRepository, FacilityRepository>();
builder.Services.AddScoped<IFacilityCommandService, FacilityCommandService>();
builder.Services.AddScoped<IFacilityQueryService, FacilityQueryService>();
builder.Services.AddScoped<IAssetsContextFacade, AssetsContextFacade>();

// Operations bounded context
builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<IAppointmentCommandService, AppointmentCommandService>();

var app = builder.Build();

// Creates the schema and the tables, and runs the patient seeding
using (var scope = app.Services.CreateScope())
{ 
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

app.UseExceptionHandler();

string[] supportedCultures = ["en", "en-US", "es", "es-PE"];
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));

app.MapOpenApi();
app.MapScalarApiReference();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
