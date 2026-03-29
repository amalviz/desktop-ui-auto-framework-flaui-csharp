using AutoDesktopUi.Framework.Abstractions;

namespace AutoDesktopUi.Framework.Core;

/// <summary>
/// Base fixture for UI tests: creates and disposes an <see cref="IUiSession"/> per test method.
/// </summary>
public abstract class UiTestFixtureBase
{
    protected IUiSession? Session { get; private set; }

    [SetUp]
    public void BaseSetUpUiSession()
    {
        Session = CreateSession();
    }

    [TearDown]
    public void BaseTearDownUiSession()
    {
        Session?.Dispose();
        Session = null;
    }

    /// <summary>Factory for the application session (launch/attach logic lives in drivers).</summary>
    protected abstract IUiSession CreateSession();
}
