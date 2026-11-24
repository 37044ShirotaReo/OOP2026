namespace WeatherApp.Models {
    public class CityInfo {
        public string Name { get; set; } = string.Empty;

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public override string ToString() {
            return Name;
        }
    }
}