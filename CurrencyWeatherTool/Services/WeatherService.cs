
using System.Globalization;
using System.Text.Json;
using CurrencyWeatherTool.Models;

namespace CurrencyWeatherTool.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<(GeocodingResult Location, CurrentWeather Weather)>
        GetCurrentWeatherAsync(
            string city,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city))
        {
            throw new ArgumentException("City name cannot be empty.");
        }

        string geocodingUrl =
            $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city.Trim())}&count=1&language=en&format=json";

        using HttpResponseMessage geocodingResponse =
            await _httpClient.GetAsync(geocodingUrl, cancellationToken);

        string geocodingJson =
            await geocodingResponse.Content.ReadAsStringAsync(cancellationToken);

        if (!geocodingResponse.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Geocoding request failed. Status: {(int)geocodingResponse.StatusCode}. Response: {geocodingJson}",
                null,
                geocodingResponse.StatusCode);
        }

        GeocodingResponse? locationData =
            JsonSerializer.Deserialize<GeocodingResponse>(geocodingJson);

        GeocodingResult? location = locationData?.Results?.FirstOrDefault();

        if (location is null)
        {
            throw new InvalidOperationException(
                $"No location was found for '{city}'.");
        }

        string latitude =
            location.Latitude.ToString(CultureInfo.InvariantCulture);

        string longitude =
            location.Longitude.ToString(CultureInfo.InvariantCulture);

        string weatherUrl =
            $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m,relative_humidity_2m,apparent_temperature,precipitation,weather_code,wind_speed_10m";

        using HttpResponseMessage weatherResponse =
            await _httpClient.GetAsync(weatherUrl, cancellationToken);

        string weatherJson =
            await weatherResponse.Content.ReadAsStringAsync(cancellationToken);

        if (!weatherResponse.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Weather forecast request failed. Status: {(int)weatherResponse.StatusCode}. Response: {weatherJson}",
                null,
                weatherResponse.StatusCode);
        }

        WeatherResponse? weatherData =
            JsonSerializer.Deserialize<WeatherResponse>(weatherJson);

        if (weatherData?.Current is null)
        {
            throw new InvalidOperationException(
                "Weather information could not be retrieved.");
        }

        return (location, weatherData.Current);
    }
}
