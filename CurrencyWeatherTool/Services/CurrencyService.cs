
using System.Net.Http.Json;
using System.Text.Json;
using CurrencyWeatherTool.Models;

namespace CurrencyWeatherTool.Services;

public class CurrencyService
{
    private readonly HttpClient _httpClient;

    public CurrencyService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<decimal> ConvertCurrencyAsync(
        decimal amount,
        string baseCurrency,
        string targetCurrency,
        CancellationToken cancellationToken = default)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(baseCurrency) ||
            string.IsNullOrWhiteSpace(targetCurrency))
        {
            throw new ArgumentException("Currency codes cannot be empty.");
        }

        baseCurrency = baseCurrency.Trim().ToUpperInvariant();
        targetCurrency = targetCurrency.Trim().ToUpperInvariant();

        if (baseCurrency == targetCurrency)
        {
            return amount;
        }

        string url =
            $"https://api.frankfurter.dev/v1/latest?base={Uri.EscapeDataString(baseCurrency)}&symbols={Uri.EscapeDataString(targetCurrency)}";

        using HttpResponseMessage response =
            await _httpClient.GetAsync(url, cancellationToken);

        response.EnsureSuccessStatusCode();

        CurrencyRateResponse? data =
            await response.Content.ReadFromJsonAsync<CurrencyRateResponse>(
                cancellationToken: cancellationToken);

        if (data is null ||
            !data.Rates.TryGetValue(targetCurrency, out decimal rate))
        {
            throw new InvalidOperationException(
                $"No exchange rate was returned for {targetCurrency}.");
        }

        return amount * rate;
    }
}
