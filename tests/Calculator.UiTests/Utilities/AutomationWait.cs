using AutoDesktopUi.Framework.Configuration;
using FlaUI.Core.Tools;

namespace AutoDesktopUi.Utilities;

/// <summary>
/// Shared wait/retry helpers built on FlaUI <see cref="Retry"/>.
/// </summary>
public static class AutomationWait
{
    public static T? UntilNotNull<T>(Func<T?> tryGet) where T : class
    {
        return Retry.WhileNull(tryGet, UiTestSettings.ElementSearchTimeout, UiTestSettings.RetryInterval).Result;
    }
}
