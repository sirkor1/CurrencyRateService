using CurrencyRates.BackgroundWorker.Services;
using Quartz;

namespace CurrencyRates.BackgroundWorker.Jobs;

[DisallowConcurrentExecution]
public class CurrencyUpdateJob : IJob
{
    private readonly ICbrService _cbrService;
    private readonly ICurrencyUpdateService _currencyUpdateService;
    private readonly ILogger<CurrencyUpdateJob> _logger;

    public CurrencyUpdateJob(
        ICbrService cbrService,
        ICurrencyUpdateService currencyUpdateService,
        ILogger<CurrencyUpdateJob> logger)
    {
        _cbrService = cbrService;
        _currencyUpdateService = currencyUpdateService;
        _logger = logger;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Starting currency update at {Time}", DateTime.UtcNow);

        try
        {
            var response = await _cbrService.GetDailyRatesAsync();

            if (response == null || response.Valutes.Count == 0)
            {
                _logger.LogWarning("No currency data received from CBR");
                return;
            }

            await _currencyUpdateService.UpdateCurrenciesAsync(response);

            _logger.LogInformation("Currency update completed successfully at {Time}", DateTime.UtcNow);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during currency update");
        }
    }
}