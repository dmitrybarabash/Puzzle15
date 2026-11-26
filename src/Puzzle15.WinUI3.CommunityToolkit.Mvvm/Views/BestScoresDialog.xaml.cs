using Microsoft.UI.Xaml.Controls;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.ViewModels;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.Views;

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
