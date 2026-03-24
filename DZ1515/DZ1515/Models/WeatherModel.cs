using System.Text.Json.Serialization;

public class WeatherModel
{
    [JsonPropertyName("name")]
    public string City { get; set; }

    [JsonPropertyName("main")]
    public MainInfo Main { get; set; }

    [JsonPropertyName("weather")]
    public WeatherInfo[] Weather { get; set; }
}

public class MainInfo
{
    [JsonPropertyName("temp")]
    public double Temperature { get; set; }
}

public class WeatherInfo
{
    [JsonPropertyName("description")]
    public string Description { get; set; }
}