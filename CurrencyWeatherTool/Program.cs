
using CurrencyWeatherTool.Services;

namespace CurrencyWeatherTool;

internal class Program
{
    private static async Task Main()
    {
        using HttpClient httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        CurrencyService currencyService = new(httpClient);
        WeatherService weatherService = new(httpClient);

        using CancellationTokenSource cancellationTokenSource = new();

        Console.CancelKeyPress += (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            cancellationTokenSource.Cancel();
        };

        CancellationToken cancellationToken = cancellationTokenSource.Token;

        Console.WriteLine("==================================");
        Console.WriteLine("       CURRENCY AND WEATHER TOOL");
        Console.WriteLine("==================================");

        bool running = true;

        while (running && !cancellationToken.IsCancellationRequested)
        {
            Console.WriteLine();
            Console.WriteLine("1. Currency Converter");
            Console.WriteLine("2. Weather Checker");
            Console.WriteLine("3. Exit");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await RunCurrencyConverterAsync(
                            currencyService, cancellationToken);
                        break;

                    case "2":
                        await RunWeatherCheckerAsync(
                            weatherService, cancellationToken);
                        break;

                    case "3":
                        running = false;
                        Console.WriteLine("Thank you for using the tool!");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please choose 1, 2 or 3.");
                        break;
                }
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                Console.WriteLine();
                Console.WriteLine("Operation cancelled by the user.");
                running = false;
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("The request timed out. Please try again.");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Network or API error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Application closed.");
    }

    private static async Task RunCurrencyConverterAsync(
        CurrencyService currencyService,
        CancellationToken cancellationToken)
    {
        Console.Write("Enter amount: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
        {
            Console.WriteLine("Please enter a valid amount greater than zero.");
            return;
        }

        Console.Write("Enter base currency (e.g. ZAR): ");
        string baseCurrency =
            Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

        Console.Write("Enter target currency (e.g. USD): ");
        string targetCurrency =
            Console.ReadLine()?.Trim().ToUpperInvariant() ?? "";

        decimal convertedAmount = await currencyService.ConvertCurrencyAsync(
            amount,
            baseCurrency,
            targetCurrency,
            cancellationToken);

        Console.WriteLine();
        Console.WriteLine(
            $"{amount:N2} {baseCurrency} = {convertedAmount:N2} {targetCurrency}");
    }

    private static async Task RunWeatherCheckerAsync(
        WeatherService weatherService,
        CancellationToken cancellationToken)
    {
        Console.Write("Enter city name: ");

        string city = Console.ReadLine()?.Trim() ?? "";

        var result = await weatherService.GetCurrentWeatherAsync(
            city,
            cancellationToken);

        Console.WriteLine();
        Console.WriteLine(
            $"Weather for {result.Location.Name}, {result.Location.Country}");
        Console.WriteLine($"Temperature: {result.Weather.Temperature} °C");
        Console.WriteLine($"Feels like: {result.Weather.ApparentTemperature} °C");
        Console.WriteLine($"Humidity: {result.Weather.RelativeHumidity}%");
        Console.WriteLine($"Precipitation: {result.Weather.Precipitation} mm");
        Console.WriteLine($"Wind speed: {result.Weather.WindSpeed} km/h");
        Console.WriteLine($"Weather code: {result.Weather.WeatherCode}");
    }
}
