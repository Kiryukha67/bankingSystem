using BankingSystem.Repositories;

namespace BankingSystem.Managers;

public class BankManager
{
    private readonly IRepository<Account> repository;

    public BankManager(IRepository<Account> repository)
    {
        this.repository = repository;
    }

    public IBankAccount? GetById(int id)
    {
        return repository.GetById(id);
    }

    public IEnumerable<IBankAccount> GetAll()
    {
        return repository.GetAll();
    }

    public IEnumerable<IBankAccount> SortByBalance()
    {
        return GetAll().OrderBy(account => account.Balance).ToArray();
    }

    public IEnumerable<IBankAccount> FilterByMinimumBalance(decimal minimum)
    {
        return GetAll().Where(account => account.Balance >= minimum).ToArray();
    }

    public void Update(IBankAccount account)
    {
        if (account is not Account model)
        {
            throw new ArgumentException("Непідтримуваний тип рахунку.");
        }
        repository.Update(model);
    }

    public decimal GetTotalDebt()
    {
        return GetAll().Where(account => account.Balance < 0m).Sum(account => -account.Balance);
    }
}

