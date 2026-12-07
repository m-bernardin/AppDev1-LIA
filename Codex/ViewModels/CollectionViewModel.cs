using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Codex.ViewModels;

public partial class CollectionViewModel : ViewModelBase{
    private bool AddMode{get;set;}
    public List<Button> BuildCards(List<Card> cards){
        List<Button> boxes=new List<Button>();
        foreach(Card card in cards){
            Button build=new Button();
            StackPanel content=new StackPanel();
            Image image=new Image();
            // TODO add check for connectivity
            LoadImage(card.ArtUrl,image);
            TextBlock title=new TextBlock();
            title.Text=card.Name;
            content.Children.Add(image);
            content.Children.Add(title);
            build.Content=content;
            build.Flyout=BuildFlyout(card);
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
        return CardDao.GetCardsInCollection(Session.Get().CurrentCollectionId);
    }
}
