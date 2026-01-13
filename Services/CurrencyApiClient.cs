using System.Net.Http.Json;
using System.Text.Json;
using CurrencyTracker.Models;

namespace CurrencyTracker.Services;

public class CurrencyApiClient
{
    private readonly string _endpoint;
    private readonly HttpClient _http;

    public CurrencyApiClient(string endpoint)
    {
        _endpoint = endpoint;

        _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        // Bazı API'ler için User-Agent gerekli olabiliyor. Güvenli bir default ekleyelim.
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("CurrencyTracker/1.0 (+console-app)");
    }

    public async Task<List<Currency>> FetchCurrenciesAsync()
    {
        using var resp = await _http.GetAsync(_endpoint);
        resp.EnsureSuccessStatusCode();

        var json = await resp.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        var data = JsonSerializer.Deserialize<CurrencyResponse>(json, options)
                   ?? throw new InvalidOperationException("API yanıtı çözümlenemedi.");

        if (data.Rates is null || data.Rates.Count == 0)
            throw new InvalidOperationException("API yanıtında kur bilgisi bulunamadı.");

        // Dictionary -> List<Currency> (hafızada tutulacak yapı)
        var currencies = data.Rates
            .Select(kvp => new Currency { Code = kvp.Key, Rate = kvp.Value })
            .OrderBy(c => c.Code)
            .ToList();

        return currencies;
    }
}
