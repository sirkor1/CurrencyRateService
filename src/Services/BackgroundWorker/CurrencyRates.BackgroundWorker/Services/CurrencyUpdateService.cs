using System.Globalization;
using CurrencyRates.BackgroundWorker.Data;
using CurrencyRates.BackgroundWorker.Models;
using CurrencyRates.Shared.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.BackgroundWorker.Services;

public class CurrencyUpdateService : ICurrencyUpdateService
{
    private readonly CurrencyDbContext _dbContext;
    private readonly ILogger<CurrencyUpdateService> _logger;

    public CurrencyUpdateService(CurrencyDbContext dbContext, ILogger<CurrencyUpdateService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task UpdateCurrenciesAsync(CbrDailyResponse response)
    {
        var updatedCount = 0;
        var createdCount = 0;

        await using var transaction = await _dbContext.Database.BeginTransactionAsync();
        try
        {
            var existingCurrencies = await _dbContext.Currencies
                .ToDictionaryAsync(c => c.Name);

            foreach (var valute in response.Valutes)
            {
                if (string.IsNullOrWhiteSpace(valute.Name) || string.IsNullOrWhiteSpace(valute.Value))
                    continue;

                var rateString = valute.Value.Replace(",", ".");
                if (!decimal.TryParse(rateString, NumberStyles.Any, CultureInfo.InvariantCulture, out var rawRate))
                {
                    _logger.LogWarning("Failed to parse rate for currency {Name}: {Value}", valute.Name, valute.Value);
                    continue;
                }

                var nominal = valute.Nominal > 0 ? valute.Nominal : 1;
                var rate = rawRate / nominal;

                if (existingCurrencies.TryGetValue(valute.Name, out var existingCurrency))
                {
                    existingCurrency.Rate = rate;
                    updatedCount++;
                }
                else
                {
                    _dbContext.Currencies.Add(new Currency
                    {
                        Name = valute.Name,
                        Rate = rate
                    });
                    createdCount++;
                }
            }

            await _dbContext.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation(
                "Currency update completed. Created: {CreatedCount}, Updated: {UpdatedCount}",
                createdCount, updatedCount);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Error occurred while updating currencies in database");
        }
    }
}
