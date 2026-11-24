using System.Text;
using System.Windows;
using System.Windows.Controls;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp {
    public partial class MainWindow : Window {
        private readonly WeatherService _weatherService;

        public MainWindow() {
            InitializeComponent();

            _weatherService = new WeatherService();

            CityComboBox.ItemsSource = _cities;

            CityComboBox.SelectedIndex = 0;
        }

        private async Task LoadWeatherAsync() {
            try {
                if (CityComboBox.SelectedItem is not CityInfo city)
                    return;

                var weather =
                    await _weatherService.GetCurrentWeatherAsync(
                        city.Latitude,
                        city.Longitude);

                if (weather == null)
                    return;

                TemperatureTextBlock.Text =
                    $"{weather.Temperature:F1} ℃";

                WeatherTextBlock.Text =
                    weather.WeatherText;

                HumidityTextBlock.Text =
                    $"{weather.Humidity}%";

                WindSpeedTextBlock.Text =
                    $"{weather.WindSpeed:F1} km/h";

                ForecastListBox.Items.Clear();

                foreach (var forecast in weather.Forecasts) {
                    ForecastListBox.Items.Add(
                        $"{forecast.Date:MM/dd} " +
                        $"{forecast.WeatherText} " +
                        $"最高:{forecast.MaxTemperature:F1}℃ " +
                        $"最低:{forecast.MinTemperature:F1}℃ " +
                        $"降水確率:{forecast.PrecipitationProbability}%");
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private async void CityComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e) {
            await LoadWeatherAsync();
        }

        private readonly List<CityInfo> _cities =
        [
            new CityInfo
            {
                Name = "東京",
                Latitude = 35.6895,
                Longitude = 139.6917
            },

            new CityInfo
            {
                Name = "大阪",
                Latitude = 34.6937,
                Longitude = 135.5023
            },

            new CityInfo
            {
                Name = "名古屋",
                Latitude = 35.1815,
                Longitude = 136.9066
            },

            new CityInfo
            {
                Name = "札幌",
                Latitude = 43.0621,
                Longitude = 141.3544
            },

            new CityInfo
            {
                Name = "福岡",
                Latitude = 33.5902,
                Longitude = 130.4017
            }
        ];
    }
}