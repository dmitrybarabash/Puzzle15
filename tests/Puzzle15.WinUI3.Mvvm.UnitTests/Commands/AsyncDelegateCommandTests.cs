using System;
using System.Threading.Tasks;
using NUnit.Framework;
using Puzzle15.WinUI3.Mvvm.Commands;

namespace Puzzle15.WinUI3.Mvvm.UnitTests.Commands;

[TestFixture]
public class AsyncDelegateCommandTests
{
    [Test]
    public async Task ExecuteAsync_ShouldCompleteOnlyAfterActionCompletes_WhenActionIsAsynchronous()
    {
        // Arrange
        var actionCompleted = new TaskCompletionSource();
        object actualParameter = null;
        var command = new AsyncDelegateCommand(p => { actualParameter = p; return actionCompleted.Task; });
        var parameter = new object();

        // Act
        Task executeTask = command.ExecuteAsync(parameter);
        bool isCompletedBeforeAction = executeTask.IsCompleted;
        actionCompleted.SetResult();
        await executeTask;

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(isCompletedBeforeAction, Is.False);
            Assert.That(actualParameter, Is.SameAs(parameter));
        }
    }

    [Test]
    public void Execute_ShouldStartActionWithParameter_WhenCalledThroughICommand()
    {
        // Arrange
        // Так команду вызывает кнопка: через ICommand.Execute, не дожидаясь ее завершения
        object actualParameter = null;
        var command = new AsyncDelegateCommand(p => { actualParameter = p; return Task.CompletedTask; });
        var parameter = new object();

        // Act
        command.Execute(parameter);

        // Assert
        Assert.That(actualParameter, Is.SameAs(parameter));
    }

    [Test]
    public async Task ExecuteAsync_ShouldPassActionException_WhenActionFails()
    {
        // Arrange
        var command = new AsyncDelegateCommand(_ => Task.FromException(new InvalidOperationException()));

        // Act & Assert
        await Assert.ThatAsync(() => command.ExecuteAsync(null), Throws.InvalidOperationException);
    }

    [Test]
    public void CanExecute_ShouldReturnTrue_WhenNoPredicateGiven()
    {
        // Arrange
        var command = new AsyncDelegateCommand(_ => Task.CompletedTask);

        // Act & Assert
        Assert.That(command.CanExecute(null), Is.True);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void CanExecute_ShouldReturnPredicateResult_WhenPredicateGiven(bool canExecute)
    {
        // Arrange
        var command = new AsyncDelegateCommand(_ => Task.CompletedTask, _ => canExecute);

        // Act & Assert
        Assert.That(command.CanExecute(null), Is.EqualTo(canExecute));
    }

    [Test]
    public void RaiseCanExecuteChanged_ShouldRaiseCanExecuteChanged_WhenCalled()
    {
        // Arrange
        var command = new AsyncDelegateCommand(_ => Task.CompletedTask);
        object sender = null;
        command.CanExecuteChanged += (s, e) => sender = s;

        // Act
        command.RaiseCanExecuteChanged();

        // Assert
        Assert.That(sender, Is.SameAs(command));
    }

    [Test]
    public void Constructor_ShouldThrowArgumentNullException_WhenExecuteIsNull()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() => new AsyncDelegateCommand(null));
        Assert.That(exception.ParamName, Is.EqualTo("execute"));
    }
}
