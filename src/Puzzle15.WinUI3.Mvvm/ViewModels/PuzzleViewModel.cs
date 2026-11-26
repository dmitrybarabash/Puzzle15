using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using Puzzle15.Common;
using Puzzle15.Common.DomainModel;
using Puzzle15.WinUI3.Mvvm.Commands;
using Puzzle15.WinUI3.Mvvm.Services;

namespace Puzzle15.WinUI3.Mvvm.ViewModels;

public class PuzzleViewModel : BaseViewModel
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

        // Команды создаем сразу, а не лениво, как в WPF: команду хода клетки получают при создании
        _newGameCommand = new DelegateCommand(ExecuteNewGameCommand);
        _moveCommand = new AsyncDelegateCommand(ExecuteMoveCommandAsync, _ => IsGameStarted);

        // UniformGrid в представлении раскладывает кнопки по строкам, поэтому и клетки добавляем по строкам
        var cells = new List<CellViewModel>();
        for (uint y = 0; y < Model.Puzzle.FieldSideSize; y++)
            for (uint x = 0; x < Model.Puzzle.FieldSideSize; x++)
                cells.Add(new CellViewModel(Model.Puzzle, y, x, MoveCommand));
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
    // Свойство привязки «доступности» текста таймера и счетчика ходов, от него же зависит доступность MoveCommand
    //
    private bool _isGameStarted = false;
    public bool IsGameStarted
    {
        get => _isGameStarted;
        set
        {
            if (_isGameStarted != value)
            {
                _isGameStarted = value;
                OnPropertyChanged(nameof(IsGameStarted));
                _moveCommand.RaiseCanExecuteChanged();
            }
        }
    }

    //
    // Свойство привязки текста таймера
    //
    private string _gameTimerText;
    public string GameTimerText
    {
        get => _gameTimerText;
        set
        {
            if (_gameTimerText != value)
            {
                _gameTimerText = value;
                OnPropertyChanged(nameof(GameTimerText));
            }
        }
    }

    //
    // Свойство привязки счетчика количества ходов
    //
    private string _gameMovesText;
    public string GameMovesText
    {
        get => _gameMovesText;
        set
        {
            if (_gameMovesText != value)
            {
                _gameMovesText = value;
                OnPropertyChanged(nameof(GameMovesText));
            }
        }
    }

    #endregion


    #region Commands & its bindings (команды и их привязки)

    //
    // NewGameCommand
    //

    private readonly DelegateCommand _newGameCommand;
    public ICommand NewGameCommand => _newGameCommand;

    // execute-привязка команды NewGameCommand (начинаем новую игру)
    private void ExecuteNewGameCommand(object parameter)
    {
        Model.Puzzle.Start();
        IsGameStarted = true;
        UpdateCellButtons();
        ResetGameLabels();
        StartGameTimer();
    }


    //
    // MoveCommand
    //

    private readonly AsyncDelegateCommand _moveCommand;
    public IAsyncCommand MoveCommand => _moveCommand;

    // execute-привязка команды MoveCommand (делаем ход), параметр команды — модель нажатой клетки.
    // Команда асинхронная, потому что после победного хода показывает игроку диалоги и ждет, пока он их закроет.
    private async Task ExecuteMoveCommandAsync(object parameter)
    {
        var cell = (CellViewModel)parameter;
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
