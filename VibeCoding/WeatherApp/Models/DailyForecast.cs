namespace WeatherApp.Models {
    public class DailyForecast {
        public DateTime Date { get; set; }

        public int WeatherCode { get; set; }

        public double MaxTemperature { get; set; }

        public double MinTemperature { get; set; }

        public int PrecipitationProbability { get; set; }

        public string WeatherText {
            get {
                return WeatherCode switch {
                    0 => "快晴",
                    1 => "晴れ",
                    2 => "一部曇り",
                    3 => "曇り",
                    45 => "霧",
                    61 => "雨",
                    63 => "雨",
                    65 => "大雨",
                    71 => "雪",
                    _ => "不明"
                };
            }
        }
    }
}
