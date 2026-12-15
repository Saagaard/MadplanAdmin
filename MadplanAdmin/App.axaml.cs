using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MadplanAdmin.ViewModels;
using MadplanAdmin.Views;

namespace MadplanAdmin;

public partial class App : Application
{
    public override void Initialize()
    {
        // Load application-level resources and styles
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Set up the main window and its initial view model for desktop runs
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow()
            {
                DataContext = new MainViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}