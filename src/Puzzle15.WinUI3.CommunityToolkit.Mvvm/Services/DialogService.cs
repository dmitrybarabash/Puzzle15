using System;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Puzzle15.Common;
using Puzzle15.Common.DomainModel;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.Views;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;

public class DialogService : IDialogService
{
    // Окно, поверх содержимого которого показываются диалоги
    private Window Owner { get; }


    // ContentDialog — не отдельное окно, а слой поверх содержимого окна. Поэтому диалогу нужен XamlRoot
    // окна-владельца, а появляется он только после того, как окно показано. Сервис берет его в момент показа
    // диалога, поэтому сервис можно создать раньше, чем окно будет показано.
    public DialogService(Window owner)
    {
        Owner = owner;
    }


    #region IDialogService implementation

    public Task ShowWinMessageAsync(Score score) =>
        ShowMessageAsync("Молодец!", Utils.GetWinMessage(score));

    public async Task<string> AskPlayerNameAsync()
    {
        var bestScoredPlayerNameDialog = new BestScoredPlayerNameDialog { XamlRoot = Owner.Content.XamlRoot };
        return await bestScoredPlayerNameDialog.ShowAsync() == ContentDialogResult.Primary
            ? bestScoredPlayerNameDialog.PlayerName
            : null;
    }

    public Task ShowWarningAsync(string message) =>
        ShowMessageAsync("Пятнашки", message);

    #endregion


    // Аналог MessageBox.Show из WPF: в WinUI 3 нет MessageBox, поэтому сообщение показывает ContentDialog
    private async Task ShowMessageAsync(string title, string message)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = Owner.Content.XamlRoot,
            // Созданный в коде ContentDialog сам не получает стиль WinUI 3, поэтому задаем его явно
            Style = (Style)Application.Current.Resources["DefaultContentDialogStyle"],
            Title = title,
            Content = new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap },
            CloseButtonText = "OK",
            DefaultButton = ContentDialogButton.Close
        };
        await dialog.ShowAsync();
    }
}
