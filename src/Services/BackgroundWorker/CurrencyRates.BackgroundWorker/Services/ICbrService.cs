using CurrencyRates.BackgroundWorker.Models;

namespace CurrencyRates.BackgroundWorker.Services;

public interface ICbrService
{
    Task<CbrDailyResponse?> GetDailyRatesAsync();
}
