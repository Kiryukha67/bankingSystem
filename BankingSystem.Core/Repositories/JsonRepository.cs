using System.Text.Json;

namespace BankingSystem.Repositories;

public class JsonRepository<T> : FileRepository<T> where T : class, IEntity
{
    public JsonRepository(string path) : base(path)
    {
        LoadData();
    }

    protected override List<T> Deserialize(string text)
    {
        return JsonSerializer.Deserialize<List<T>>(text)
            ?? throw new JsonException("Очікується список рахунків.");
    }

    protected override string Serialize(List<T> items)
    {
        return JsonSerializer.Serialize(items, new JsonSerializerOptions { WriteIndented = true });
    }
}
