using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using CurrencyRates.Migration.Contexts;

Console.WriteLine("Currency Rates Migration Tool");
Console.WriteLine("==============================");

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("Error: Connection string not found!");
    return -1;
}

try
{
    var userOptionsBuilder = new DbContextOptionsBuilder<UserMigrationDbContext>();
    userOptionsBuilder.UseNpgsql(connectionString);

    Console.WriteLine("Applying user schema migrations...");
    using (var userContext = new UserMigrationDbContext(userOptionsBuilder.Options))
    {
        await userContext.Database.MigrateAsync();
        Console.WriteLine("User schema migrations applied successfully!");
        Console.WriteLine($"Database: {userContext.Database.GetDbConnection().Database}");
    }

    var financeOptionsBuilder = new DbContextOptionsBuilder<FinanceMigrationDbContext>();
    financeOptionsBuilder.UseNpgsql(connectionString);

    Console.WriteLine("Applying finance schema migrations...");
    using (var financeContext = new FinanceMigrationDbContext(financeOptionsBuilder.Options))
    {
        await financeContext.Database.MigrateAsync();
        Console.WriteLine("Finance schema migrations applied successfully!");
    }

    return 0;
}
catch (Exception ex)
{
    Console.WriteLine($"Error applying migrations: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
    return -1;
}
