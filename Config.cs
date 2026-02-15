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
            var defaultConfig = new Config();
            var json = JsonSerializer.Serialize(defaultConfig, JsonOptions);
            File.WriteAllText(configPath, json);
            throw new InvalidOperationException(
                $"No config.json found. A template has been created at:\n{configPath}\n\nPlease add your OpenAI API key and restart.");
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
