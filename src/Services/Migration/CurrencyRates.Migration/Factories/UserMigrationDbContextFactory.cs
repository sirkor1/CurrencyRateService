using CurrencyRates.Migration.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace CurrencyRates.Migration.Factories;

public class UserMigrationDbContextFactory : IDesignTimeDbContextFactory<UserMigrationDbContext>
{
    public UserMigrationDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<UserMigrationDbContext>();
        optionsBuilder.UseNpgsql(connectionString);

        return new UserMigrationDbContext(optionsBuilder.Options);
    }
}
