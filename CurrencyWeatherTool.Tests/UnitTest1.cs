
using System.Net;
using System.Text;
using CurrencyWeatherTool.Services;
using Moq;
using Moq.Protected;
using Xunit;

namespace CurrencyWeatherTool.Tests;

public class UnitTest1
{
    [Fact]
    public async Task ConvertCurrencyAsync_ReturnsCorrectConvertedAmount()
    {
        var handler = new Mock<HttpMessageHandler>();

        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                        "amount": 1,
                        "base": "USD",
                        "date": "2026-12-11",
                        "rates": {
                            "ZAR": 18.50
                        }
                    }
                    """,
                    Encoding.UTF8,
                    "application/json")
            });

        using var client = new HttpClient(handler.Object);
        var service = new CurrencyService(client);

        decimal result = await service.ConvertCurrencyAsync(10, "USD", "ZAR");

        Assert.Equal(185.00m, result);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_SameCurrency_ReturnsOriginalAmount()
    {
        var handler = new Mock<HttpMessageHandler>();

        using var client = new HttpClient(handler.Object);
        var service = new CurrencyService(client);

        decimal result = await service.ConvertCurrencyAsync(100, "ZAR", "ZAR");

        Assert.Equal(100m, result);

        handler.Protected().Verify(
            "SendAsync",
            Times.Never(),
            ItExpr.IsAny<HttpRequestMessage>(),
            ItExpr.IsAny<CancellationToken>());
    }

    [Fact]
    public async Task ConvertCurrencyAsync_InvalidAmount_ThrowsArgumentException()
    {
        using var client = new HttpClient();
        var service = new CurrencyService(client);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.ConvertCurrencyAsync(0, "USD", "ZAR"));
    }

    [Fact]
    public async Task ConvertCurrencyAsync_MissingRate_ThrowsInvalidOperationException()
    {
        var handler = new Mock<HttpMessageHandler>();

        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                        "amount": 1,
                        "base": "USD",
                        "date": "2026-12-11",
                        "rates": {}
                    }
                    """,
                    Encoding.UTF8,
                    "application/json")
            });

        using var client = new HttpClient(handler.Object);
        var service = new CurrencyService(client);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ConvertCurrencyAsync(10, "USD", "ZAR"));
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_ReturnsWeatherInformation()
    {
        var handler = new Mock<HttpMessageHandler>();

        handler.Protected()
            .SetupSequence<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                        "results": [
                            {
                                "name": "Johannesburg",
                                "country": "South Africa",
                                "latitude": -26.20,
                                "longitude": 28.04,
                                "timezone": "Africa/Johannesburg"
                            }
                        ]
                    }
                    """,
                    Encoding.UTF8,
                    "application/json")
            })
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                        "current": {
                            "temperature_2m": 25.5,
                            "relative_humidity_2m": 40,
                            "apparent_temperature": 26.0,
                            "precipitation": 0.0,
                            "weather_code": 1,
                            "wind_speed_10m": 12.5
                        }
                    }
                    """,
                    Encoding.UTF8,
                    "application/json")
            });

        using var client = new HttpClient(handler.Object);
        var service = new WeatherService(client);

        var result = await service.GetCurrentWeatherAsync("Johannesburg");

        Assert.Equal("Johannesburg", result.Location.Name);
        Assert.Equal("South Africa", result.Location.Country);
        Assert.Equal(25.5, result.Weather.Temperature);
        Assert.Equal(40, result.Weather.RelativeHumidity);
        Assert.Equal(26.0, result.Weather.ApparentTemperature);
        Assert.Equal(0.0, result.Weather.Precipitation);
        Assert.Equal(1, result.Weather.WeatherCode);
        Assert.Equal(12.5, result.Weather.WindSpeed);
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_CityNotFound_ThrowsInvalidOperationException()
    {
        var handler = new Mock<HttpMessageHandler>();

        handler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """
                    {
                        "results": []
                    }
                    """,
                    Encoding.UTF8,
                    "application/json")
            });

        using var client = new HttpClient(handler.Object);
        var service = new WeatherService(client);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.GetCurrentWeatherAsync("UnknownCity"));
    }

    [Fact]
    public async Task GetCurrentWeatherAsync_EmptyCity_ThrowsArgumentException()
    {
        using var client = new HttpClient();
        var service = new WeatherService(client);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetCurrentWeatherAsync(""));
    }
}
