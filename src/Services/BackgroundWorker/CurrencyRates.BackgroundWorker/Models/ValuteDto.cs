using System.Xml.Serialization;

namespace CurrencyRates.BackgroundWorker.Models;

public class ValuteDto
{
    [XmlElement("Name")]
    public string Name { get; set; } = string.Empty;

    [XmlElement("Nominal")]
    public int Nominal { get; set; } = 1;

    [XmlElement("Value")]
    public string Value { get; set; } = string.Empty;
}
