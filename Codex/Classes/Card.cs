using System;
using System.Collections.Generic;

public class Card
{
    public string Id{get;set;}
    public string Name{get;set;}
    public string Type;
    public Queue<double> RecentPrices{get;set;}
    public string ArtUrl{get;set;}
    public Card(string id,string name,string type,Queue<double> recentPrices,string artUrl)
    {
        Id=id;
        Name=name;
        Type=type;
        RecentPrices=recentPrices;
        ArtUrl=artUrl;
    }

}