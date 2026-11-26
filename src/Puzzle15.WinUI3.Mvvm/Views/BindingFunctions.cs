using Microsoft.UI.Xaml;

namespace Puzzle15.WinUI3.Mvvm.Views;

//
// Функции для привязок x:Bind.
//
// В WPF такие простые преобразования делались прямо в XAML: видимость — через DataTrigger, текст — через
// StringFormat, а TextBlock серел сам при IsEnabled="False". В WinUI 3 ничего этого нет, зато x:Bind
// умеет вызывать функции. Если аргумент функции привязан в режиме OneWay, x:Bind вызывает ее заново
// при каждом изменении аргумента.
//
public static class BindingFunctions
{
    // Аналог DataTrigger из WPF, который прятал кнопку пустой клетки.
    // В WinUI 3 нет Visibility.Hidden, только Collapsed, но место кнопки в сетке от этого не пропадает:
    // ячейку занимает контейнер элемента ItemsControl, а он сам остается видимым.
    public static Visibility CollapsedIf(bool value) =>
        value ? Visibility.Collapsed : Visibility.Visible;

    // Аналог IsEnabled у TextBlock в WPF: в WinUI 3 TextBlock — не Control, у него нет IsEnabled,
    // поэтому «недоступный» текст делаем полупрозрачным
    public static double OpacityIfEnabled(bool isEnabled) =>
        isEnabled ? 1.0 : 0.4;

    // Аналог StringFormat={}{0}. из WPF для номера места в таблице рекордов
    public static string FormatPlace(int place) =>
        $"{place}.";
}
