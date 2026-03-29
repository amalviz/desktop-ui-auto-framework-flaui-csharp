using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Conditions;

namespace AutoDesktopUi.Framework.Core;

/// <summary>
/// Base class for page objects: exposes the automation root window and condition factory.
/// </summary>
public abstract class BasePage
{
    protected BasePage(Window rootWindow)
    {
        RootWindow = rootWindow ?? throw new ArgumentNullException(nameof(rootWindow));
    }

    protected Window RootWindow { get; }

    protected AutomationBase Automation => RootWindow.Automation;

    protected ConditionFactory Conditions => Automation.ConditionFactory;

    protected AutomationElement RootElement => RootWindow;
}
