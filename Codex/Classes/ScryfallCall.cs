using System;
using System.Collections.Generic;
using System.Globalization;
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
    private static List<Card> ConvertFromJSON(string json)
    {
        ScryfallList list=JsonSerializer.Deserialize<ScryfallList>(json);
        List<Card> cards=new List<Card>();
        foreach (ScryfallCard card in list.Data)
        {
            cards.Add(new Card(0,0,double.Parse(card.Prices.USD,CultureInfo.InvariantCulture),card.Id,card.Name,card.ManaCost,card.ImageUris.PNG,card.OracleText,int.Parse(card.Power),int.Parse(card.Toughness),
            card.TypeLine,"",card.SetCode,card.CollectorCode,Double.Parse(card.Prices.USD),card.FlavorText));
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
}