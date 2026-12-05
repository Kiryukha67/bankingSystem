namespace BankingSystem.Repositories;

public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    protected List<T> Items = new();

    protected List<T> WithAdded(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (Items.Any(existing => existing.Id == item.Id))
        {
            throw new ArgumentException("Рахунок із таким Id вже існує.");
        }
        return Items.Append(item).ToList();
    }

    protected List<T> WithUpdated(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (GetById(item.Id) is null)
        {
            throw new KeyNotFoundException("Рахунок для оновлення не знайдено.");
        }
        return Items.Select(existing => existing.Id == item.Id ? item : existing).ToList();
    }

    protected virtual void Commit(List<T> items)
    {
        Items = items;
    }

    public void Add(T item)
    {
        Commit(WithAdded(item));
    }

    public bool Remove(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        List<T> remaining = Items.Where(existing => existing.Id != item.Id).ToList();
        if (remaining.Count == Items.Count)
        {
            return false;
        }
        Commit(remaining);
        return true;
    }

    public IEnumerable<T> GetAll()
    {
        return Items.ToArray();
    }

    public T? GetById(int id)
    {
        return Items.FirstOrDefault(item => item.Id == id);
    }

    public void Update(T item)
    {
        Commit(WithUpdated(item));
    }

    public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GetById(id));
    }

    public Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(GetAll());
    }

    public virtual Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Add(entity);
        return Task.CompletedTask;
    }

    public virtual Task UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Update(entity);
        return Task.CompletedTask;
    }

    public virtual Task RemoveAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        T? item = GetById(id);
        if (item is not null)
        {
            Remove(item);
        }
        return Task.CompletedTask;
    }
}

