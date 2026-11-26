using Microsoft.UI.Xaml.Controls;
using Puzzle15.WinUI3.Mvvm.ViewModels;

namespace Puzzle15.WinUI3.Mvvm.Views;

public sealed partial class BestScoresDialog : ContentDialog
{
    public BestScoresDialog(BestScoresViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
    }

    // Источник привязок x:Bind в XAML диалога
    public BestScoresViewModel ViewModel { get; }
}
