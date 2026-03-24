using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

public class WeatherController : Controller
{
    private string apiKey = "YOUR_API_KEY";

    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(string city)
    {
        if (string.IsNullOrEmpty(city))
        {
            ViewBag.Error = "Enter city name";
            return View();
        }

        try
        {
            var client = new HttpClient();

            string url =
            $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "City not found";
                return View();
            }

            var json = await response.Content.ReadAsStringAsync();

            var weather =
                JsonSerializer.Deserialize<WeatherModel>(json);

            return View(weather);
        }
        catch
        {
            ViewBag.Error = "API request failed";
            return View();
        }
    }
}