namespace CurrencyRates.BackgroundWorker.Options;

public class WorkerOptions
{
    public const string Section = "Worker";

    public string CronExpression { get; init; } = "0 0/2 * * * ?";
    public string CbrApiUrl { get; init; } = "http://www.cbr.ru/scripts/XML_daily.asp";
    public int TimeoutSeconds { get; init; } = 30;
}