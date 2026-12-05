using System.Text.Json;
using System.Text.Json.Serialization;

namespace BankingSystem.Configuration;

public static class ConfigReader
{
    public static AppConfig Read(string path)
    {
        AppConfig config = JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(path))
            ?? throw new JsonException("Порожня конфігурація.");
        if (config.Storage is null || string.IsNullOrWhiteSpace(config.Storage.Type)
            || string.IsNullOrWhiteSpace(config.Storage.Path))
        {
            throw new JsonException("Секція Storage повинна містити Type та Path.");
        }
        return config;
    }
}


public class StorageOptions
{
    [JsonRequired]
    public string Type { get; set; } = "InMemory";
    [JsonRequired]
    public string Path { get; set; } = "data/accounts.json";
}

public class AppConfig
{
    [JsonRequired]
    public StorageOptions Storage { get; set; } = new();
}

