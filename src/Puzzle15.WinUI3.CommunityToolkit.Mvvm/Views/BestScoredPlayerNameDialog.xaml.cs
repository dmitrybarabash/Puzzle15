using Microsoft.UI.Xaml.Controls;
using Puzzle15.Common.DomainModel;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.Views;

public sealed partial class BestScoredPlayerNameDialog : ContentDialog
{
    public string PlayerName => textBoxPlayerName.Text.Trim();

    // Фокус и доступность кнопки "OK" задает XAML диалога, поэтому обработчиков событий здесь, в отличие
    // от Puzzle15.WinUI3.Mvvm, нет
    public BestScoredPlayerNameDialog()
    {
        InitializeComponent();
        textBoxPlayerName.MaxLength = Score.MaxNameLength;
    }
}
