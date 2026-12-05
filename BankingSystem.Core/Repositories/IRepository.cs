namespace BankingSystem.Repositories;

public interface IRepository<T> where T : IEntity
{
    void Add(T item);
    bool Remove(T item);
    IEnumerable<T> GetAll();
    T? GetById(int id);
    void Update(T item);
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task RemoveAsync(int id, CancellationToken cancellationToken = default);
}
