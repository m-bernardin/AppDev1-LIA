using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Codex.ViewModels;
using Codex.Classes;
using Codex.DAOs;

namespace Codex.Views;

public partial class CollectionWindow : Window{
    private CollectionViewModel vm;
    public CollectionWindow(){
        InitializeComponent();
        vm=new CollectionViewModel();
        this.DataContext=vm;
        vm.AddMode=false;
        this.titleLabel.Text=CollectionsDao.GetCollectionName(Session.Get().CurrentCollectionId);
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
        LoadCards(vm.GetCards());
    }
    public void ImportCsv(object sender, Avalonia.Interactivity.RoutedEventArgs e){
        vm.ImportCardsFromCsv();
        cardsPanel.Children.Clear();
        LoadCards(vm.GetCards());
    }
}
