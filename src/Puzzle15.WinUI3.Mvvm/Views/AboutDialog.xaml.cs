using Microsoft.UI.Xaml.Controls;

namespace Puzzle15.WinUI3.Mvvm.Views;

public sealed partial class AboutDialog : ContentDialog
{
    public AboutDialog()
    {
        InitializeComponent();
        textBlockProductName.Text = $"Пятнашки {typeof(AboutDialog).Assembly.GetName().Version.ToString(2)}";
    }
}
