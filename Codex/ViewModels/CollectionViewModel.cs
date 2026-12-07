using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Codex.Classes;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Codex.ViewModels;

public partial class CollectionViewModel : ViewModelBase{
    public bool AddMode{get;set;}
    [ObservableProperty]
    private string _searchText = string.Empty;
    public List<Button> BuildCards(List<Card> cards){
        List<Button> boxes=new List<Button>();
        foreach(Card card in cards){
            Button build=new Button{Width=150,Height=210,Margin=new Avalonia.Thickness(5),Padding=new Avalonia.Thickness(4)};
            StackPanel content=new StackPanel();
            Image image=new Image{Width=150,Height=150,HorizontalAlignment=HorizontalAlignment.Center};
            // TODO add check for connectivity
            AsyncImageLoader.ImageLoader.SetSource(image,card.ArtUrl);
            TextBlock title=new TextBlock{TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap};
            title.Text=card.Name;
            content.Children.Add(image);
            content.Children.Add(title);
            if (AddMode)
            {
                Button addButton = new Button
                {
                    Content = "Add",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Avalonia.Thickness(0, 5, 0, 0)
                };
                addButton.Click += (_, _) =>{
                    if(Session.Get().CurrentCollectionId==1){
                        CardDao.AddCard(card);
                        Card toAdd=CardDao.GetFirstCardWithName(card.Name);
                        CollectionsDao.AddCardToCollection(toAdd.Id, Session.Get().CurrentCollectionId,false);
                    }
                    else CollectionsDao.AddCardToCollection(card.Id, Session.Get().CurrentCollectionId,false);};
                content.Children.Add(addButton);
            }
            build.Content=content;
            build.Flyout=BuildFlyout(card);
            boxes.Add(build);
        }
        return boxes;
    }
    public Flyout BuildFlyout(Card card){
        Flyout build=new Flyout();
        WrapPanel content=new WrapPanel();
        content.Orientation=Orientation.Vertical;
        TextBlock dateAddedBlock=new TextBlock();
        dateAddedBlock.Text=$"Added: {card.DateAdded}";
        WrapPanel pricePanel=new WrapPanel();
        TextBlock priceBlock=new TextBlock();
        priceBlock.Text=$"{card.LastKnownPrice:C}";
        TextBlock priceDiffBlock=new TextBlock();
        priceDiffBlock.Text=$"{card.PriceChange:C} ({card.PriceChangePercentage:P})";
        pricePanel.Children.Add(priceBlock);
        pricePanel.Children.Add(priceDiffBlock);
        content.Children.Add(dateAddedBlock);
        content.Children.Add(pricePanel);
        // TODO code for add button
        build.Content=content;
        return build;
    }
    public List<Card> GetCards(){
        Console.WriteLine(SearchText);
        if (AddMode == false)
        {
            if(SearchText==null||SearchText=="")return CardDao.GetCardsInCollection(Session.Get().CurrentCollectionId);
            else return QueryInterpreter.Search(Session.Get().CurrentCollectionId,SearchText);
        }
        else
        {
            if(SearchText==null||SearchText=="")return new List<Card>();
            else if (Session.Get().CurrentCollectionId == 1)
            {
                return ScryfallCall.SearchCards(SearchText);
            }
            else
            {
                return QueryInterpreter.Search(1,SearchText);
            }
        }
    }
    public void ToggleAddMode(){
        AddMode=!AddMode;
    }
}
