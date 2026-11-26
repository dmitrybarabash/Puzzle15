using System;
using System.Threading.Tasks;

namespace Puzzle15.WinUI3.Mvvm.Commands;

//
// Асинхронный вариант DelegateCommand. Нужен потому, что в WinUI 3 диалоги (ContentDialog) показываются
// только асинхронно: синхронно дождаться ответа игрока, как через ShowDialog в WPF, здесь нельзя.
//
public class AsyncDelegateCommand : IAsyncCommand
{
    private readonly Func<object, Task> _execute;
    private readonly Predicate<object> _canExecute;


    public AsyncDelegateCommand(Func<object, Task> execute, Predicate<object> canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }


    #region IAsyncCommand implementation

    public Task ExecuteAsync(object parameter) =>
        _execute(parameter);

    #endregion


    #region ICommand implementation

    // ICommand.Execute ничего не возвращает, поэтому здесь async void. Исключение из команды при этом
    // не теряется: await пробрасывает его в поток UI, как если бы команда была синхронной.
    public async void Execute(object parameter) =>
        await ExecuteAsync(parameter);

    public bool CanExecute(object parameter) =>
        _canExecute?.Invoke(parameter) ?? true;

    public event EventHandler CanExecuteChanged;

    #endregion


    public void RaiseCanExecuteChanged() =>
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
