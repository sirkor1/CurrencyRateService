using CurrencyRates.Finance.Application.Common.Interfaces;
using CurrencyRates.Finance.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CurrencyRates.Finance.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<FinanceDbContext>((sp, options) =>
        {
            var cfg = sp.GetRequiredService<IConfiguration>();
            options.UseNpgsql(cfg.GetConnectionString("DefaultConnection"));
        });

        services.AddScoped<IFinanceDbContext>(provider =>
            provider.GetRequiredService<FinanceDbContext>());

        return services;
    }
}
