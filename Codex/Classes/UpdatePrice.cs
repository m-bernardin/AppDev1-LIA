using System;
using System.Threading;
using Codex.DAOs;
namespace Codex.Classes;
public class UpdatePrice{
    public static void UpdateCardPrices(){
        foreach(Codex.Classes.Card card in CardDao.GetCardsInCollection(1)){
            Thread.Sleep(750);
            Card updatedCard=ScryfallCall.CardNamed(card.Name);
            Console.WriteLine($"Updating price for {card.Name} from {card.LastKnownPrice:C} to {updatedCard.LastKnownPrice:C}");
            if(updatedCard!=null){
                card.LastKnownPrice=updatedCard.LastKnownPrice;
                CardDao.UpdatePrice(card);
            }
        }
    }
}
