public class Deck : CardCollection
{
    public Deck(int id, string name, string faceImageURL,Format playFormat) : base(id, name, faceImageURL)
    {
        PlayFormat=playFormat;
        if(FaceImageURL.Equals(""))FaceImageURL="https://cards.scryfall.io/display/front/c/3/c3192390-1518-49fc-8716-f2c7a0384f39.webp?1789646811";
    }
    public Format PlayFormat{get;set;}
    
}