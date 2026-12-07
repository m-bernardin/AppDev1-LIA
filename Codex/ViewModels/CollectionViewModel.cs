using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Codex.Classes;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Codex.ViewModels;

public partial class CollectionViewModel : ViewModelBase{
    public bool AddMode{get;set;}
    public LocalizationService Localization { get; } = new();
    [ObservableProperty]
    private string _searchText = string.Empty;
    [ObservableProperty]
    private string _importText = string.Empty;
    [ObservableProperty]
    private string _legality = string.Empty;
    public string AddCardButtonText => Localization["Collection.addToggle"];
    public string DateAddedLabel => Localization["Collection.dateAdded"];
    public string SetFaceImageButtonText => Localization["Collection.setFaceImageButton"];
    public string RemoveButtonText => Localization["Collection.removeButton"];
    public string LegalDeckState => Localization["Collection.legalDeckState"];
    public string IllegalDeckState => Localization["Collection.illegalDeckState"];
    public string PremierToggleText => Localization["Collection.premierToggle"];
    public bool CanImportFiles => Session.Get().CurrentCollectionId == 1;
    public List<Button> BuildCards(List<Card> cards){
        List<Button> boxes=new List<Button>();
        foreach(Card card in cards){
            Button build=new Button{Width=200,Height=270,Margin=new Avalonia.Thickness(5),Padding=new Avalonia.Thickness(4)};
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
                    Content = AddCardButtonText,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Avalonia.Thickness(0, 5, 0, 0)
                };
                addButton.Click += (_, _) =>{
                    if(Session.Get().CurrentCollectionId==1||Session.Get().CurrentCollectionId==2){
                        CardDao.AddCard(card);
                        Card toAdd=CardDao.GetFirstCardWithName(card.Name);
                        CollectionsDao.AddCardToCollection(toAdd.Id, Session.Get().CurrentCollectionId,false);
                    }
                    else CollectionsDao.AddCardToCollection(card.Id, Session.Get().CurrentCollectionId,false);};
                content.Children.Add(addButton);
            }
            else
            {
                Button removeButton = new Button
                {
                    Content = RemoveButtonText,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Avalonia.Thickness(0, 5, 0, 0)
                };
                removeButton.Click += (_, _) => CollectionsDao.RemoveCardFromCollection(card.Id, Session.Get().CurrentCollectionId);
                content.Children.Add(removeButton);
            }
            if(CollectionsDao.GetCollectionType(Session.Get().CurrentCollectionId).Equals("DECK")){
                Button premierButton=new Button{Content=PremierToggleText,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Avalonia.Thickness(0,5,0,0)};
                premierButton.Click+=(_,_)=>CollectionsDao.TogglePremiereCard(Session.Get().CurrentCollectionId,card.Id);
                content.Children.Add(premierButton);
            }
            if (Session.Get().CurrentCollectionId != 1)
            {
                Button setFaceImageButton=new Button{Content=SetFaceImageButtonText,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Avalonia.Thickness(0,5,0,0)};
            setFaceImageButton.Click += (_, _) =>
            {
                if(CollectionsDao.GetCollectionType(Session.Get().CurrentCollectionId).Equals("BINDER"))
                {
                    Binder binder=CollectionsDao.GetBinder(Session.Get().CurrentCollectionId);
                    binder.FaceImageURL=card.ArtUrl;
                    CollectionsDao.UpdateBinder(binder);

            }
            else if(CollectionsDao.GetCollectionType(Session.Get().CurrentCollectionId).Equals("DECK"))
            {
                Deck deck=CollectionsDao.GetDeck(Session.Get().CurrentCollectionId);
                deck.FaceImageURL=card.ArtUrl;
                CollectionsDao.UpdateDeck(deck);
            }
            };
            content.Children.Add(setFaceImageButton);
            }
            if(Session.Get().CurrentCollectionId==1)build.Flyout=BuildFlyout(card);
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
        dateAddedBlock.Text=$"{DateAddedLabel} {card.DateAdded}";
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
            else if (Session.Get().CurrentCollectionId == 1||Session.Get().CurrentCollectionId == 2)
            {
                return ScryfallCall.SearchCards(SearchText);
            }
            else
            {
                return QueryInterpreter.Search(1,SearchText);
            }
        }
    }
    public void SetLegality()
    {
        if(CollectionsDao.GetCollectionType(Session.Get().CurrentCollectionId).Equals("DECK"))
        {
            Legality=CollectionsDao.GetDeck(Session.Get().CurrentCollectionId).IsLegal()?LegalDeckState:IllegalDeckState;
        }
        else
        {
            Legality="";
        }
    }
    public void ToggleAddMode(){
        AddMode=!AddMode;
    }
    public void ImportCardsFromCsv()
    {
        FileHandler.AddFromFile(ImportText);
        ImportText = "";
    }
}
