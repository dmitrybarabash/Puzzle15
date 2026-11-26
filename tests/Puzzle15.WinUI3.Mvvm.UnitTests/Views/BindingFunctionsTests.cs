using Microsoft.UI.Xaml;
using NUnit.Framework;
using Puzzle15.WinUI3.Mvvm.Views;

namespace Puzzle15.WinUI3.Mvvm.UnitTests.Views;

// Функции для x:Bind — обычные статические методы, поэтому их можно проверить без запуска WinUI 3
[TestFixture]
public class BindingFunctionsTests
{
    [TestCase(true, ExpectedResult = Visibility.Collapsed)]
    [TestCase(false, ExpectedResult = Visibility.Visible)]
    public Visibility CollapsedIf_ShouldHideElement_WhenValueIsTrue(bool value)
    {
        return BindingFunctions.CollapsedIf(value);
    }

    [Test]
    public void OpacityIfEnabled_ShouldDimText_WhenNotEnabled()
    {
        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(BindingFunctions.OpacityIfEnabled(true), Is.EqualTo(1.0));
            Assert.That(BindingFunctions.OpacityIfEnabled(false), Is.GreaterThan(0.0).And.LessThan(1.0));
        }
    }

    [TestCase(1, ExpectedResult = "1.")]
    [TestCase(10, ExpectedResult = "10.")]
    public string FormatPlace_ShouldAddDot_WhenPlaceGiven(int place)
    {
        return BindingFunctions.FormatPlace(place);
    }
}
