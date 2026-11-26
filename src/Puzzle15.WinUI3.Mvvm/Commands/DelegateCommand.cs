using System;
using System.Windows.Input;

namespace Puzzle15.WinUI3.Mvvm.Commands;

//
// Тот же DelegateCommand, что и в WPF. Интерфейс System.Windows.Input.ICommand здесь — не WPF-шный:
// он есть в самом .NET, а C#/WinRT показывает его WinUI как Microsoft.UI.Xaml.Input.ICommand,
// поэтому такую команду можно привязать к Command у кнопки WinUI.
//
// В отличие от WPF, в WinUI нет CommandManager, который сам периодически опрашивает CanExecute.
// Поэтому об изменении CanExecute команда всегда сообщает сама, через RaiseCanExecuteChanged.
//
public class DelegateCommand : ICommand
{
    private readonly Action<object> _execute;
    private readonly Predicate<object> _canExecute;


    public DelegateCommand(Action<object> execute, Predicate<object> canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }


    #region ICommand implementation

    public void Execute(object parameter) =>
        _execute(parameter);

    public bool CanExecute(object parameter) =>
        _canExecute?.Invoke(parameter) ?? true;

    public event EventHandler CanExecuteChanged;

    #endregion


    public void RaiseCanExecuteChanged() =>
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
