using System.Collections.Generic;
using System.Threading.Tasks;
using Puzzle15.Common.DomainModel;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.UnitTests.Fakes;

// Вместо диалогов запоминает, какие диалоги ViewModel показала бы игроку.
// По умолчанию игрок «закрывает» каждый диалог сразу, т. е. задачи методов уже завершены.
public class FakeDialogService : IDialogService
{
    // Имя, которое «введет» игрок, или null, если он откажется
    public string PlayerName { get; set; }

    // Задача, которая завершится, когда игрок закроет сообщение о победе.
    // Тест может подменить ее незавершенной, чтобы проверить, что ViewModel ждет игрока.
    public Task WinMessageClosed { get; set; } = Task.CompletedTask;

    // Результат из сообщения о победе или null, если сообщения не было
    public Score WinMessageScore { get; private set; }

    public int AskPlayerNameCount { get; private set; }

    public List<string> Warnings { get; } = [];

    #region IDialogService implementation

    // Запоминаем копию, потому что потом модель впишет в этот же результат имя игрока
    public Task ShowWinMessageAsync(Score score)
    {
        WinMessageScore = new Score { Name = score.Name, Moves = score.Moves, Timer = score.Timer };
        return WinMessageClosed;
    }

    public Task<string> AskPlayerNameAsync()
    {
        AskPlayerNameCount++;
        return Task.FromResult(PlayerName);
    }

    public Task ShowWarningAsync(string message)
    {
        Warnings.Add(message);
        return Task.CompletedTask;
    }

    #endregion
}
