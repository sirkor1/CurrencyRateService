using CurrencyRates.BackgroundWorker.Models;

namespace CurrencyRates.BackgroundWorker.Services;

public interface ICurrencyUpdateService
{
    Task UpdateCurrenciesAsync(CbrDailyResponse response);
}
