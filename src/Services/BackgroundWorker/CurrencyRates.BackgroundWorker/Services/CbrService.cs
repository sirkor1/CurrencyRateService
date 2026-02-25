using System.Text;
using System.Xml.Serialization;
using CurrencyRates.BackgroundWorker.Models;
using CurrencyRates.BackgroundWorker.Options;
using Microsoft.Extensions.Options;

namespace CurrencyRates.BackgroundWorker.Services;

public class CbrService : ICbrService
{
    public const string HttpClientName = "cbr";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<CbrService> _logger;
    private readonly string _cbrApiUrl;

    public CbrService(
        IHttpClientFactory httpClientFactory,
        ILogger<CbrService> logger,
        IOptions<WorkerOptions> options)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _cbrApiUrl = options.Value.CbrApiUrl;
    }

    public async Task<CbrDailyResponse?> GetDailyRatesAsync()
    {
        try
        {
            var httpClient = _httpClientFactory.CreateClient(HttpClientName);
            var response = await httpClient.GetAsync(_cbrApiUrl);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to fetch currency rates from CBR. Status code: {StatusCode}", response.StatusCode);
                return null;
            }

            var bytes = await response.Content.ReadAsByteArrayAsync();
            var xmlContent = Encoding.GetEncoding("windows-1251").GetString(bytes);

            var serializer = new XmlSerializer(typeof(CbrDailyResponse));
            using var stringReader = new StringReader(xmlContent);
            var result = serializer.Deserialize(stringReader) as CbrDailyResponse;

            _logger.LogInformation("Successfully fetched {Count} currencies from CBR", result?.Valutes.Count ?? 0);

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching currency rates from CBR");
            return null;
        }
    }
}