using FlaUI.Core;
using FlaUI.Core.AutomationElements;

namespace AutoDesktopUi.Framework.Abstractions;

/// <summary>
/// Represents an attached or launched desktop application under automation.
/// </summary>
public interface IUiSession : IDisposable
{
    /// <summary>FlaUI application handle (named App to avoid confusion with FlaUI static Application helpers).</summary>
    Application App { get; }
    AutomationBase Automation { get; }
    Window MainWindow { get; }
}
