using System.Collections.Generic;
using Avalonia.Controls;
using Codex.Classes;
using Codex.ViewModels;

namespace Codex.Views;

public partial class MainWindow : Window{
    private MainViewModel vm;
    public MainWindow(){
        InitializeComponent();
        this.DataContext=new MainViewModel();
        vm=(MainViewModel)this.DataContext;
        LoadBinders();
        LoadDecks();
    }
    private void LoadCollection(List<Button> collectionButtons,Panel panel){
        foreach(Button collectionButton in collectionButtons)panel.Children.Add(collectionButton);
    }
    private void LoadBinders(){
        LoadCollection(vm.BuildBinders(),bindersPanel);
    }
    private void LoadDecks(){
        LoadCollection(vm.BuildDecks(),decksPanel);
    }
    private void Refresh(object sender, Avalonia.Interactivity.RoutedEventArgs e){
        bindersPanel.Children.Clear();
        decksPanel.Children.Clear();
        LoadBinders();
        LoadDecks();
    }
    private void UpdatePrices(object sender, Avalonia.Interactivity.RoutedEventArgs e){
        UpdatePrice.UpdateCardPrices();
    }
}
