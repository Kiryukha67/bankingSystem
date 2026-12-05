using BankingSystem.Repositories;

namespace BankingSystem;

internal static class ProgramAsync
{
    public static async Task RunAsync(string configPath)
    {
        IRepository<Account> repository = ProgramLabs.CreateRepository(configPath);
        Console.WriteLine("=== ЛР №5: АСИНХРОННИЙ CRUD ===");
        Console.WriteLine($"Сховище: {repository.GetType().Name}");
        Account temporary = new DebitAccount("Асинхронний рахунок", 100m, 5m, 0m, 100m);
        await repository.AddAsync(temporary);
        Account? found = await repository.GetByIdAsync(temporary.Id);
        Console.WriteLine($"AddAsync / GetByIdAsync: {found?.Name}");
        temporary.Name = "Оновлений асинхронний рахунок";
        await repository.UpdateAsync(temporary);
        Console.WriteLine($"UpdateAsync: {(await repository.GetByIdAsync(temporary.Id))?.Name}");
        Console.WriteLine($"GetAllAsync: {(await repository.GetAllAsync()).Count()} рахунків");
        await repository.RemoveAsync(temporary.Id);
        Console.WriteLine($"RemoveAsync: видалено = {await repository.GetByIdAsync(temporary.Id) is null}");
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        try
        {
            await repository.AddAsync(temporary, cancellation.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Операцію скасовано через CancellationToken; рахунок не додано.");
        }
    }
}


