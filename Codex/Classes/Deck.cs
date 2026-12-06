public class Deck : CardCollection
{
    public Deck(int id, string name, string faceImageURL,Format playFormat) : base(id, name, faceImageURL)
    {
        PlayFormat=playFormat;
    }
    public Format PlayFormat{get;set;}
    
}