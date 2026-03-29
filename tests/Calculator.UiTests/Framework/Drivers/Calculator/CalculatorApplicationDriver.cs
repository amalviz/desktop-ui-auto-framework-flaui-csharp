using System.Diagnostics;
using AutoDesktopUi.Framework.Abstractions;
using AutoDesktopUi.Framework.Configuration;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Tools;
using FlaUI.UIA3;

namespace AutoDesktopUi.Framework.Drivers.Calculator;

/// <summary>
/// Starts or attaches to Windows Calculator and implements <see cref="IUiSession"/>.
/// </summary>
public sealed class CalculatorApplicationDriver : IUiSession
{
    private const string CalculatorAppUserModelId = "Microsoft.WindowsCalculator.Desktop!App";

    public CalculatorApplicationDriver()
    {
        Automation = new UIA3Automation();

        if (!TryStartStoreCalculator())
            TryStartCalculatorExecutable();

        var window = Retry.WhileNull(
                () => FindCalculatorMainWindow(Automation),
                UiTestSettings.ApplicationLaunchTimeout,
                UiTestSettings.RetryInterval).Result;

        if (window is null)
        {
            throw new InvalidOperationException(
                "Calculator window not found in the UI Automation tree. " +
                "Close other Calculator instances, ensure the app is not blocked, and run tests from a normal desktop session.");
        }

        MainWindow = window;

        var pid = MainWindow.Properties.ProcessId.ValueOrDefault;
        if (pid == 0)
            throw new InvalidOperationException("Could not read Calculator process id from UI Automation.");

        App = Application.Attach(pid);
        MainWindow.Focus();
    }

    public Application App { get; }

    public AutomationBase Automation { get; }

    public Window MainWindow { get; }

    public void Dispose()
    {
        try
        {
            App.Close();
            App.Dispose();
        }
        catch
        {
            try
            {
                App.Kill();
            }
            catch
            {
                // ignore
            }
        }

        Automation.Dispose();
    }

    private static void TryStartCalculatorExecutable()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = @"C:\Windows\System32\calc.exe",
                UseShellExecute = true,
            });
        }
        catch
        {
            // ignored; window search may still find a running instance
        }
    }

    private static bool TryStartStoreCalculator()
    {
        try
        {
            Application.LaunchStoreApp(CalculatorAppUserModelId);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static Window? FindCalculatorMainWindow(AutomationBase automation)
    {
        var desktop = automation.GetDesktop();
        var cf = automation.ConditionFactory;

        var byAutomationId = desktop.FindFirstDescendant(cf.ByAutomationId("CalculatorWindow"));
        if (byAutomationId is not null && byAutomationId.ControlType == ControlType.Window)
            return byAutomationId.AsWindow();

        var byName = desktop.FindFirstDescendant(
            cf.ByControlType(ControlType.Window).And(cf.ByName("Calculator")));
        if (byName is not null)
            return byName.AsWindow();

        foreach (var el in desktop.FindAllChildren(cf.ByControlType(ControlType.Window)))
        {
            var title = el.Name;
            if (!string.IsNullOrEmpty(title) &&
                title.Contains("Calculator", StringComparison.OrdinalIgnoreCase))
            {
                return el.AsWindow();
            }
        }

        return null;
    }
}
