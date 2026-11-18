using EthiopianHealthcare.Application.Auth;
using EthiopianHealthcare.Application.History;
using EthiopianHealthcare.Application.Numbering;
using EthiopianHealthcare.Application.Pharmacy;
using EthiopianHealthcare.Application.Prescriptions;
using EthiopianHealthcare.Infrastructure;
using EthiopianHealthcare.Infrastructure.Auth;
using EthiopianHealthcare.Infrastructure.History;
using EthiopianHealthcare.Infrastructure.Numbering;
using EthiopianHealthcare.Infrastructure.Pharmacy;
using EthiopianHealthcare.Infrastructure.Prescription;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Database
builder.Services.AddDbContext<HealthcareDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// OR: options.UseNpgsql(...) for PostgreSQL


// 2. Register Services
builder.Services.AddScoped<IPatientSequenceProvider, SqlServerPatientSequenceProvider>();
builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
builder.Services.AddScoped<IPatientHistoryService, PatientHistoryService>();
builder.Services.AddScoped<IPrescriptionExpiryService, PrescriptionExpiryService>();    
builder.Services.AddHostedService<EthiopianHealthcare.Api.BackgroundJobs.PrescriptionExpiryWorker>();
builder.Services.AddScoped<IPharmacyLookupService, PharmacyLookupService>();
builder.Services.AddScoped<IAuthService, AuthService>();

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
app.UseMiddleware<EthiopianHealthcare.Api.Middleware.ExceptionHandlingMiddleware>();
// 4. Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Map the UI to /scalar/v1
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();