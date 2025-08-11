namespace WeatherApi_backend.Model
{
    public class WeatherResponse
    {
        public string City { get; set; }
        public double Temperature { get; set; }
        public string Description { get; set; }
        public int Humidity { get; set; }
        public double WindSpeed { get; set; }
    }
}
