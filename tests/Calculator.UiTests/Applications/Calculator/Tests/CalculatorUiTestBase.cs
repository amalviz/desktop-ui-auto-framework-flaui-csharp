using AutoDesktopUi.Applications.Calculator.Pages;
using AutoDesktopUi.Framework.Abstractions;
using AutoDesktopUi.Framework.Core;
using AutoDesktopUi.Framework.Drivers.Calculator;

namespace AutoDesktopUi.Applications.Calculator.Tests;

/// <summary>
/// Base fixture for Calculator UI tests: wires <see cref="CalculatorApplicationDriver"/> and <see cref="CalculatorMainPage"/>.
/// </summary>
public abstract class CalculatorUiTestBase : UiTestFixtureBase
{
    protected CalculatorMainPage Calculator { get; private set; } = null!;

    [SetUp]
    public void SetUpCalculatorPage()
    {
        Calculator = new CalculatorMainPage(Session!.MainWindow);
    }

    protected override IUiSession CreateSession() => new CalculatorApplicationDriver();
}
