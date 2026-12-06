using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Media.Imaging;
using Codex.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Codex.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    protected ObservableObject _currentpage;
    
    public static async Task<List<Button>> BuildBinders(){
        List<CardCollection> collections=new List<CardCollection>();
        List<Binder> binders=CollectionsDao.GetBinders();
        foreach(Binder binder in binders)collections.Add(binder);
        return await BuildCollection(collections);
    }
    public static async Task<List<Button>> BuildDecks(){
        List<CardCollection> collections=new List<CardCollection>();
        List<Deck> decks=CollectionsDao.GetDecks();
        foreach(Deck deck in decks)collections.Add(deck);
        return await BuildCollection(collections);
    }
    public static async Task<List<Button>> BuildCollection(List<CardCollection> collections){
        List<Button> boxes=new List<Button>();
        foreach(CardCollection collection in collections){
            Button build=new Button();
            StackPanel content=new StackPanel();
            Image image=new Image();
            // TODO add check for connectivity
            await LoadImage(collection.FaceImageURL,image);
            TextBlock title=new TextBlock();
            title.Text=collection.Name;
            content.Children.Add(image);
            content.Children.Add(title);
            build.Content=content;
            boxes.Add(build);
        }
        return boxes;
    }
    private static async Task LoadImage(string url,Image source){
        using var client = new HttpClient();
        var bytes = await client.GetByteArrayAsync(url);
        using var stream = new MemoryStream(bytes);
        source.Source=new Bitmap(stream);
    }
    [RelayCommand]
    private void LoadCollection(/*int collectionId*/){
        //Session.Get().CurrentCollectionId=collectionId;
        Console.WriteLine("load collection clicked");
        if (Application.Current.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop){
            desktop.MainWindow = new CollectionWindow{
                DataContext = new CollectionViewModel(),
            };
            desktop.MainWindow.Show();
        }
    }
}
