using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Codex.Views;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;

namespace Codex.ViewModels;

public partial class MainViewModel : ViewModelBase{
    public LocalizationService Localization { get; } = new();
    private Format Format{get;set;}
    public List<Button> BuildBinders(){
        List<CardCollection> collections=new List<CardCollection>();
        List<Binder> binders=CollectionsDao.GetBinders();
        foreach(Binder binder in binders)collections.Add(binder);
        List<Button> buttons=BuildCollection(collections);
        buttons.Add(BuildAddButton("deck","Add Binder"));
        return buttons;
    }
    public List<Button> BuildDecks(){
        List<CardCollection> collections=new List<CardCollection>();
        List<Deck> decks=CollectionsDao.GetDecks();
        foreach(Deck deck in decks)collections.Add(deck);
        List<Button> buttons=BuildCollection(collections);
        buttons.Add(BuildAddButton("deck","Add Deck"));
        return buttons;
    }
    public List<Button> BuildCollection(List<CardCollection> collections){
        List<Button> boxes=new List<Button>();
        foreach(CardCollection collection in collections){
            if(collection.Id==1||collection.Id==2)continue;
            Button build=new Button(){
                Command=LoadCollectionCommand,
                CommandParameter=collection.Id.ToString()
            };
            build.Classes.Add("collectionBox");
            StackPanel content=new StackPanel();
            Image image=new Image();
            image.Classes.Add("coverImage");
            AsyncImageLoader.ImageLoader.SetSource(image,collection.FaceImageURL);
            TextBlock title=new TextBlock();
            title.Classes.Add("deckTitle");
            title.Text=collection.Name;
            content.Children.Add(image);
            content.Children.Add(title);
            build.Content=content;
            boxes.Add(build);
        }
        return boxes;
    }
    private Flyout BuildAddFlyout(string type){
        Flyout addFlyout=new Flyout();
        StackPanel content=new StackPanel();
        Label nameLabel=new Label();
        TextBlock nameLabelContent=new TextBlock();
        TextBox nameBox=new TextBox();
        Button addButton=new Button();
        TextBlock addButtonContent=new TextBlock();
        nameBox.PlaceholderText="Awesome name!";
        nameBox.Text="";
        nameLabelContent.Text="Enter a name:";
        nameLabel.Content=nameLabelContent;
        nameLabel.Target=nameBox;
        content.Children.Add(nameLabel);
        content.Children.Add(nameBox);
        if(type.Equals("deck")){
            ComboBox formatPicker=new ComboBox();
            List<Format> formats=CollectionsDao.GetAllFormats();
            formatPicker.ItemsSource=formats;
            formatPicker.PlaceholderText="Select format";
            formatPicker.SelectionChanged+=(sender,args)=>{
                Format=(Format)formatPicker.SelectedItem;
            };
            content.Children.Add(formatPicker);
        }
        addButtonContent.Text="Create!";
        addButton.Content=addButtonContent;
        addButton.Click+=(sender, args) =>{
            if(nameBox.Text!=""){
                MakeCollectionCommand.Execute((type,nameBox.Text));
                nameBox.Text="";
            }
            else Console.WriteLine("empty value...");
        };
        content.Children.Add(addButton);
        addFlyout.Content=content;
        return addFlyout;
    }
    private Button BuildAddButton(string type,string title){
        Button addButton=new Button();
        Flyout addFlyout=BuildAddFlyout("deck");
        addButton.Flyout=addFlyout;
        StackPanel content=new StackPanel();
        TextBlock titleBlock=new TextBlock();
        titleBlock.Text=title;
        content.Children.Add(titleBlock);
        addButton.Content=content;
        addButton.Classes.Add("collectionBox");
        return addButton;
    }
    [RelayCommand]
    private void LoadCollection(string collectionIdString){
        int collectionId=int.Parse(collectionIdString);
        Session.Get().CurrentCollectionId=collectionId;
        if (Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop){
            desktop.MainWindow = new CollectionWindow();
            desktop.MainWindow.Show();
        }
    }
    [RelayCommand]
    private void MakeCollection((string type,string name) parameters){
        string type=parameters.type;
        string name=parameters.name;
        if(type.Equals("deck")){
            Deck newDeck=new Deck(0,name,"",Format);
            CollectionsDao.AddDeck(newDeck);
        }
        else if(type.Equals("binder")){
            Binder newBinder=new Binder(0,name,"");
            CollectionsDao.AddBinder(newBinder);
        }
    }
    [RelayCommand]
    private void EnableEn(){
        SwitchLang(new CultureInfo("en"));
    }
    [RelayCommand]
    private void EnableFr(){
        SwitchLang(new CultureInfo("fr"));
    }
    [RelayCommand]
    private void EnableEs(){
        SwitchLang(new CultureInfo("es"));
    }
    private void SwitchLang(CultureInfo culture){
        Localization.SwitchCulture(culture);
    }
}
