using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using Puzzle15.Common.DomainModel;
using Puzzle15.TestUtilities;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.UnitTests.Fakes;
using Puzzle15.WinUI3.CommunityToolkit.Mvvm.ViewModels;

namespace Puzzle15.WinUI3.CommunityToolkit.Mvvm.UnitTests.ViewModels;

[TestFixture]
public class PuzzleViewModelTests
{
    private ManualTimeProvider _timeProvider;
    private FakeBestScoresStorage _bestScoresStorage;
    private FakeDialogService _dialogService;
    private FakeUITimer _gameTimer;
    private PuzzleDomainModel _model;
    private PuzzleViewModel _viewModel;

    [SetUp]
    public void SetUp()
    {
        _timeProvider = new ManualTimeProvider();
        // Путь к файлу попадает в текст предупреждений
        _bestScoresStorage = new FakeBestScoresStorage { FileName = @"C:\Program Files\Puzzle15\Puzzle.dat" };
        _dialogService = new FakeDialogService();
        _gameTimer = new FakeUITimer();
        _model = new PuzzleDomainModel(new Puzzle(_timeProvider, new Random(1)), new BestScores(), _bestScoresStorage);
        _viewModel = new PuzzleViewModel(_model, _dialogService, _gameTimer);
    }

    [Test]
    public void Cells_ShouldGoRowByRow_WhenViewModelIsCreated()
    {
        // Assert
        using (Assert.EnterMultipleScope())
        {
            // На собранном поле числа по строкам идут от 1 до 16, а пустая клетка стоит последней
            Assert.That(_viewModel.Cells.Select(c => c.Value), Is.EqualTo(Enumerable.Range(1, 16).Select(n => (uint)n)));
            Assert.That(_viewModel.Cells.Select(c => c.IsEmpty), Is.EqualTo(Enumerable.Repeat(false, 15).Append(true)));
        }
    }

    [Test]
    public void Constructor_ShouldResetGameLabelsAndDisableMoves_WhenViewModelIsCreated()
    {
        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_viewModel.IsGameStarted, Is.False);
            Assert.That(_viewModel.MoveCommand.CanExecute(GetCell(3, 2)), Is.False);
            Assert.That(_viewModel.GameTimerText, Is.EqualTo("00:00:00"));
            Assert.That(_viewModel.GameMovesText, Is.EqualTo("0"));
            Assert.That(_gameTimer.IsRunning, Is.False);
        }
    }

    [Test]
    public void Constructor_ShouldSetTimerIntervalShorterThanSecond_WhenViewModelIsCreated()
    {
        // Assert
        // Тики таймера не совпадают со сменой секунд игрового времени, и при интервале в 1 с
        // таймер иногда перескакивал бы через секунду
        Assert.That(_gameTimer.Interval, Is.GreaterThan(TimeSpan.Zero).And.LessThan(TimeSpan.FromSeconds(1)));
    }

    [Test]
    public void NewGameCommand_ShouldEnableMoves_WhenExecuted()
    {
        // Arrange
        int canExecuteChangedCount = 0;
        _viewModel.MoveCommand.CanExecuteChanged += (s, e) => canExecuteChangedCount++;

        // Act
        _viewModel.NewGameCommand.Execute(null);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_viewModel.IsGameStarted, Is.True);
            Assert.That(_viewModel.MoveCommand.CanExecute(GetCell(3, 2)), Is.True);
            // В WinUI 3 нет CommandManager, и кнопки клеток узнают, что команда стала доступна, только из этого события.
            // Его поднимает код, который генератор создает по атрибуту [NotifyCanExecuteChangedFor].
            Assert.That(canExecuteChangedCount, Is.EqualTo(1));
        }
    }

    [Test]
    public void NewGameCommand_ShouldNotifyAllCells_WhenExecuted()
    {
        // Arrange
        var changedProperties = new List<string>();
        foreach (CellViewModel cell in _viewModel.Cells)
            cell.PropertyChanged += (s, e) => changedProperties.Add(e.PropertyName);

        // Act
        _viewModel.NewGameCommand.Execute(null);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(changedProperties.Count(p => p == nameof(CellViewModel.Value)), Is.EqualTo(16));
            Assert.That(changedProperties.Count(p => p == nameof(CellViewModel.IsEmpty)), Is.EqualTo(16));
        }
    }

    [Test]
    public void NewGameCommand_ShouldStartGameTimer_WhenExecuted()
    {
        // Act
        _viewModel.NewGameCommand.Execute(null);

        // Assert
        Assert.That(_gameTimer.IsRunning, Is.True);
    }

    [Test]
    public void GameTimer_ShouldShowElapsedTime_WhenTicks()
    {
        // Arrange
        _viewModel.NewGameCommand.Execute(null);
        _timeProvider.Advance(TimeSpan.FromSeconds(90.7));
        var changedProperties = new List<string>();
        _viewModel.PropertyChanged += (s, e) => changedProperties.Add(e.PropertyName);

        // Act
        _gameTimer.RaiseTick();

        // Assert
        using (Assert.EnterMultipleScope())
        {
            // Доли секунды отбрасываются, поэтому таймер никогда не забегает вперед
            Assert.That(_viewModel.GameTimerText, Is.EqualTo("00:01:30"));
            Assert.That(changedProperties, Is.EqualTo([nameof(PuzzleViewModel.GameTimerText)]));
        }
    }

    [Test]
    public async Task MoveCommand_ShouldMoveCellAndCountMove_WhenCellIsMoveable()
    {
        // Arrange
        StartGameWithOneMoveLeft();
        CellViewModel clickedCell = GetCell(3, 1);
        var changedProperties = new List<string>();
        clickedCell.PropertyChanged += (s, e) => changedProperties.Add(e.PropertyName);

        // Act
        await _viewModel.MoveCommand.ExecuteAsync(clickedCell);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            // Число 14 переехало на место пустой клетки, а пустая клетка встала на место нажатой
            Assert.That(GetCell(3, 2).Value, Is.EqualTo(14U));
            Assert.That(clickedCell.IsEmpty, Is.True);
            // Массив, а не выражение коллекции [..]: анализатор C#/WinRT предупреждает о выражениях коллекций
            // с типом IEnumerable<T>, потому что для них не определен конкретный тип коллекции
            Assert.That(changedProperties, Is.EquivalentTo(new[] { nameof(CellViewModel.Value), nameof(CellViewModel.IsEmpty) }));
            Assert.That(_viewModel.GameMovesText, Is.EqualTo("1"));
            Assert.That(_dialogService.WinMessageScore, Is.Null);
        }
    }

    [Test]
    public async Task MoveCommand_ShouldNotCountMove_WhenCellIsNotMoveable()
    {
        // Arrange
        StartGameWithOneMoveLeft();

        // Act
        await _viewModel.MoveCommand.ExecuteAsync(GetCell(0, 0));

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(GetCell(0, 0).Value, Is.EqualTo(1U));
            Assert.That(_viewModel.GameMovesText, Is.EqualTo("0"));
        }
    }

    [Test]
    public async Task MoveCommand_ShouldShowWinMessageAndSaveBestScore_WhenMoveFinishesGame()
    {
        // Arrange
        StartGameWithOneMoveLeft();
        _timeProvider.Advance(TimeSpan.FromSeconds(90));
        _dialogService.PlayerName = "Player";

        // Act
        await _viewModel.MoveCommand.ExecuteAsync(GetCell(3, 3));

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_dialogService.WinMessageScore, Is.EqualTo(new Score { Moves = 1, Timer = TimeSpan.FromSeconds(90) }));
            Assert.That(_bestScoresStorage.Scores,
                Is.EqualTo([new Score { Name = "Player", Moves = 1, Timer = TimeSpan.FromSeconds(90) }]));
            Assert.That(_dialogService.Warnings, Is.Empty);
        }
    }

    [Test]
    public async Task MoveCommand_ShouldWaitForWinMessageToBeClosed_WhenMoveFinishesGame()
    {
        // Arrange
        // Пока игрок не закрыл сообщение о победе, задача диалога не завершена
        var winMessageClosed = new TaskCompletionSource();
        _dialogService.WinMessageClosed = winMessageClosed.Task;
        _dialogService.PlayerName = "Player";
        StartGameWithOneMoveLeft();
        _timeProvider.Advance(TimeSpan.FromSeconds(90));

        // Act
        Task moveTask = _viewModel.MoveCommand.ExecuteAsync(GetCell(3, 3));

        // Assert
        using (Assert.EnterMultipleScope())
        {
            // Пока сообщение на экране, игра не сброшена: видны итоговые время и ходы, а таймер стоит
            Assert.That(moveTask.IsCompleted, Is.False);
            Assert.That(_viewModel.GameTimerText, Is.EqualTo("00:01:30"));
            Assert.That(_viewModel.GameMovesText, Is.EqualTo("1"));
            Assert.That(_gameTimer.IsRunning, Is.False);
            // Имя игрока спрашивается только после того, как он закроет сообщение о победе
            Assert.That(_dialogService.AskPlayerNameCount, Is.Zero);
        }

        // Act
        winMessageClosed.SetResult();
        await moveTask;

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_dialogService.AskPlayerNameCount, Is.EqualTo(1));
            Assert.That(_viewModel.IsGameStarted, Is.False);
            Assert.That(_viewModel.GameTimerText, Is.EqualTo("00:00:00"));
        }
    }

    [Test]
    public async Task MoveCommand_ShouldBeDisabled_WhileWinMessageIsShown()
    {
        // Arrange
        var winMessageClosed = new TaskCompletionSource();
        _dialogService.WinMessageClosed = winMessageClosed.Task;
        StartGameWithOneMoveLeft();
        int canExecuteChangedCount = 0;
        _viewModel.MoveCommand.CanExecuteChanged += (s, e) => canExecuteChangedCount++;

        // Act
        Task moveTask = _viewModel.MoveCommand.ExecuteAsync(GetCell(3, 3));

        // Assert
        using (Assert.EnterMultipleScope())
        {
            // Игра формально еще идет, но AsyncRelayCommand по умолчанию не дает запустить себя снова,
            // пока не закончилось предыдущее выполнение, и сообщает об этом кнопкам
            Assert.That(_viewModel.IsGameStarted, Is.True);
            Assert.That(_viewModel.MoveCommand.IsRunning, Is.True);
            Assert.That(_viewModel.MoveCommand.CanExecute(GetCell(3, 2)), Is.False);
            Assert.That(canExecuteChangedCount, Is.Positive);
        }

        // Cleanup
        winMessageClosed.SetResult();
        await moveTask;
    }

    [Test]
    public async Task MoveCommand_ShouldNotSaveBestScore_WhenPlayerDeclinedToGiveName()
    {
        // Arrange
        StartGameWithOneMoveLeft();
        _dialogService.PlayerName = null;

        // Act
        await _viewModel.MoveCommand.ExecuteAsync(GetCell(3, 3));

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_dialogService.AskPlayerNameCount, Is.EqualTo(1));
            Assert.That(_bestScoresStorage.Scores, Is.Empty);
            // Отказ игрока — не ошибка, предупреждать не о чем
            Assert.That(_dialogService.Warnings, Is.Empty);
        }
    }

    [Test]
    public async Task MoveCommand_ShouldShowWarning_WhenBestScoreCannotBeSaved()
    {
        // Arrange
        // Так бывает, если игра установлена в Program Files: обычному пользователю писать туда нельзя
        _bestScoresStorage.SaveException = new UnauthorizedAccessException();
        StartGameWithOneMoveLeft();
        _dialogService.PlayerName = "Player";

        // Act
        await _viewModel.MoveCommand.ExecuteAsync(GetCell(3, 3));

        // Assert
        Assert.That(_dialogService.Warnings, Is.EqualTo(
        [
            "Не удалось сохранить таблицу рекордов, поэтому результат в неё не записан.\n\nФайл: C:\\Program Files\\Puzzle15\\Puzzle.dat"
        ]));
    }

    [Test]
    public async Task MoveCommand_ShouldShowWarningWithoutAskingName_WhenBestScoresCannotBeRead()
    {
        // Arrange
        // Так XmlSerializer сообщает об испорченном файле
        _bestScoresStorage.LoadException = new InvalidOperationException();
        StartGameWithOneMoveLeft();

        // Act
        await _viewModel.MoveCommand.ExecuteAsync(GetCell(3, 3));

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_dialogService.AskPlayerNameCount, Is.Zero);
            Assert.That(_dialogService.Warnings, Is.EqualTo(
            [
                "Не удалось прочитать таблицу рекордов, поэтому результат в неё не записан.\n\nФайл: C:\\Program Files\\Puzzle15\\Puzzle.dat"
            ]));
        }
    }

    [Test]
    public async Task MoveCommand_ShouldResetGame_WhenMoveFinishesGame()
    {
        // Arrange
        StartGameWithOneMoveLeft();
        _timeProvider.Advance(TimeSpan.FromSeconds(90));

        // Act
        await _viewModel.MoveCommand.ExecuteAsync(GetCell(3, 3));

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_viewModel.IsGameStarted, Is.False);
            Assert.That(_viewModel.MoveCommand.CanExecute(GetCell(3, 2)), Is.False);
            Assert.That(_viewModel.GameTimerText, Is.EqualTo("00:00:00"));
            Assert.That(_viewModel.GameMovesText, Is.EqualTo("0"));
            Assert.That(_model.Puzzle.MovesCounter, Is.Zero);
            Assert.That(_gameTimer.IsRunning, Is.False);
        }
    }

    private CellViewModel GetCell(uint y, uint x) =>
        _viewModel.Cells.Single(c => c.Y == y && c.X == x);

    // Начинает партию и раскладывает поле так, что до сборки остается один ход: пустая клетка стоит слева от 15
    private void StartGameWithOneMoveLeft()
    {
        _viewModel.NewGameCommand.Execute(null);
        _model.Puzzle.SetFieldWithEmptyCellAt(3, 2);
    }
}
