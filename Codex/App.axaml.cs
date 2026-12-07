using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Codex.ViewModels;
using Codex.Views;
using Microsoft.VisualBasic;
namespace Codex;

public partial class App : Application{
    public override void Initialize(){
        Database.Initialize();
        foreach(Card card in QueryInterpreter.Search(1, "o:sacrifice"))
        {
            Console.WriteLine(card.ToString());
        }
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted(){
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop){
            desktop.MainWindow = new MainWindow{
                DataContext = new MainViewModel(),
            };
        }
        base.OnFrameworkInitializationCompleted();
    }
}
