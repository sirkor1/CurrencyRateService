using System.Text;
using CurrencyRates.BackgroundWorker.Data;
using CurrencyRates.BackgroundWorker.Jobs;
using CurrencyRates.BackgroundWorker.Options;
using CurrencyRates.BackgroundWorker.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Quartz;
using Testcontainers.PostgreSql;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace CurrencyRates.Worker.IntegrationTests;

public class CurrencyUpdateJobTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .Build();

    private WireMockServer _cbrMock = null!;
    private IJobExecutionContext _jobContext = null!;

    public async Task InitializeAsync()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        _cbrMock    = WireMockServer.Start();
        _jobContext = Substitute.For<IJobExecutionContext>();
        _jobContext.CancellationToken.Returns(CancellationToken.None);

        await _postgres.StartAsync();
    }

    public async Task DisposeAsync()
    {
        _cbrMock.Stop();
        await _postgres.DisposeAsync();
    }

    // ───────── helpers ─────────

    private CurrencyDbContext CreateDbContext()
    {
        var opts = new DbContextOptionsBuilder<CurrencyDbContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .Options;
        var ctx = new CurrencyDbContext(opts);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    private CurrencyUpdateJob BuildJob(string? cbrUrl = null)
    {
        var url = cbrUrl ?? _cbrMock.Url!;

        var services = new ServiceCollection();
        services.AddDbContext<CurrencyDbContext>(o => o.UseNpgsql(_postgres.GetConnectionString()));
        services.AddHttpClient(CbrService.HttpClientName);
        services.Configure<WorkerOptions>(o =>
        {
            o.CbrApiUrl.GetType(); // trigger binding
        });

        // Регистрируем WorkerOptions вручную с нужным URL
        var workerOptions = Options.Create(new WorkerOptions { CbrApiUrl = url });

        var sp         = services.BuildServiceProvider();
        var httpFactory = sp.GetRequiredService<IHttpClientFactory>();
        var db         = CreateDbContext();

        var cbrService    = new CbrService(httpFactory, NullLogger<CbrService>.Instance, workerOptions);
        var updateService = new CurrencyUpdateService(db, NullLogger<CurrencyUpdateService>.Instance);

        return new CurrencyUpdateJob(cbrService, updateService, NullLogger<CurrencyUpdateJob>.Instance);
    }

    private static string BuildCbrXml(params (string Name, int Nominal, string Value)[] valutes)
    {
        var items = string.Join("\n", valutes.Select(v =>
            $"""
             <Valute>
               <Name>{v.Name}</Name>
               <Nominal>{v.Nominal}</Nominal>
               <Value>{v.Value}</Value>
             </Valute>
             """));

        return $"""
                <?xml version="1.0" encoding="windows-1251"?>
                <ValCurs>
                {items}
                </ValCurs>
                """;
    }

    private void SetupCbrMock(string xml, int statusCode = 200)
    {
        _cbrMock.Reset();
        _cbrMock
            .Given(Request.Create().UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(statusCode)
                .WithHeader("Content-Type", "text/xml; charset=windows-1251")
                .WithBody(xml));
    }

    // ───────── TESTS ─────────

    [Fact]
    public async Task Execute_ValidXml_InsertsNewCurrencies()
    {
        SetupCbrMock(BuildCbrXml(("USD", 1, "90,5000"), ("EUR", 1, "98,3000")));
        var job = BuildJob();

        await job.Execute(_jobContext);

        await using var db = CreateDbContext();
        var all = await db.Currencies.ToListAsync();

        Assert.Contains(all, c => c.Name == "USD" && c.Rate == 90.5m);
        Assert.Contains(all, c => c.Name == "EUR" && c.Rate == 98.3m);
    }

    [Fact]
    public async Task Execute_ExistingCurrency_UpdatesRate()
    {
        // Предзаполняем USD со старым курсом
        await using var db = CreateDbContext();
        db.Currencies.Add(new CurrencyRates.Shared.Domain.Entities.Currency
            { Name = "UPDTEST", Rate = 50m });
        await db.SaveChangesAsync();

        SetupCbrMock(BuildCbrXml(("UPDTEST", 1, "95,0000")));
        var job = BuildJob();
        await job.Execute(_jobContext);

        await using var db2 = CreateDbContext();
        var currency = await db2.Currencies.SingleAsync(c => c.Name == "UPDTEST");
        Assert.Equal(95m, currency.Rate);
    }

    [Fact]
    public async Task Execute_NominalGreaterThanOne_DividesRateByNominal()
    {
        // 100 юань = 12,5 рублей → курс 1 юаня = 0.125
        SetupCbrMock(BuildCbrXml(("CNY100", 100, "12,5000")));
        var job = BuildJob();
        await job.Execute(_jobContext);

        await using var db = CreateDbContext();
        var currency = await db.Currencies.SingleAsync(c => c.Name == "CNY100");
        Assert.Equal(0.125m, currency.Rate);
    }

    [Fact]
    public async Task Execute_CbrReturns503_DoesNotThrow()
    {
        SetupCbrMock("", statusCode: 503);
        var job = BuildJob();

        // Ошибка CBR не должна роняить воркер
        var ex = await Record.ExceptionAsync(() => job.Execute(_jobContext));
        Assert.Null(ex);
    }

    [Fact]
    public async Task Execute_CbrServerUnavailable_DoesNotThrow()
    {
        // Используем URL на несуществующий порт
        var job = BuildJob(cbrUrl: "http://localhost:19999/xml");

        var ex = await Record.ExceptionAsync(() => job.Execute(_jobContext));
        Assert.Null(ex);
    }

    [Fact]
    public async Task Execute_EmptyValuteList_DoesNotInsertRows()
    {
        SetupCbrMock("""
            <?xml version="1.0" encoding="windows-1251"?>
            <ValCurs>
            </ValCurs>
            """);

        await using var dbBefore = CreateDbContext();
        var countBefore = await dbBefore.Currencies.CountAsync();

        var job = BuildJob();
        await job.Execute(_jobContext);

        await using var dbAfter = CreateDbContext();
        var countAfter = await dbAfter.Currencies.CountAsync();

        Assert.Equal(countBefore, countAfter);
    }

    [Fact]
    public async Task Execute_MixOfNewAndExisting_HandlesCorrectly()
    {
        await using var db = CreateDbContext();
        db.Currencies.Add(new CurrencyRates.Shared.Domain.Entities.Currency
            { Name = "MIXOLD", Rate = 10m });
        await db.SaveChangesAsync();

        SetupCbrMock(BuildCbrXml(("MIXOLD", 1, "15,0000"), ("MIXNEW", 1, "25,0000")));
        var job = BuildJob();
        await job.Execute(_jobContext);

        await using var db2 = CreateDbContext();
        var old = await db2.Currencies.SingleAsync(c => c.Name == "MIXOLD");
        var neo = await db2.Currencies.SingleAsync(c => c.Name == "MIXNEW");

        Assert.Equal(15m, old.Rate); // обновлён
        Assert.Equal(25m, neo.Rate); // добавлен
    }
}
