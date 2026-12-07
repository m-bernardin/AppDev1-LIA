using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

public class Card
{
    public int Id{get;set;}
    public int DateAdded{get;set;}
    public double InitialPrice{get;set;}
    public string ScryfallUUID{get;set;}
    public string Name{get;set;}
    public string ManaCost{get;set;}
    public string ArtUrl{get;set;}
    public string OracleText{get;set;}
    public int Power{get;set;}
    public int Toughness{get;set;}
    public string TypeLine{get;set;}
    public string Treatment{get;set;}
    public string SetCode{get;set;}
    public string CollectorCode{get;set;}
    public double LastKnownPrice{get;set;}
    public string FlavourText{get;set;}
    public double PriceChange{
        get{
            return InitialPrice-LastKnownPrice;
        }
    }
    public double PriceChangePercentage{
        get{
            return LastKnownPrice*100/InitialPrice;
        }
    }
    public List<Colours> ColourIdentity{get;set;} 
    public List<string> Bans{get;set;}
    public Card(int id,int dateAdded,double initialPrice,string scryfallUUID,string name,string manaCost,string artUrl,string oracleText,int power,int toughness,
    string typeLine,string treatment,string setCode,string collectorCode,double lastKnownPrice,string flavourText,List<string> bans)
    {
        Id=id;
        DateAdded=dateAdded;
        InitialPrice=initialPrice;
        ScryfallUUID=scryfallUUID;
        Name=name;
        ManaCost=manaCost;
        ArtUrl=artUrl;
        OracleText=oracleText;
        Power=power;
        Toughness=toughness;
        TypeLine=typeLine;
        Treatment=treatment;
        SetCode=setCode;
        CollectorCode=collectorCode;
        LastKnownPrice=lastKnownPrice;
        FlavourText=flavourText;
        Bans=bans;
        ColourIdentity=findColours();
    }
    private List<Colours>findColours()
    {
        List<Colours> colours=new List<Colours>();
        if(ManaCost.Contains("{G}")||OracleText.Contains("{G}"))colours.Add(Colours.GREEN);
        if(ManaCost.Contains("{R}")||OracleText.Contains("{R}"))colours.Add(Colours.RED);
        if(ManaCost.Contains("{B}")||OracleText.Contains("{B}"))colours.Add(Colours.BLACK);
        if(ManaCost.Contains("{U}")||OracleText.Contains("{U}"))colours.Add(Colours.BLUE);
        if(ManaCost.Contains("{W}")||OracleText.Contains("{W}"))colours.Add(Colours.WHITE);
        return colours;
    }
    override public string ToString()
    {
        return $"Card: {Id} {Name} ({ManaCost})\n{TypeLine}\n{OracleText}\nPower/Toughness: {Power}/{Toughness}\nSet: {SetCode} Collector Number: {CollectorCode}\nOriginal Price: ${InitialPrice}\nLast Known Price: ${LastKnownPrice}\nBans: {String.Join(", ",Bans)} artUrl: {ArtUrl}\n treatment: {Treatment}\nFlavour Text: {FlavourText}";
    }
}
