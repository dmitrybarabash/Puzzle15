using CommunityToolkit.Mvvm.ComponentModel;
using Puzzle15.Common.DomainModel;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.ViewModels;

// Одна клетка поля. Ее положение не меняется, а число на ней каждый раз берется из модели.
//
// ObservableObject из CommunityToolkit.Mvvm заменяет BaseViewModel: он реализует INotifyPropertyChanged.
// Свойства клетки вычисляются из модели, поэтому [ObservableProperty] здесь не нужен, а об их изменении
// клетка сообщает сама, через OnPropertyChanged.
//
// Команды хода у клетки, в отличие от Puzzle15.WinUI3.Mvvm, нет: как и в WPF, кнопка берет ее
// у ViewModel окна, только вместо RelativeSource AncestorType — через FrameworkElementExtensions.Ancestor.
public class CellViewModel : ObservableObject
{
    private IPuzzle Puzzle { get; }


    public CellViewModel(IPuzzle puzzle, uint y, uint x)
    {
        Puzzle = puzzle;
        Y = y;
        X = x;
    }


    public uint Y { get; }
    public uint X { get; }

    // Сообщает представлению, что число на клетке могло измениться
    public void Refresh()
    {
        OnPropertyChanged(nameof(Value));
        OnPropertyChanged(nameof(IsEmpty));
    }


    #region Binding properties (свойства привязки)

    // Свойство привязки содержимого кнопки
    public uint Value => Puzzle[Y, X];

    // Свойство привязки видимости кнопки: кнопку пустой клетки представление прячет
    public bool IsEmpty => Value == Puzzle.EmptyCellValue;

    #endregion
}
