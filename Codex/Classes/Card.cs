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
    public Card(int id,int dateAdded,double initialPrice,string scryfallUUID,string name,string manaCost,string artUrl,string oracleText,int power,int toughness,
    string typeLine,string treatment,string setCode,string collectorCode,double lastKnownPrice,string flavourText)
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
    }
    override public String ToString()
    {
        return Name;
    }
}
