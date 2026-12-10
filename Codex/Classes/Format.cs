namespace Codex.Classes;
public class Format{
    public int Id{get;set;}
    public string Name{get;set;}
    public int DeckSize{get;set;}
    public bool EnforceColourIdentity{get;set;}
    public bool StrictSize{get;set;}
    public bool PremierCard{get;set;}
    public int MaxPremiers{get;set;}
    public int MinPremiers{get;set;}
    public Format(int id,string name,int size,bool enforceColourIdentity,bool strictSize,bool premierCard,int maxPremiers,int minPremiers){
        Id=id;
        Name=name;
        DeckSize=size;
        EnforceColourIdentity=enforceColourIdentity;
        StrictSize=strictSize;
        PremierCard=premierCard;
        MaxPremiers=maxPremiers;
        MinPremiers=minPremiers;
    }
    public override string ToString(){
        return Name;
    }
}
