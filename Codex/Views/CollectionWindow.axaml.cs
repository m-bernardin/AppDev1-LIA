using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Codex.ViewModels;

namespace Codex.Views;

public partial class CollectionWindow : Window{
    private CollectionViewModel vm;
    public CollectionWindow(){
        Console.WriteLine("Attempting to load collection #"+Session.Get().CurrentCollectionId);
        InitializeComponent();
        vm=new CollectionViewModel();
        this.DataContext=vm;
        vm.AddMode=false;
        this.titleLabel.Content=CollectionsDao.GetCollectionName(Session.Get().CurrentCollectionId);
        InitializeCards();
        vm.SetLegality();
    }
    private void InitializeCards(){
        LoadCards(vm.GetCards());
    }
    private void LoadCards(List<Card> cards){
        foreach(Button cardBox in vm.BuildCards(cards))cardsPanel.Children.Add(cardBox);
    }
    private void ToggleAddMode(object sender, Avalonia.Interactivity.RoutedEventArgs e){
        vm.ToggleAddMode();
        cardsPanel.Children.Clear();
        LoadCards(vm.GetCards());
    }
    private void FinishEnter(object sender, Avalonia.Interactivity.RoutedEventArgs e){
        cardsPanel.Children.Clear();
        Console.WriteLine(vm.GetCards().Count);
        LoadCards(vm.GetCards());
    }
    public void ImportCsv(object sender, Avalonia.Interactivity.RoutedEventArgs e){
        vm.ImportCardsFromCsv();
        cardsPanel.Children.Clear();
        LoadCards(vm.GetCards());
    }
}
