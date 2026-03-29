namespace AutoDesktopUi.Framework.Configuration;

/// <summary>
/// Centralized timeouts and flags (override via environment variables in CI/local).
/// </summary>
public static class UiTestSettings
{
    public static TimeSpan ApplicationLaunchTimeout => ReadSecondsFromEnv("UI_TEST_APP_LAUNCH_TIMEOUT_SEC", 35);

    public static TimeSpan ElementSearchTimeout => ReadSecondsFromEnv("UI_TEST_ELEMENT_TIMEOUT_SEC", 5);

    public static TimeSpan RetryInterval => TimeSpan.FromMilliseconds(
        int.TryParse(Environment.GetEnvironmentVariable("UI_TEST_RETRY_MS"), out var ms) ? ms : 250);

    private static TimeSpan ReadSecondsFromEnv(string variable, int defaultSeconds)
    {
        var raw = Environment.GetEnvironmentVariable(variable);
        return TimeSpan.FromSeconds(int.TryParse(raw, out var s) ? s : defaultSeconds);
    }
}
