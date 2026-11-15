using EthiopianHealthcare.Application.History;
using EthiopianHealthcare.Application.Numbering;
using EthiopianHealthcare.Application.Prescriptions;
using EthiopianHealthcare.Infrastructure;
using EthiopianHealthcare.Infrastructure.History;
using EthiopianHealthcare.Infrastructure.Numbering;
using EthiopianHealthcare.Infrastructure.Prescription;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Database
builder.Services.AddDbContext<HealthcareDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// OR: options.UseNpgsql(...) for PostgreSQL


// 2. Register Services
builder.Services.AddScoped<IPatientSequenceProvider, SqlServerPatientSequenceProvider>();
builder.Services.AddScoped<IPrescriptionService, PrescriptionService>();
builder.Services.AddScoped<IPatientHistoryService, PatientHistoryService>();

// 3. Add Controllers and API Explorer
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(); // Native .NET 9/10 OpenAPI support
var app = builder.Build();

// 4. Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Map the UI to /scalar/v1
    app.MapScalarApiReference();
    app.MapGet("/", () => Results.Redirect("/scalar/v1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();