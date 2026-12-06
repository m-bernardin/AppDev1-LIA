using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using RestSharp;
namespace Codex.Classes;
public class ScryfallCall
{
    /*public static List<Card> SearchCards(string query)
    {
        var client=new RestClient("https://api.scryfall.com");
        var request=new RestRequest("cards/search");
        request.AddParameter("q",query);
        var response=client.Execute(request);
        if (response.StatusCode == System.Net.HttpStatusCode.OK)
        {
            Console.WriteLine(ConvertFromJSON(response.Content));
            return new List<Card>();
        }
        return new List<Card>();
    }
    private static List<Card> ConvertFromJSON(string json)
    {
        
    }
    private class ScryfallList
    {
        public data{get;set;}
    }*/
}