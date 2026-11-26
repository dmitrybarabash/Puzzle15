using System;
using NUnit.Framework;
using Puzzle15.WinUI3.Mvvm.Commands;

namespace Puzzle15.WinUI3.Mvvm.UnitTests.Commands;

[TestFixture]
public class DelegateCommandTests
{
    [Test]
    public void Execute_ShouldCallActionWithParameter_WhenExecuted()
    {
        // Arrange
        object actualParameter = null;
        var command = new DelegateCommand(p => actualParameter = p);
        var parameter = new object();

        // Act
        command.Execute(parameter);

        // Assert
        Assert.That(actualParameter, Is.SameAs(parameter));
    }

    [Test]
    public void CanExecute_ShouldReturnTrue_WhenNoPredicateGiven()
    {
        // Arrange
        var command = new DelegateCommand(_ => { });

        // Act & Assert
        Assert.That(command.CanExecute(null), Is.True);
    }

    [TestCase(true)]
    [TestCase(false)]
    public void CanExecute_ShouldReturnPredicateResult_WhenPredicateGiven(bool canExecute)
    {
        // Arrange
        var command = new DelegateCommand(_ => { }, _ => canExecute);

        // Act & Assert
        Assert.That(command.CanExecute(null), Is.EqualTo(canExecute));
    }

    [Test]
    public void RaiseCanExecuteChanged_ShouldRaiseCanExecuteChanged_WhenCalled()
    {
        // Arrange
        var command = new DelegateCommand(_ => { });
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
        var exception = Assert.Throws<ArgumentNullException>(() => new DelegateCommand(null));
        Assert.That(exception.ParamName, Is.EqualTo("execute"));
    }
}
