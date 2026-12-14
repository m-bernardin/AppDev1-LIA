using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Codex.Classes;
using Codex.DAOs;
using Codex.Lang;
using Codex.Views;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Codex.ViewModels;

public partial class CollectionViewModel : ViewModelBase{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AddCardButtonText))]
    private bool _addMode;
    public LocalizationService Localization { get; } = new();
    [ObservableProperty]
    private string _searchText = string.Empty;
    [ObservableProperty]
    private string _importText = string.Empty;
    [ObservableProperty]
    private string _legality = string.Empty;
    public string AddCardButtonText => AddMode? Localization["Collection.addDisable"]:Localization["Collection.addToggle"];
    public string AddToCOllectionText => Localization["Collection.addButton"];
    public string DateAddedLabel => Localization["Collection.dateAdded"];
    public string SetFaceImageButtonText => Localization["Collection.setFaceImageButton"];
    public string RemoveButtonText => Localization["Collection.removeButton"];
    public string LegalDeckState => Localization["Collection.legalDeckState"];
    public string IllegalDeckState => Localization["Collection.illegalDeckState"];
    public string PremierToggleText => Localization["Collection.premierToggle"];
    public string ImportCSVText => Localization["Collection.importCSV"];
    public string ImportCSVPlaceholderText => Localization["Collection.CSVPlaceholder"];
    public string QuickAddText => Localization["Collection.quickAdd"];
    public bool CanImportFiles => Session.Get().CurrentCollectionId == 1;
    public CollectionWindow View{get;set;}
    public CollectionViewModel(CollectionWindow view)
    {
        View=view;
    }
    public List<Button> BuildCards(List<Card> cards){
        List<Button> boxes=new List<Button>();
        foreach(Card card in cards){
            Button build=new Button();
            build.Classes.Add("card");
            StackPanel content=new StackPanel();
            Image image=new Image();
            image.Classes.Add("cardImage");
            AsyncImageLoader.ImageLoader.SetSource(image,card.ArtUrl);
            TextBlock title=new TextBlock();
            title.Classes.Add("cardTitle");
            title.Text=card.Name;
            content.Children.Add(image);
            content.Children.Add(title);
            if (AddMode){
<<<<<<< HEAD
                Button addButton = new Button();
                TextBlock addButtonText=new TextBlock{
                    Text=AddCardButtonText
=======
                Button addButton = new Button{
                    Content = AddToCOllectionText,
>>>>>>> dcd287faf207c945f0408aed30e1b2043e86841f
                };
                addButton.Content=addButtonText;
                addButton.Classes.Add("modifyButton");
                addButton.Click += (_, _) =>{
                    if(Session.Get().CurrentCollectionId==1||Session.Get().CurrentCollectionId==2){
                        CardDao.AddCard(card);
                        Card toAdd=CardDao.GetFirstCardWithName(card.Name);
                        CollectionsDao.AddCardToCollection(toAdd.Id, Session.Get().CurrentCollectionId,false);
                    }
                    else CollectionsDao.AddCardToCollection(card.Id, Session.Get().CurrentCollectionId,false);};
                content.Children.Add(addButton);
            }
            else{
                Button removeButton = new Button();
                TextBlock removeButtonText=new TextBlock{
                    Text=RemoveButtonText
                };
                removeButton.Content=removeButtonText;
                removeButton.Classes.Add("modifyButton");
                removeButton.Click += (_, _) => {
                    CollectionsDao.RemoveCardFromCollection(card.Id, Session.Get().CurrentCollectionId);
                    View.LoadCards(GetCards());
                };
                content.Children.Add(removeButton);
            }
            if(CollectionsDao.GetCollectionType(Session.Get().CurrentCollectionId).Equals("DECK")){
                Button premierButton=new Button();
                TextBlock premierButtonText=new TextBlock{
                    Text=PremierToggleText
                };
                premierButton.Content=premierButtonText;
                premierButton.Classes.Add("modifyButton");
                premierButton.Click+=(_,_)=>{
                    CollectionsDao.TogglePremiereCard(Session.Get().CurrentCollectionId,card.Id);
                    View.LoadCards(GetCards());
                };
                content.Children.Add(premierButton);
                if(CollectionsDao.IsPremier(card.Id,Session.Get().CurrentCollectionId)) build.Classes.Add("premier");
            }
            if (Session.Get().CurrentCollectionId != 1&&Session.Get().CurrentCollectionId != 2){
                Button setFaceImageButton=new Button();
                TextBlock setFaceImageButtonText=new TextBlock{
                    Text=SetFaceImageButtonText
                };
                setFaceImageButton.Content=setFaceImageButtonText;
                setFaceImageButton.Classes.Add("modifyButton");
                setFaceImageButton.Click += (_, _)=>{
                    if(CollectionsDao.GetCollectionType(Session.Get().CurrentCollectionId).Equals("BINDER")){
                        Binder binder=CollectionsDao.GetBinder(Session.Get().CurrentCollectionId);
                        binder.FaceImageURL=card.ArtUrl;
                        CollectionsDao.UpdateBinder(binder);
                    }
                    else if(CollectionsDao.GetCollectionType(Session.Get().CurrentCollectionId).Equals("DECK")){
                        Deck deck=CollectionsDao.GetDeck(Session.Get().CurrentCollectionId);
                        deck.FaceImageURL=card.ArtUrl;
                        CollectionsDao.UpdateDeck(deck);
                    }
                };
                content.Children.Add(setFaceImageButton);
            }
            else if(Session.Get().CurrentCollectionId == 2&&!AddMode)
            {
                Button quickAdd=new Button{Content=QuickAddText,};
                quickAdd.Click += (_, _) =>
                {
                    CollectionsDao.RemoveCardFromCollection(card.Id,2);
                    CollectionsDao.AddCardToCollection(card.Id,1,false);
                };
                content.Children.Add(quickAdd);
            }
            if(Session.Get().CurrentCollectionId==1)build.Flyout=BuildFlyout(card);
            if(CollectionsDao.IsPremier(card.Id,Session.Get().CurrentCollectionId)){
                Border border=new Border();
                border.Child=content;
                build.Content=border;
            }
            else build.Content=content;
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
        if (AddMode == false){
            if(SearchText==null||SearchText=="")return CardDao.GetCardsInCollection(Session.Get().CurrentCollectionId);
            else return QueryInterpreter.Search(Session.Get().CurrentCollectionId,SearchText);
        }
        else{
            if(SearchText==null||SearchText=="")return new List<Card>();
            else if (Session.Get().CurrentCollectionId == 1 ||Session.Get().CurrentCollectionId == 2)return ScryfallCall.SearchCards(SearchText);
            else return QueryInterpreter.Search(1,SearchText);
        }
    }
    public void SetLegality(){
        if(CollectionsDao.GetCollectionType(Session.Get().CurrentCollectionId).Equals("DECK"))Legality=CollectionsDao.GetDeck(Session.Get().CurrentCollectionId).IsLegal()?LegalDeckState:IllegalDeckState;
        else Legality="";
    }
    public void ToggleAddMode(){
        AddMode=!AddMode;
    }
    public void ImportCardsFromCsv(){
        FileHandler.AddFromFile(ImportText);
        ImportText = "";
    }
}
