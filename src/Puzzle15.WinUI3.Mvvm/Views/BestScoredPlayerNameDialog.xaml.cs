using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Puzzle15.Common.DomainModel;

namespace Puzzle15.WinUI3.Mvvm.Views;

public sealed partial class BestScoredPlayerNameDialog : ContentDialog
{
    public string PlayerName => textBoxPlayerName.Text.Trim();

    public BestScoredPlayerNameDialog()
    {
        InitializeComponent();
        textBoxPlayerName.MaxLength = Score.MaxNameLength;
    }

    // Аналог FocusManager.FocusedElement из WPF: сразу ставим курсор в поле ввода имени
    private void ContentDialog_Opened(ContentDialog sender, ContentDialogOpenedEventArgs args) =>
        textBoxPlayerName.Focus(FocusState.Programmatic);

    private void textBoxPlayerName_TextChanged(object sender, TextChangedEventArgs e) =>
        IsPrimaryButtonEnabled = !string.IsNullOrEmpty(PlayerName);
}
