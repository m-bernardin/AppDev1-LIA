using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Codex.ViewModels;
using Codex.Views;
using Codex.Classes;
using System.Diagnostics;
namespace Codex;

public partial class App : Application
{
    public override void Initialize()
    {
        Database.Initialize();
        foreach(Card card in ScryfallCall.SearchCards("frog"))
        {
            Console.WriteLine(card.ToString());
        }
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
