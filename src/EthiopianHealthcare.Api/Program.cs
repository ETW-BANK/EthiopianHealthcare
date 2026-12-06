using EthiopianHealthcare.Api.Hubs;
using EthiopianHealthcare.Application.Admin;
using EthiopianHealthcare.Application.Auth;
using EthiopianHealthcare.Application.History;
using EthiopianHealthcare.Application.Lab;
using EthiopianHealthcare.Application.Numbering;
using EthiopianHealthcare.Application.Patients;
using EthiopianHealthcare.Application.Pharmacy;
using EthiopianHealthcare.Application.Prescriptions;
using EthiopianHealthcare.Application.Triage;
using EthiopianHealthcare.Domain.Entities;
using EthiopianHealthcare.Domain.Enums;
using EthiopianHealthcare.Infrastructure;
using EthiopianHealthcare.Infrastructure.Admin;
using EthiopianHealthcare.Infrastructure.Auth;
using EthiopianHealthcare.Infrastructure.History;
using EthiopianHealthcare.Infrastructure.Lab;
using EthiopianHealthcare.Infrastructure.Numbering;
using EthiopianHealthcare.Infrastructure.Patients;
using EthiopianHealthcare.Infrastructure.Pharmacy;
using EthiopianHealthcare.Infrastructure.Prescription;
using EthiopianHealthcare.Infrastructure.Triage;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using Serilog;
using System.Text;


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/healthcare-api-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();


try
{
    Log.Information("Starting Ethiopian Healthcare API...");
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    // 1. Add Database
    builder.Services.AddDbContext<HealthcareDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// OR: options.UseNpgsql(...) for PostgreSQL
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost", "http://localhost:3000", "http://localhost:5173", "http://localhost:5174") // React/Angular/Vite default ports
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 2. Register Services
builder.Services.AddScoped<IPatientSequenceProvider, SqlServerPatientSequenceProvider>();
builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
builder.Services.AddScoped<IPatientHistoryService, PatientHistoryService>();
builder.Services.AddScoped<IPrescriptionExpiryService, PrescriptionExpiryService>();
    if (!EF.IsDesignTime)
    {
        builder.Services.AddHostedService<EthiopianHealthcare.Api.BackgroundJobs.PrescriptionExpiryWorker>();
    }
    builder.Services.AddScoped<IPharmacyLookupService, PharmacyLookupService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IFaydaAuthService, FaydaAuthService>();
builder.Services.AddScoped<ITriageService, TriageService>();
builder.Services.AddScoped<ILabService, LabService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IFacilityAdminService, FacilityAdminService>();
    builder.Services.AddSignalR();

    builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterPatientRequest>();

var jwtSecret = builder.Configuration["JwtSettings:Secret"]!;
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };

        // 👇 ADD THIS BLOCK
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/notifications"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });


    // ...

    builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        // 1. Define the security scheme (JWT Bearer)
        // Note: The 'Reference' property is REMOVED in v2.x
        var securityScheme = new OpenApiSecurityScheme
        {
            Name = "JWT Authentication",
            Description = "Enter your JWT token",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT"
        };

        document.Components ??= new OpenApiComponents();

        // 2. Add the scheme to the Components dictionary
        // Using a Dictionary<string, IOpenApiSecurityScheme> is the correct way in v2
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[JwtBearerDefaults.AuthenticationScheme] = securityScheme;

        // 3. Add the Security Requirement using the new OpenApiSecuritySchemeReference
        // This replaces the old 'Reference' property usage
        document.Security = new List<OpenApiSecurityRequirement>
        {
            new OpenApiSecurityRequirement
            {
                // The constructor takes the scheme name and the document instance
                [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = new List<string>()
            }
        };

        return Task.CompletedTask;
    });
});

// 3. Add Controllers and API Explorer
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(); // Native .NET 9/10 OpenAPI support

var app = builder.Build();

    // --- DATABASE SEEDER (Create Super Admin) ---
    // --- DATABASE SEEDER (Create System Super Admin) ---
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<HealthcareDbContext>();

        try
        {
            if (!db.StaffMembers.Any())
            {
                Log.Information("Seeding database: No users found. Creating System Super Admin...");

                // 1. Create the default Facility (with the required CreatedBy field)
                var defaultFacility = new Facility
                {
                    Id = Guid.NewGuid().ToString(),
                    FacilityCode = "HQ-001",
                    Name = "Ministry of Health HQ",
                    Type = FacilityType.Hospital,
                    Region = "Addis Ababa",
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "System", // <--- FIX: Added this line
                    IsActive = true       // <--- In case this is also required
                };
                db.Facilities.Add(defaultFacility);
                db.PatientNumberCounters.Add(new PatientNumberCounter
                {
                    FacilityId = defaultFacility.Id,
                    LastValue = 0,
                    BlockSize = 1
                });

                // 2. Create the Super Admin
                var superAdmin = new StaffMember
                {
                    Id = Guid.NewGuid().ToString(),
                    Email = "superadmin@health.et",
                    FullName = "System Super Admin",
                    Role = "Admin",
                    FacilityId = defaultFacility.Id,
                    IsActive = true,
                    MustChangePassword = false,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("SuperAdmin123!")
                };

                db.StaffMembers.Add(superAdmin);
                db.SaveChanges();

                Log.Information("✅ System Super Admin created! Email: superadmin@health.et / Password: SuperAdmin123!");
            }
            else
            {
                Log.Information("Database already contains users. Skipping seeder.");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "❌ AN ERROR OCCURRED WHILE SEEDING THE DATABASE.");
        }
    }
    // --- END SEEDER ---
    // --- END SEEDER ---



    app.UseMiddleware<EthiopianHealthcare.Api.Middleware.ExceptionHandlingMiddleware>();
// 4. Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Map the UI to /scalar/v1
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}
app.UseCors("AllowFrontend");

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application start-up failed");
}
finally
{
    Log.CloseAndFlush();
}