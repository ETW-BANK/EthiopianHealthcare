using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EthiopianHealthcare.Infrastructure
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<HealthcareDbContext>
    {
        public HealthcareDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<HealthcareDbContext>();

            // Hardcode the Docker connection string here
            optionsBuilder.UseSqlServer("Server=localhost,1434;Database=EthiopianHealthcareDb;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True");

            return new HealthcareDbContext(optionsBuilder.Options);
        }
    }
}