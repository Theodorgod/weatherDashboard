using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WeatherDashboard.Services;

namespace WeatherDashboard
{
    public partial class MainWindow : Window
    {
        private readonly WeatherService _weatherService = new WeatherService();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void GetWeather_Click(object sender, RoutedEventArgs e)
        {
            string city = CityInput.Text;
            if (string.IsNullOrWhiteSpace(city)) return;

            var weather = await _weatherService.GetWeatherAsync((-90, 90), (-180, 180));
            ResultText.Text = $"Temp: {weather.main.temp}°C\n" +
                              $"Wind: {weather.wind.speed} m/s\n" +
                              $"Condition: {weather.weather[0].description}";
        }
    }
}