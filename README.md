# Auto Desktop UI (FlaUI + NUnit)

Windows desktop UI test automation for the **Calculator** app, built with **[FlaUI](https://github.com/FlaUI/FlaUI)** (UI Automation 3), **C#**, **.NET 8**, and **NUnit 4**. 

## What this project does

- Automates the **Windows Calculator** ( `calc.exe` launcher) using UI Automation.
- Uses a **Page Object Model**: screen logic lives in page classes; tests stay thin.
- Separates **framework** code (sessions, base pages, settings) from **application** code (Calculator pages and tests).

## Prerequisites

- **Windows 10/11** (desktop session; UI tests need an interactive display).
- **[.NET 8 SDK](https://dotnet.microsoft.com/download)** (`dotnet` on `PATH`).
- `C:\Windows\System32\calc.exe`

## Repository layout

```text
auto-desktop-ui-flaui-csharp/
├── AutoDesktopUiFlaUi.sln          # Visual Studio / dotnet solution
├── pom.xml                         # Maven: runs `dotnet test` on the UI test project
├── README.md
└── tests/
    └── Calculator.UiTests/
        ├── Calculator.UiTests.csproj
        ├── Applications/Calculator/
        │   ├── Pages/              # CalculatorMainPage (POM)
        │   └── Tests/              # CalculatorSmokeTests, CalculatorUiTestBase
        ├── Framework/
        │   ├── Abstractions/       # IUiSession
        │   ├── Configuration/      # UiTestSettings (timeouts from env vars)
        │   ├── Core/               # BasePage, UiTestFixtureBase
        │   └── Drivers/Calculator/ # CalculatorApplicationDriver (launch / attach)
        └── Utilities/              # AutomationWait, DisplayTextNormalizer
```

## Build and run tests (.NET)

From the repository root:

```powershell
dotnet build .\AutoDesktopUiFlaUi.sln -c Release
dotnet test .\AutoDesktopUiFlaUi.sln -c Release
```

## Tech stack

| Component | Role |
|-----------|------|
| FlaUI.Core / FlaUI.UIA3 | Windows UI Automation |
| NUnit | Test framework and assertions |
| Microsoft.NET.Test.Sdk | Test host for `dotnet test` |

