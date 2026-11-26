using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Puzzle15.Common;
using Puzzle15.Common.DomainModel;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.Services;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.ViewModels;

//
// ObservableObject из CommunityToolkit.Mvvm заменяет BaseViewModel, а генератор кода тулкита по атрибутам
// [ObservableProperty] и [RelayCommand] сам пишет свойства привязки и команды, которые в Puzzle15.WinUI3.Mvvm
// написаны вручную. Поэтому класс объявлен как partial: вторую его часть генератор создает при компиляции.
//
public partial class PuzzleViewModel : ObservableObject
{
    // Экземпляр модели нашего приложения
    private IPuzzleDomainModel Model { get; }

    // Сервис, через который ViewModel просит представление показать игроку сообщение или задать вопрос
    private IDialogService DialogService { get; }

    // Игровой таймер
    private IUITimer GameTimer { get; }


    public PuzzleViewModel(IPuzzleDomainModel model, IDialogService dialogService, IUITimer gameTimer)
    {
        Model = model;
        DialogService = dialogService;

        // Настраиваем игровой таймер. Его тики не совпадают со сменой секунд игрового времени,
        // поэтому при интервале в 1 с таймер иногда перескакивал бы через секунду, а при 200 мс — нет.
        GameTimer = gameTimer;
        GameTimer.Interval = TimeSpan.FromMilliseconds(200);
        GameTimer.Tick += (s, e) => GameTimerText = Utils.FormatElapsedTime(Model.Puzzle.ElapsedTime);

        // UniformGrid в представлении раскладывает кнопки по строкам, поэтому и клетки добавляем по строкам
        var cells = new List<CellViewModel>();
        for (uint y = 0; y < Model.Puzzle.FieldSideSize; y++)
            for (uint x = 0; x < Model.Puzzle.FieldSideSize; x++)
                cells.Add(new CellViewModel(Model.Puzzle, y, x));
        Cells = cells;

        // Устанавливаем дефолтное содержимое и состояние контролов главного окна
        Model.Puzzle.Init();
        IsGameStarted = false;
        ResetGameLabels();
    }


    #region Private methods (приватные методы)

    private void UpdateCellButtons()
    {
        foreach (CellViewModel cell in Cells)
            cell.Refresh();
    }

    private void ResetGameLabels()
    {
        GameTimerText = Utils.FormatElapsedTime(TimeSpan.Zero);
        GameMovesText = "0";
    }

    private void StartGameTimer() =>
        GameTimer.Start();

    private void StopGameTimer() =>
        GameTimer.Stop();

    #endregion


    #region Binding properties (свойства привязки)

    //
    // Свойство привязки клеток поля для кнопок самих Пятнашек
    //
    public IReadOnlyList<CellViewModel> Cells { get; }

    //
    // Свойства привязки с атрибутом [ObservableProperty]: get и set с проверкой, изменилось ли значение,
    // и вызовом OnPropertyChanged генератор пишет сам. Свойство должно быть partial: его объявление — здесь,
    // а реализация — в сгенерированной части класса.
    //

    // Свойство привязки «доступности» текста таймера и счетчика ходов, от него же зависит доступность MoveCommand.
    // [NotifyCanExecuteChangedFor] заменяет ручной вызов RaiseCanExecuteChanged: при изменении свойства
    // команда сама сообщает кнопкам, что ее доступность могла измениться.
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(MoveCommand))]
    public partial bool IsGameStarted { get; set; }

    // Свойство привязки текста таймера
    [ObservableProperty]
    public partial string GameTimerText { get; set; }

    // Свойство привязки счетчика количества ходов
    [ObservableProperty]
    public partial string GameMovesText { get; set; }

    #endregion


    #region Commands (команды)

    //
    // Атрибут [RelayCommand] превращает метод в команду: свойство команды и ее объект создает генератор.
    // Имя команды — имя метода (без суффикса Async) плюс Command.
    //

    // NewGameCommand типа RelayCommand (начинаем новую игру)
    [RelayCommand]
    private void NewGame()
    {
        Model.Puzzle.Start();
        IsGameStarted = true;
        UpdateCellButtons();
        ResetGameLabels();
        StartGameTimer();
    }

    // MoveCommand типа AsyncRelayCommand<CellViewModel> (делаем ход). В отличие от самописной команды,
    // параметр типизирован, это модель нажатой клетки, и приводить его к нужному типу не надо.
    // Команда асинхронная, потому что после победного хода показывает игроку диалоги и ждет, пока он их закроет.
    // Доступна команда, пока идет игра (CanExecute), и при этом не выполняется: пока не закончилось
    // предыдущее выполнение, AsyncRelayCommand по умолчанию не дает запустить себя снова.
    [RelayCommand(CanExecute = nameof(IsGameStarted))]
    private async Task MoveAsync(CellViewModel cell)
    {
        if (Model.TryMove(cell.Y, cell.X, out Score finishedGameScore))
        {
            UpdateCellButtons();
            GameMovesText = Model.Puzzle.MovesCounter.ToString();

            if (finishedGameScore is not null)
            {
                StopGameTimer();
                GameTimerText = Utils.FormatElapsedTime(finishedGameScore.Timer);

                await DialogService.ShowWinMessageAsync(finishedGameScore);
                AddBestScoreResult result = await Model.AddBestScoreAsync(
                    finishedGameScore,
                    DialogService.AskPlayerNameAsync);
                string errorMessage = Utils.GetAddBestScoreErrorMessage(result, Model.BestScoresStorage.FileName);
                if (errorMessage is not null)
                    await DialogService.ShowWarningAsync(errorMessage);

                Model.Puzzle.Init();
                IsGameStarted = false;
                UpdateCellButtons();
                ResetGameLabels();
            }
        }
    }

    #endregion
}
