using Microsoft.VisualBasic.Logging;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace WeatherApp1
{
    public partial class Form1 : Form
    {
        // Declare HttpClient to use for making the API call
        private static readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
        }

        // Event handler for the "Get Weather" button click
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            string city = txtCity.Text.Trim();  // Get city name from TextBox

            if (!string.IsNullOrEmpty(city))  // Ensure user enters a city name
            {
                // Call GetWeatherData method to fetch and display weather
                await GetWeatherData(city);
            }
            else
            {
                MessageBox.Show("Please enter a city name.");
            }
        }

        // Method to fetch weather data using the OpenWeatherMap API
        private async Task GetWeatherData(string city)
        {
            try
            {
                // Replace with your actual OpenWeatherMap API key
                string apiKey = "0f1bfd5a2cc95b4c63384710c4d15306";  // Your actual API key

                // Construct the URL using the city name (for simplicity, using city name instead of lat/lon)
                string url = $"https://api.openweathermap.org/data/2.5/weather?q= {city}&appid={apiKey}&units=metric";


                // Debugging: Print out the URL to ensure it's correct
                Console.WriteLine("API URL: " + url);

                // Make the async GET request to the OpenWeatherMap API
                HttpResponseMessage response = await client.GetAsync(url);

                // Check if the response is successful
                if (response.IsSuccessStatusCode)
                {
                    // Parse the JSON response
                    string content = await response.Content.ReadAsStringAsync();
                    JObject weatherData = JObject.Parse(content);

                    // Extract current weather data from the response
                    double temperature = weatherData["main"]["temp"].ToObject<double>();
                    string description = weatherData["weather"][0]["description"].ToString();
                    int humidity = weatherData["main"]["humidity"].ToObject<int>();
                    double windSpeed = weatherData["wind"]["speed"].ToObject<double>();

                    // Update the UI with the fetched data
                    lblTemp.Text = $"Temperature: {temperature}°C";
                    lblDescription.Text = $"Weather Condition: {description}";
                    lblHumidity.Text = $"Humidity: {humidity}%";
                    lblWindSpeed.Text = $"Wind Speed: {windSpeed} m/s";
                }
                else
                {
                    // If the API call is not successful, show an error message
                    string errorMessage = $"Error: {response.StatusCode} - {response.ReasonPhrase}";
                    Console.WriteLine("Error Message: " + errorMessage);
                    MessageBox.Show($"Failed to retrieve weather data. {errorMessage}");
                }
            }
            catch (Exception ex)
            {
                // Catch any errors (e.g., network issues) and show an error message
                Console.WriteLine("Exception: " + ex.Message);
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}
