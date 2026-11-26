using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using Puzzle15.Common;
using Puzzle15.Common.DomainModel;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.ViewModels;

public class BestScoresViewModel : ObservableObject
{
    private BestScoresViewModel(IReadOnlyList<BestScoreRowViewModel> rows)
    {
        Rows = rows;
    }


    //
    // В WPF всё это делал конструктор. Но если файл рекордов не прочитался, ViewModel предупреждает игрока,
    // а в WinUI 3 диалог показывается только асинхронно. Конструктор не может ждать (await),
    // поэтому ViewModel создается этим асинхронным фабричным методом.
    //
    public static async Task<BestScoresViewModel> CreateAsync(IPuzzleDomainModel model, IDialogService dialogService)
    {
        // Загружаем лучшие результаты из файла. Если файл не прочитался, в памяти осталась прежняя таблица:
        // она может быть устаревшей или содержать несохранённый результат, поэтому её не показываем.
        int loadedCount = 0;
        if (model.TryLoadBestScores())
            loadedCount = model.BestScores.Count;
        else
            await dialogService.ShowWarningAsync(Utils.GetLoadBestScoresErrorMessage(model.BestScoresStorage.FileName));

        // Диалог всегда показывает BestScores.MaxCount строк, свободные места занимает заглушка с нулевым результатом
        var rows = new List<BestScoreRowViewModel>();
        for (int i = 0; i < BestScores.MaxCount; i++)
        {
            Score score = i < loadedCount ? model.BestScores[i] : new Score { Name = "<best player>" };
            rows.Add(new BestScoreRowViewModel(
                i + 1, score.Name, Utils.FormatMoves(score.Moves), Utils.FormatElapsedTime(score.Timer)));
        }
        return new BestScoresViewModel(rows);
    }


    #region Binding properties (свойства привязки)

    //
    // Свойство привязки строк таблицы рекордов
    //
    public IReadOnlyList<BestScoreRowViewModel> Rows { get; }

    #endregion
}
