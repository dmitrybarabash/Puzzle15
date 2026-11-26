using System;
using System.Threading.Tasks;

namespace Puzzle15.Common.DomainModel;

public interface IPuzzleDomainModel
{
    IPuzzle Puzzle { get; }
    IBestScores BestScores { get; }
    IBestScoresStorage BestScoresStorage { get; }

    // Делает ход на клетку (y, x), если она рядом с пустой. Возвращает false, если ход невозможен.
    // Присваивает finishedGameScore её результат, если ход закончил партию, и null, если нет.
    bool TryMove(uint y, uint x, out Score finishedGameScore);

    // Перечитывает таблицу рекордов из файла. Возвращает false, если файл прочитать не удалось.
    bool TryLoadBestScores();

    // Добавляет результат партии в таблицу рекордов, если он туда попадает.
    // askPlayerName спрашивает имя игрока и возвращает null, если игрок отказался.
    AddBestScoreResult AddBestScore(Score score, Func<string> askPlayerName);

    // То же, что AddBestScore, но имя игрока спрашивается асинхронно. Нужно представлениям, которые
    // умеют показывать диалог только асинхронно (например, ContentDialog в WinUI 3).
    Task<AddBestScoreResult> AddBestScoreAsync(Score score, Func<Task<string>> askPlayerNameAsync);
}
