using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Codex.ViewModels;
using Codex.Views;
using Codex.DAOs;
namespace Codex;

public partial class App : Application{
    public override void Initialize(){
        Database.Initialize();
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted(){
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop){
            MainWindow window=new MainWindow();
            window.DataContext=new MainViewModel(window);
            desktop.MainWindow = window;
        }
        base.OnFrameworkInitializationCompleted();
    }
}
