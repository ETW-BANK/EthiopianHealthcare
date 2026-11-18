using EthiopianHealthcare.Application.Prescriptions;

namespace EthiopianHealthcare.Api.BackgroundJobs
{
    public class PrescriptionExpiryWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
      
        private readonly ILogger<PrescriptionExpiryWorker> _logger;

        public PrescriptionExpiryWorker(
            IServiceProvider serviceProvider,
           
            ILogger<PrescriptionExpiryWorker> logger)
        {
            _serviceProvider = serviceProvider;
         
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Prescription Expiry Worker started.");

            // Run every 1 hour
            using var timer = new PeriodicTimer(TimeSpan.FromSeconds(15));

            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    _logger.LogInformation("Checking for expired pharmacy suggestions...");

                    // We must create a scope to resolve scoped services (like DbContext)
                    using var scope = _serviceProvider.CreateScope();
                    var expiryService = scope.ServiceProvider.GetRequiredService<IPrescriptionExpiryService>(); 
                    await expiryService.ExpireStaleSuggestionsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while expiring stale suggestions.");
                }
            }
        }
    }
}