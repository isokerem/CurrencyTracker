using System.Text.Json.Serialization;

namespace CurrencyTracker.Models;

public class CurrencyResponse
{
    [JsonPropertyName("base")]
    public string Base { get; set; } = string.Empty;

    [JsonPropertyName("rates")]
    public Dictionary<string, decimal> Rates { get; set; } = new();
}
