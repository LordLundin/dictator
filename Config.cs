using System.Text.Json;

namespace Dictator;

public class Config
{
    public string ApiKey { get; set; } = "";
    public string Language { get; set; } = "en";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    public static Config Load()
    {
        var exeDir = AppContext.BaseDirectory;
        var configPath = Path.Combine(exeDir, "config.json");

        if (!File.Exists(configPath))
        {
            throw new InvalidOperationException(
                $"No config.json found. Please place a config.json next to the exe at:\n{configPath}\n\nSee config.example.json for the format.");
        }

        var text = File.ReadAllText(configPath);
        var config = JsonSerializer.Deserialize<Config>(text, JsonOptions)
                     ?? throw new InvalidOperationException("Failed to parse config.json");

        if (string.IsNullOrWhiteSpace(config.ApiKey) || config.ApiKey == "YOUR_API_KEY_HERE")
        {
            throw new InvalidOperationException(
                $"Please set your OpenAI API key in:\n{configPath}");
        }

        return config;
    }
}
