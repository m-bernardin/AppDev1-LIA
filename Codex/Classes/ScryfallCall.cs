using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using RestSharp;
namespace Codex.Classes;
public class ScryfallCall
{
    public static List<Card> SearchCards(string query)
    {
        var client=new RestClient("https://api.scryfall.com");
        var request=new RestRequest("cards/search");
        request.AddParameter("q",query);
        var response=client.Execute(request);
        if (response.StatusCode == System.Net.HttpStatusCode.OK)
        {
            return ConvertFromJSON(response.Content);       
        }
        return new List<Card>();
    }
    public static Card CardNamed(string query)
    {
        var client=new RestClient("https://api.scryfall.com");
        var request=new RestRequest("cards/named");
        request.AddParameter("exact",query);
        var response=client.Execute(request);
        if (response.StatusCode == System.Net.HttpStatusCode.OK)
        {
            return ConvertCardFromJSON(response.Content);       
        }
        return null;
    }
    private static Card ConvertCardFromJSON(string json)
    {
        ScryfallCard card=JsonSerializer.Deserialize<ScryfallCard>(json);
            int toughness=card.Power!=null&&card.Power!="*"&&card.Power!="X"?int.Parse(card.Power):-1;
            int power=card.Toughness!=null&&card.Toughness!="*"&&card.Toughness!="X"?int.Parse(card.Toughness):-1;
            if(card.Prices.USD==null)card.Prices.USD="0.0";
            if(card.ManaCost==null) card.ManaCost="";
            if(card.OracleText==null)card.OracleText="";
            string pngUrl;
            if(card.ImageUris==null)pngUrl="https://c1.scryfall.com/file/scryfall-cards/normal/front/0/0/00e7f3d5-9b8a-4f2e-8c6b-1a2e5d3f4e5f.png?1562890707";
            else pngUrl=card.ImageUris.PNG;
            List<string> bans=new List<string>();
            if(card.Legalities.Modern.Equals("not_legal"))bans.Add("modern");
            if(card.Legalities.Commander.Equals("not_legal"))bans.Add("commander");
            if(card.Legalities.Standard.Equals("not_legal"))bans.Add("standard");
            if(card.Legalities.Pauper.Equals("not_legal"))bans.Add("pauper");
            return new Card(0,0,Double.Parse(card.Prices.USD,CultureInfo.InvariantCulture),card.Id,card.Name,card.ManaCost,pngUrl,card.OracleText,power,toughness,
            card.TypeLine,"",card.SetCode,card.CollectorCode,Double.Parse(card.Prices.USD,CultureInfo.InvariantCulture),card.FlavorText,bans);
    }
    private static List<Card> ConvertFromJSON(string json)
    {
        ScryfallList list=JsonSerializer.Deserialize<ScryfallList>(json);
        List<Card> cards=new List<Card>();
        foreach (ScryfallCard card in list.Data)
        {
            int toughness=card.Power!=null&&card.Power!="*"&&card.Power!="X"?int.Parse(card.Power):-1;
            int power=card.Toughness!=null&&card.Toughness!="*"&&card.Toughness!="X"?int.Parse(card.Toughness):-1;
            if(card.Prices.USD==null)card.Prices.USD="0.0";
            if(card.ManaCost==null) card.ManaCost="";
            if(card.OracleText==null)card.OracleText="";
            string pngUrl;
            if(card.ImageUris==null)pngUrl="https://c1.scryfall.com/file/scryfall-cards/normal/front/0/0/00e7f3d5-9b8a-4f2e-8c6b-1a2e5d3f4e5f.png?1562890707";
            else pngUrl=card.ImageUris.PNG;
            List<string> bans=new List<string>();
            if(card.Legalities.Modern.Equals("not_legal"))bans.Add("modern");
            if(card.Legalities.Commander.Equals("not_legal"))bans.Add("commander");
            if(card.Legalities.Standard.Equals("not_legal"))bans.Add("standard");
            if(card.Legalities.Pauper.Equals("not_legal"))bans.Add("pauper");
            cards.Add(new Card(0,0,Double.Parse(card.Prices.USD,CultureInfo.InvariantCulture),card.Id,card.Name,card.ManaCost,pngUrl,card.OracleText,power,toughness,
            card.TypeLine,"",card.SetCode,card.CollectorCode,Double.Parse(card.Prices.USD,CultureInfo.InvariantCulture),card.FlavorText,bans));
        }
        return cards;
    }
    private class ScryfallList
    {
        [JsonPropertyName("data")]
        public List<ScryfallCard> Data{get;set;}
    }
    private class ScryfallCard
    {
        [JsonPropertyName("id")]
        public string Id{get;set;}
        [JsonPropertyName("name")]
        public string Name{get;set;}
        [JsonPropertyName("mana_cost")]
        public string ManaCost{get;set;}
        [JsonPropertyName("image_uris")]
        public ScryfallImageUris ImageUris{get;set;}
        [JsonPropertyName("oracle_text")]
        public string OracleText{get;set;}
        [JsonPropertyName("power")]
        public string Power{get;set;}
        [JsonPropertyName("toughness")]
        public string Toughness{get;set;}
        [JsonPropertyName("type_line")]
        public string TypeLine{get;set;}
        [JsonPropertyName("set")]
        public string SetCode{get;set;}
        [JsonPropertyName("collector_number")]
        public string CollectorCode{get;set;}
        [JsonPropertyName("flavor_text")]
        public string FlavorText{get;set;}
        [JsonPropertyName("prices")]
        public ScryfallPrice Prices{get;set;}
        [JsonPropertyName("legalities")]
        public ScryfallLegality Legalities{get;set;}
    }
    private class ScryfallPrice
    {
        [JsonPropertyName("usd")]
        public string USD{get;set;}
        [JsonPropertyName("usd_foil")]
        public string USDFoil{get;set;}
        [JsonPropertyName("eur")]
        public string EUR{get;set;}
        [JsonPropertyName("tix")]
        public string TIX{get;set;}
    }
    private class ScryfallImageUris
    {
        [JsonPropertyName("small")]
        public string Small{get;set;}
        [JsonPropertyName("normal")]
        public string Normal{get;set;}
        [JsonPropertyName("large")]
        public string Large{get;set;}
        [JsonPropertyName("png")]
        public string PNG{get;set;}
        [JsonPropertyName("art_crop")]
        public string ArtCrop{get;set;}
        [JsonPropertyName("border_crop")]
        public string BorderCrop{get;set;}
    }
    private class ScryfallLegality
    {
        [JsonPropertyName("standard")]
        public string Standard{get;set;}
        [JsonPropertyName("future")]
        public string Future{get;set;}
        [JsonPropertyName("historic")]
        public string Historic{get;set;}
        [JsonPropertyName("gladiator")]
        public string Gladiator{get;set;}
        [JsonPropertyName("pioneer")]
        public string Pioneer{get;set;}
        [JsonPropertyName("modern")]
        public string Modern{get;set;}
        [JsonPropertyName("legacy")]
        public string Legacy{get;set;}
        [JsonPropertyName("pauper")]
        public string Pauper{get;set;}
        [JsonPropertyName("vintage")]
        public string Vintage{get;set;}
        [JsonPropertyName("penny")]
        public string Penny{get;set;}
        [JsonPropertyName("commander")]
        public string Commander{get;set;}
        [JsonPropertyName("brawl")]
        public string Brawl{get;set;}
        [JsonPropertyName("historicbrawl")]
        public string HistoricBrawl{get;set;}
        [JsonPropertyName("alchemy")]
        public string Alchemy{get;set;}
    }
}