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
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new ViewDishes()
            {
                DataContext = new ViewModelDishes(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}