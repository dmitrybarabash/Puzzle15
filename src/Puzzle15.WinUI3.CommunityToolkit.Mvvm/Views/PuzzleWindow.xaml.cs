using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.ViewModels;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.Views;

public sealed partial class PuzzleWindow : Window
{
    public PuzzleWindow()
    {
        InitializeComponent();

        // Окно больше, чем в WPF (525 × 399): контролы WinUI 3 крупнее, а диалоги ContentDialog,
        // в отличие от отдельных окон WPF, помещаются только внутри главного окна
        this.SetPuzzleIcon();
        this.SetSize(560, 500);
        this.SetMinSize(450, 350);
        this.CenterOnScreen();
    }

    // Источник привязок x:Bind в XAML окна. Задать его нужно до показа окна (Activate).
    public PuzzleViewModel ViewModel { get; set; }

    private void NewGameCommand_ExecuteRequested(XamlUICommand sender, ExecuteRequestedEventArgs args) =>
        ViewModel.NewGameCommand.Execute(null);

    private async void BestScoresCommand_ExecuteRequested(XamlUICommand sender, ExecuteRequestedEventArgs args)
    {
        // Модальных окон в WinUI 3 нет, поэтому таблицу рекордов показывает диалог поверх содержимого окна
        var bestScoresViewModel = await BestScoresViewModel.CreateAsync(
            ((App)Application.Current).Model,
            new DialogService(this));
        await new BestScoresDialog(bestScoresViewModel) { XamlRoot = Content.XamlRoot }.ShowAsync();
    }

    private async void AboutCommand_ExecuteRequested(XamlUICommand sender, ExecuteRequestedEventArgs args) =>
        await new AboutDialog { XamlRoot = Content.XamlRoot }.ShowAsync();

    private void ExitCommand_ExecuteRequested(XamlUICommand sender, ExecuteRequestedEventArgs args) =>
        Application.Current.Exit();
}
