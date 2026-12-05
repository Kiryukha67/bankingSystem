using System.Globalization;
using System.Windows.Data;

namespace BankingSystem.Wpf.Infrastructure;

public class AccountTypeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            DebitAccount => "Дебетовий",
            CreditAccount => "Кредитний",
            DepositAccount => "Депозит",
            _ => ""
        };
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
}
