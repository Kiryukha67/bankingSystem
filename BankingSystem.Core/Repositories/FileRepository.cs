namespace BankingSystem.Repositories;

public abstract class FileRepository<T> : InMemoryRepository<T> where T : class, IEntity
{
    private readonly string path;

    protected FileRepository(string path)
    {
        this.path = Path.GetFullPath(path);
    }

    protected abstract List<T> Deserialize(string text);
    protected abstract string Serialize(List<T> items);

    protected void LoadData()
    {
        try
        {
            Items = Deserialize(File.ReadAllText(path));
        }
        catch (FileNotFoundException)
        {
            Items = new();
        }
        catch (DirectoryNotFoundException)
        {
            Items = new();
        }
        // Інші файлові помилки обробляє Program; пошкоджений файл не перезаписується.
    }

    protected override void Commit(List<T> items)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, Serialize(items));
        Items = items;
    }

    private async Task SaveDataAsync(List<T> items, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        string text = Serialize(items);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, text, token);
        Items = items;
    }

    public override async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await SaveDataAsync(WithAdded(entity), cancellationToken);
    }

    public override async Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await SaveDataAsync(WithUpdated(entity), cancellationToken);
    }

    public override async Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        await SaveDataAsync(Items.Where(item => item.Id != id).ToList(), cancellationToken);
    }
}
