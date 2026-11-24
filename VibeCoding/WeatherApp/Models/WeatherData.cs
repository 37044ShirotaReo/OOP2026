using System.Collections.Generic;

namespace WeatherApp.Models {
    public class WeatherData {
        public double Temperature { get; set; }

        public int WeatherCode { get; set; }

        public int Humidity { get; set; }

        public double WindSpeed { get; set; }

        public List<DailyForecast> Forecasts { get; set; } = new();

        public string WeatherText {
            get {
                return WeatherCode switch {
                    0 => "快晴",
                    1 => "晴れ",
                    2 => "一部曇り",
                    3 => "曇り",
                    _ => "不明"
                };
            }
        }
    }
}