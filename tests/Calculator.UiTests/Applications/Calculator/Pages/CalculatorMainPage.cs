using AutoDesktopUi.Framework.Core;
using AutoDesktopUi.Utilities;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;

namespace AutoDesktopUi.Applications.Calculator.Pages;

/// <summary>
/// Page object for the Windows Calculator app (English UI).
/// </summary>
public sealed class CalculatorMainPage : BasePage
{
    public CalculatorMainPage(Window rootWindow)
        : base(rootWindow)
    {
    }

    public void ClickDigit(int digit)
    {
        if (digit is < 0 or > 9)
            throw new ArgumentOutOfRangeException(nameof(digit));

        var names = digit switch
        {
            0 => new[] { "Zero", "0" },
            1 => new[] { "One", "1" },
            2 => new[] { "Two", "2" },
            3 => new[] { "Three", "3" },
            4 => new[] { "Four", "4" },
            5 => new[] { "Five", "5" },
            6 => new[] { "Six", "6" },
            7 => new[] { "Seven", "7" },
            8 => new[] { "Eight", "8" },
            _ => new[] { "Nine", "9" },
        };

        ClickButtonByNames(names);
    }

    public void ClickAdd() => ClickOperator("Plus", "Add");

    public void ClickSubtract() => ClickOperator("Minus", "Subtract");

    public void ClickMultiply() => ClickOperator("Multiply by", "Multiply");

    public void ClickDivide() => ClickOperator("Divide by", "Divide");

    public void ClickEquals() => ClickButtonByNames("Equals", "=");

    public void ClickClear() => ClickButtonByNames("Clear", "Clear entry", "C");

    public string GetDisplayText()
    {
        AutomationWait.UntilNotNull(TryFindDisplay);

        var display = TryFindDisplay();
        if (display is null)
            throw new InvalidOperationException("Calculator display element not found.");

        var name = display.Name;
        if (!string.IsNullOrEmpty(name))
        {
            const string prefix = "Display is ";
            if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return name[prefix.Length..].Trim();
            return name.Trim();
        }

        try
        {
            return display.AsTextBox().Text;
        }
        catch
        {
            return display.AsLabel().Text;
        }
    }

    private AutomationElement? TryFindDisplay()
    {
        var byId = RootElement.FindFirstDescendant(Conditions.ByAutomationId("CalculatorResults"));
        if (byId is not null)
            return byId;

        return RootElement.FindFirstDescendant(Conditions.ByControlType(ControlType.Text));
    }

    private void ClickOperator(params string[] names)
    {
        foreach (var n in names)
        {
            var el = RootElement.FindFirstDescendant(Conditions.ByName(n));
            if (el is not null)
            {
                el.AsButton().Invoke();
                return;
            }
        }

        throw new InvalidOperationException($"Operator button not found: {string.Join(", ", names)}");
    }

    private void ClickButtonByNames(params string[] names)
    {
        foreach (var n in names)
        {
            var el = RootElement.FindFirstDescendant(Conditions.ByName(n));
            if (el is not null)
            {
                el.AsButton().Invoke();
                return;
            }
        }

        throw new InvalidOperationException($"Button not found: {string.Join(", ", names)}");
    }
}
