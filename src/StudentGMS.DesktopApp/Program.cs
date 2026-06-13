using System;
using Avalonia;

namespace StudentGMS.DesktopApp;

/// <summary>
/// Entry point for the Avalonia desktop (on-screen UI) version of the app.
/// </summary>
internal static class Program
{
    // Avalonia configuration; do not move/rename without updating the build tooling.
    [STAThread]
    public static void Main(string[] args) =>
        BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
