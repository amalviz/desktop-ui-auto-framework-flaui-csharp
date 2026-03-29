using AutoDesktopUi.Utilities;

namespace AutoDesktopUi.Applications.Calculator.Tests;

[TestFixture]
public sealed class CalculatorSmokeTests : CalculatorUiTestBase
{
    [Test]
    public void Addition_7_plus_8_equals_15()
    {
        Calculator.ClickClear();
        Calculator.ClickDigit(7);
        Calculator.ClickAdd();
        Calculator.ClickDigit(8);
        Calculator.ClickEquals();

        var display = Calculator.GetDisplayText();
        Assert.That(DisplayTextNormalizer.StripGroupingAndSpaces(display), Is.EqualTo("15"));
    }

    [Test]
    public void Subtraction_10_minus_3_equals_7()
    {
        Calculator.ClickClear();
        Calculator.ClickDigit(1);
        Calculator.ClickDigit(0);
        Calculator.ClickSubtract();
        Calculator.ClickDigit(3);
        Calculator.ClickEquals();

        var display = Calculator.GetDisplayText();
        Assert.That(DisplayTextNormalizer.StripGroupingAndSpaces(display), Is.EqualTo("7"));
    }
}
