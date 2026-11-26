using System.Threading.Tasks;
using System.Windows.Input;

namespace Puzzle15.WinUI3.Mvvm.Commands;

// Команда, выполнение которой можно дождаться. Кнопка вызывает ICommand.Execute и не ждет завершения,
// а тестам и коду, которому важен момент окончания команды, нужен ExecuteAsync.
public interface IAsyncCommand : ICommand
{
    Task ExecuteAsync(object parameter);
}
