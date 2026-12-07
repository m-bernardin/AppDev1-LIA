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
        InitializeCards();
    }
    private void InitializeCards(){
        LoadCards(vm.GetCards());
    }
    private void LoadCards(List<Card> cards){
        foreach(Button cardBox in vm.BuildCards(cards))cardsPanel.Children.Add(cardBox);
    }
}
