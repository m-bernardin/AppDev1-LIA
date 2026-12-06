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
        Binder binder=CollectionsDao.GetBinders()[0];
        Console.WriteLine(binder.Name);
        foreach(Card card in CardDao.getCardsFromCollectionByName(binder.Id,"Butler"))
        {
            Console.WriteLine(card.Name);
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
