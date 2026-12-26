# Small-Widget-win11

A small Windows 11 desktop widget that shows CPU, RAM, GPU, and battery usage.

This is a beginner project. The widget is a small window that stays on top of other windows and refreshes about once per second. Windows may not expose GPU readings on every PC, so GPU can show `N/A`.

## Run the app

1. Install the .NET 10 SDK.
2. Open `SmallWidget/SmallWidget.csproj` in Visual Studio.
3. Press **F5**.

## Security checks

GitHub Actions runs CodeQL to scan the C# source and checks NuGet packages for known vulnerabilities when code is pushed or a pull request is opened. It also runs a weekly scan.

## Project status

This project is a work in progress. The first version is a simple starting point for learning.

