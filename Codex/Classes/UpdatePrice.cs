using System;
using System.Threading;
using Codex.Classes;

public class UpdatePrice
{
    public static void UpdateCardPrices()
    {
        foreach(Card card in CardDao.GetCardsInCollection(1))
        {
            Thread.Sleep(750);
            Card updatedCard=ScryfallCall.CardNamed(card.Name);
            Console.WriteLine($"Updating price for {card.Name} from {card.LastKnownPrice:C} to {updatedCard.LastKnownPrice:C}");
            if(updatedCard!=null)
            {
                card.LastKnownPrice=updatedCard.LastKnownPrice;
                CardDao.UpdatePrice(card);
            }
        }
    }
}