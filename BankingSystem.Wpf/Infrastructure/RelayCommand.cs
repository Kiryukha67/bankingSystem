using System.Windows.Input;

namespace BankingSystem.Wpf.Infrastructure;

public class RelayCommand : ICommand
{
    private readonly Action execute;
    private readonly Func<bool>? canExecute;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        this.execute = execute;
        this.canExecute = canExecute;
    }

    // Якщо перевірки немає, кнопка доступна завжди.
    public bool CanExecute(object? parameter)
    {
        if (canExecute == null)
        {
            return true;
        }
        return canExecute();
    }

    public void Execute(object? parameter)
    {
        execute();
    }
    public event EventHandler? CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }
}
