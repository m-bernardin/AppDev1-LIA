using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data;
using Codex.Views;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using Codex.Classes;
using Codex.DAOs;
using Codex.Lang;

namespace Codex.ViewModels;

public partial class MainViewModel : ViewModelBase{
    public LocalizationService Localization { get; } = new();
    private Format Format{get;set;}
    public string BinderLabel => Localization["Main.binderLabel"];
    public string DecksLabel => Localization["Main.decksLabel"];
    public string AddBinderButtonLabel => Localization["Main.addBinderButton"];
    public string AddDeckButtonLabel => Localization["Main.addDeckButton"];
    public string AddCollectionLabel => Localization["Main.addCollectionButton"];
    public string NamePromptLabel => Localization["Main.addPrompt"];
    public string AddFormatPromptLabel => Localization["Main.addFormatPrompt"];
    public string AddConfirmLabel => Localization["Main.addConfirm"];
    public string PlaceholderLabel => Localization["Main.addPlaceholder"];
    public MainWindow View{get;set;}

    public MainViewModel(MainWindow view)
    {
        View=view;
    }
    public List<Button> BuildBinders(){
        List<CardCollection> collections=new List<CardCollection>();
        List<Binder> binders=CollectionsDao.GetBinders();
        foreach(Binder binder in binders)collections.Add(binder);
        List<Button> buttons=BuildCollection(collections);
        buttons.Add(BuildAddButton("binder",nameof(AddBinderButtonLabel)));
        return buttons;
    }
    public List<Button> BuildDecks(){
        List<CardCollection> collections=new List<CardCollection>();
        List<Deck> decks=CollectionsDao.GetDecks();
        foreach(Deck deck in decks)collections.Add(deck);
        List<Button> buttons=BuildCollection(collections);
        buttons.Add(BuildAddButton("deck",nameof(AddDeckButtonLabel)));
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
            build.Classes.Add("card");
            StackPanel content=new StackPanel();
            Image image=new Image();
            image.Classes.Add("cardImage");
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
        nameBox.Bind(TextBox.PlaceholderTextProperty,new Binding(nameof(PlaceholderLabel)));
        nameBox.Text="";
        nameLabelContent.Bind(TextBlock.TextProperty,new Binding(nameof(NamePromptLabel)));
        nameLabel.Content=nameLabelContent;
        nameLabel.Target=nameBox;
        content.Children.Add(nameLabel);
        content.Children.Add(nameBox);
        if(type.Equals("deck")){
            ComboBox formatPicker=new ComboBox();
            List<Format> formats=CollectionsDao.GetAllFormats();
            formatPicker.ItemsSource=formats;
            formatPicker.Bind(ComboBox.PlaceholderTextProperty,new Binding(nameof(AddFormatPromptLabel)));
            formatPicker.SelectionChanged+=(sender,args)=>{
                Format=(Format)formatPicker.SelectedItem;
            };
            content.Children.Add(formatPicker);
        }
        addButtonContent.Bind(TextBlock.TextProperty,new Binding(nameof(AddBinderButtonLabel)));
        addButton.Content=addButtonContent;
        addButton.Click+=(sender, args) =>{
            if(nameBox.Text!=""){
                MakeCollectionCommand.Execute((type,nameBox.Text));
                nameBox.Text="";
                View.LoadBinders();
                View.LoadDecks();
            }
            else Console.WriteLine("empty value...");
        };
        content.Children.Add(addButton);
        addFlyout.Content=content;
        return addFlyout;
    }
    private Button BuildAddButton(string type,string titleProperty){
        Button addButton=new Button();
        Flyout addFlyout=BuildAddFlyout(type);
        addButton.Flyout=addFlyout;
        StackPanel content=new StackPanel();
        TextBlock titleBlock=new TextBlock();
        titleBlock.Bind(TextBlock.TextProperty,new Binding(titleProperty));
        titleBlock.Classes.Add("addButtonTextBlock");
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
        OnPropertyChanged(nameof(BinderLabel));
        OnPropertyChanged(nameof(DecksLabel));
        OnPropertyChanged(nameof(AddBinderButtonLabel));
        OnPropertyChanged(nameof(AddDeckButtonLabel));
        OnPropertyChanged(nameof(AddCollectionLabel));
        OnPropertyChanged(nameof(NamePromptLabel));
        OnPropertyChanged(nameof(AddFormatPromptLabel));
        OnPropertyChanged(nameof(AddConfirmLabel));
        OnPropertyChanged(nameof(PlaceholderLabel));
    }
    [RelayCommand]
    public void WhiteTheme(){
        Application.Current!.RequestedThemeVariant=AppThemes.WhiteTheme;
    }
    [RelayCommand]
    public void BlueTheme(){
        Application.Current!.RequestedThemeVariant=AppThemes.BlueTheme;
    }
    [RelayCommand]
    public void BlackTheme(){
        Application.Current!.RequestedThemeVariant=AppThemes.BlackTheme;
    }
    [RelayCommand]
    public void RedTheme(){
        Application.Current!.RequestedThemeVariant=AppThemes.RedTheme;
    }
    [RelayCommand]
    public void GreenTheme(){
        Application.Current!.RequestedThemeVariant=AppThemes.GreenTheme;
    }
}
