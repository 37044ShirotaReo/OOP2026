using System.Net.Http;
using System.Text.Json;
using WeatherApp.Models;

namespace WeatherApp.Services {
    public class WeatherService {
        private readonly HttpClient _httpClient;

        public WeatherService() {
            _httpClient = new HttpClient();
        }

        public async Task<WeatherData?> GetCurrentWeatherAsync(double latitude,double longitude) {
            string url =
                "https://api.open-meteo.com/v1/forecast" +
                $"?latitude={latitude}" +
                $"&longitude={longitude}" +
                "&current=temperature_2m,weather_code,relative_humidity_2m,wind_speed_10m" +
                "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max" +
                "&timezone=Asia%2FTokyo";

            var response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            using JsonDocument document = JsonDocument.Parse(json);

            JsonElement current =
                document.RootElement.GetProperty("current");

            JsonElement daily =
                document.RootElement.GetProperty("daily");

            var dates =
                daily.GetProperty("time");

            var weatherCodes =
                daily.GetProperty("weather_code");

            var maxTemps =
                daily.GetProperty("temperature_2m_max");

            var minTemps =
                daily.GetProperty("temperature_2m_min");

            var precipitation =
                daily.GetProperty("precipitation_probability_max");

            var weatherData = new WeatherData {
                Temperature =
                    current.GetProperty("temperature_2m").GetDouble(),

                WeatherCode =
                    current.GetProperty("weather_code").GetInt32(),

                Humidity =
                    current.GetProperty("relative_humidity_2m").GetInt32(),

                WindSpeed =
                    current.GetProperty("wind_speed_10m").GetDouble()
            };

            for (int i = 0; i < dates.GetArrayLength(); i++) {
                weatherData.Forecasts.Add(
                    new DailyForecast {
                        Date = DateTime.Parse(
                            dates[i].GetString()!),

                        WeatherCode =
                            weatherCodes[i].GetInt32(),

                        MaxTemperature =
                            maxTemps[i].GetDouble(),

                        MinTemperature =
                            minTemps[i].GetDouble(),

                        PrecipitationProbability =
                            precipitation[i].GetInt32()
                    });
            }

            return weatherData;
        }
    }
}
