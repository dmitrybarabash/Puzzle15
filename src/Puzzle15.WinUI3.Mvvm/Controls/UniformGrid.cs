using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace Puzzle15.WinUI3.Mvvm.Controls;

//
// В WinUI 3 нет UniformGrid из WPF, поэтому делаем свою упрощенную панель. Она делит доступное место
// на Rows × Columns одинаковых ячеек и раскладывает в них дочерние элементы по строкам: первый элемент
// попадает в левую верхнюю ячейку, следующий — правее и т. д. Элементы, которым ячеек не хватило, не видны.
//
// В отличие от WPF, количество строк и столбцов не вычисляется само, их надо задать явно.
//
public partial class UniformGrid : Panel
{
    public static readonly DependencyProperty RowsProperty = DependencyProperty.Register(
        nameof(Rows),
        typeof(int),
        typeof(UniformGrid),
        new PropertyMetadata(1, OnLayoutPropertyChanged));

    public static readonly DependencyProperty ColumnsProperty = DependencyProperty.Register(
        nameof(Columns),
        typeof(int),
        typeof(UniformGrid),
        new PropertyMetadata(1, OnLayoutPropertyChanged));


    public int Rows
    {
        get => (int)GetValue(RowsProperty);
        set => SetValue(RowsProperty, value);
    }

    public int Columns
    {
        get => (int)GetValue(ColumnsProperty);
        set => SetValue(ColumnsProperty, value);
    }

    // Меньше одной строки или столбца быть не может, иначе ячейки получились бы бесконечными
    private int ActualRows => Math.Max(Rows, 1);
    private int ActualColumns => Math.Max(Columns, 1);


    // Новое количество строк или столбцов меняет размеры ячеек, поэтому панель надо разложить заново
    private static void OnLayoutPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((UniformGrid)d).InvalidateMeasure();

    // Каждому элементу предлагаем размер одной ячейки, а для всей панели просим столько ячеек,
    // сколько нужно, чтобы в ячейку поместился самый большой элемент
    protected override Size MeasureOverride(Size availableSize)
    {
        var cellSize = new Size(availableSize.Width / ActualColumns, availableSize.Height / ActualRows);
        double maxChildWidth = 0;
        double maxChildHeight = 0;
        foreach (UIElement child in Children)
        {
            child.Measure(cellSize);
            maxChildWidth = Math.Max(maxChildWidth, child.DesiredSize.Width);
            maxChildHeight = Math.Max(maxChildHeight, child.DesiredSize.Height);
        }
        return new Size(maxChildWidth * ActualColumns, maxChildHeight * ActualRows);
    }

    // Делим всё выданное панели место на одинаковые ячейки
    protected override Size ArrangeOverride(Size finalSize)
    {
        double cellWidth = finalSize.Width / ActualColumns;
        double cellHeight = finalSize.Height / ActualRows;
        for (int i = 0; i < Children.Count; i++)
        {
            int row = i / ActualColumns;
            int column = i % ActualColumns;
            Children[i].Arrange(row < ActualRows
                ? new Rect(column * cellWidth, row * cellHeight, cellWidth, cellHeight)
                : new Rect(0, 0, 0, 0));
        }
        return finalSize;
    }
}
