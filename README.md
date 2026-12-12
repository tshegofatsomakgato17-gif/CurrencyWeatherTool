\# Currency and Weather Tool



\## 1. Project Overview



The Currency and Weather Tool is a .NET 10 console application that allows users to convert currencies and retrieve current weather information for a selected city.



The application uses public APIs to retrieve live information. It demonstrates asynchronous programming, HTTP requests, JSON processing, error handling, cancellation and automated testing.



\## 2. Features



\### Currency Converter

\- Accepts an amount and two currency codes.

\- Retrieves the latest available exchange rate.

\- Calculates and displays the converted amount.

\- Validates user input.

\- Handles invalid currency codes and API errors.



\### Weather Checker

\- Accepts a city name.

\- Finds the city's geographical coordinates.

\- Retrieves current weather information.

\- Displays temperature, feels-like temperature, humidity, precipitation, wind speed and weather code.

\- Handles cities that cannot be found and API errors.



\### Additional Features

\- Uses asynchronous programming with `async` and `await`.

\- Supports cancellation using `CancellationToken`.

\- Allows users to cancel operations using Ctrl+C.

\- Handles network errors and request timeouts.

\- Includes automated unit tests.



\## 3. Technologies Used



\- C#

\- .NET 10

\- HttpClient

\- Async and Await

\- CancellationToken

\- System.Text.Json

\- xUnit

\- Moq

\- Git and GitHub



\## 4. Public APIs



\### Frankfurter API



Used for currency exchange rates.



Endpoint:

https://api.frankfurter.dev/v1/latest



No API key is required.



\### Open-Meteo API



Used for city geocoding and current weather information.



Geocoding endpoint:

https://geocoding-api.open-meteo.com/v1/search



Weather forecast endpoint:

https://api.open-meteo.com/v1/forecast



No API key is required.



\## 5. Project Structure



```text

CurrencyWeatherTool/

│

├── CurrencyWeatherTool.slnx

├── README.md

├── .gitignore

│

├── CurrencyWeatherTool/

│   ├── Program.cs

│   │

│   ├── Models/

│   │   ├── CurrencyRateResponse.cs

│   │   ├── GeocodingResponse.cs

│   │   └── WeatherResponse.cs

│   │

│   └── Services/

│       ├── CurrencyService.cs

│       └── WeatherService.cs

│

└── CurrencyWeatherTool.Tests/

&#x20;   ├── CurrencyWeatherTool.Tests.csproj

&#x20;   └── UnitTest1.cs

```



\## 6. Architecture and Design



The application follows a simple separation-of-concerns structure.



\*\*Program.cs:\*\* Handles the console menu, user input, application flow and error messages.



\*\*Models:\*\* Represent the JSON data returned by the external APIs.



\*\*Services:\*\* Contain the currency conversion and weather retrieval logic.



\*\*Tests:\*\* Verify important application behaviours using automated unit tests and mocked HTTP responses.



A shared HttpClient instance is used by the services to perform HTTP requests.



\## 7. Installation and Setup



\### Prerequisites



\- .NET 10 SDK

\- Git

\- Internet connection



\### Clone the Repository



```bash

git clone https://github.com/tshegofatsomakgato17-gif/CurrencyWeatherTool.git

```



\### Open the Project



Navigate into the project folder:



```bash

cd CurrencyWeatherTool

```



\### Restore Dependencies



```bash

dotnet restore

```



\### Build the Application



```bash

dotnet build

```



\### Run the Application



```bash

dotnet run --project ./CurrencyWeatherTool/CurrencyWeatherTool.csproj

```



\## 8. Running Automated Tests



Run the following command from the solution root:



```bash

dotnet test

```



The automated tests cover currency conversion, input validation, missing exchange rates, weather retrieval and city lookup failures.



The current test suite contains seven automated tests, all of which passed during verification.



\## 9. Asynchronous Programming



Asynchronous programming is useful when an application performs operations that involve waiting, especially network requests.



In this project, async and await are used when communicating with the currency and weather APIs. These operations may take time because they depend on external servers and network connections.



Asynchronous programming allows the application to avoid blocking the executing thread while waiting for responses.



CancellationToken is also used to support cancellation of ongoing requests.



Asynchronous programming is not necessary for every operation. Simple calculations, input validation and basic formatting are usually completed quickly and do not require asynchronous execution.



\## 10. Error Handling



The application handles:

\- Invalid user input.

\- Empty city names.

\- Invalid amounts.

\- Unsupported currency codes.

\- Cities that cannot be found.

\- Network and API errors.

\- Request timeouts.

\- User-requested cancellation.



\## 11. Assumptions and Limitations



\- An active internet connection is required to retrieve currency and weather information.

\- Currency rates depend on the latest available data provided by Frankfurter.

\- Weather information depends on the availability and accuracy of Open-Meteo data.

\- City searches use the first matching location returned by the geocoding API.

\- The application is a console-based tool and does not include a graphical user interface.

\- Weather codes are displayed as numerical WMO codes rather than descriptive weather conditions.

\- API availability and response times depend on external service providers.



\## 12. Git Workflow



The project uses a main branch and a feature branch.



Feature branch:



`feature/currency-weather`



The implementation was developed on the feature branch and pushed to GitHub. The feature branch is intended to be merged into main after development and verification.



\## 13. Author



\*\*Tshegofatso Makgato\*\*



Systems Development – NQF Level 4





