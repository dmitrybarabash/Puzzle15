using System.Threading.Tasks;
using Puzzle15.Common.DomainModel;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;

// Диалоги с игроком, которые нужны ViewModel. Сама ViewModel не знает ни об окнах, ни о ContentDialog,
// поэтому показывает диалоги через этот интерфейс, а в тестах его заменяет заглушка.
//
// В отличие от WPF, все методы асинхронные: ContentDialog в WinUI 3 показывается только через ShowAsync.
// Задача каждого метода завершается, когда игрок закрыл диалог.
public interface IDialogService
{
    // Сообщает игроку о победе и показывает результат партии
    Task ShowWinMessageAsync(Score score);

    // Спрашивает имя игрока для таблицы рекордов. Возвращает null, если игрок отказался.
    Task<string> AskPlayerNameAsync();

    // Предупреждает игрока о проблеме (например, с файлом рекордов)
    Task ShowWarningAsync(string message);
}
