namespace Codex.Classes;
using System.Collections.Generic;
using Codex.DAOs;

public class Deck : CardCollection{
    public Deck(int id, string name, string faceImageURL,Format playFormat) : base(id, name, faceImageURL){
        PlayFormat=playFormat;
        if(FaceImageURL.Equals(""))FaceImageURL="https://cards.scryfall.io/display/front/c/3/c3192390-1518-49fc-8716-f2c7a0384f39.webp?1789646811";
    }
    public Format PlayFormat{get;set;}
    public bool IsLegal(){
        int size=CardDao.GetCardsInCollection(Id).Count;
        if(PlayFormat.StrictSize&&size!=PlayFormat.DeckSize)return false;
        if(!PlayFormat.StrictSize&&size<PlayFormat.DeckSize)return false;
        if(CollectionsDao.ContainsBanned(Id,PlayFormat.Id)) return false;
        List<Card> premiers=CardDao.GetPremiers(Id);
        if(PlayFormat.PremierCard&&premiers.Count<PlayFormat.MinPremiers) return false;
        if(PlayFormat.PremierCard&&premiers.Count>PlayFormat.MaxPremiers)return false;
        if (PlayFormat.PremierCard && PlayFormat.EnforceColourIdentity){
            HashSet<Colours> colourIdentity=new HashSet<Colours>();
            foreach(Card prem in premiers) colourIdentity.UnionWith(prem.ColourIdentity);
        }
        return true;
    }
}
