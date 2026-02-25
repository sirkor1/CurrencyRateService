using System.Xml.Serialization;

namespace CurrencyRates.BackgroundWorker.Models;

[XmlRoot("ValCurs")]
public class CbrDailyResponse
{
    [XmlElement("Valute")]
    public List<ValuteDto> Valutes { get; set; } = new List<ValuteDto>();
}
