using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

public class CardDao
{
    public static List<Card> GetCardsInCollection(CardCollection collection)
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards WHERE cardId IN(SELECT cardId FROM CardLinks WHERE collectionId=$id);";
        get.Parameters.AddWithValue("$id",collection.Id);
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            cards.Add(new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(5),reader.GetString(6),reader.GetInt32(7),reader.GetInt32(8),reader.GetString(9),
            reader.GetString(10),reader.GetString(11),reader.GetString(12),reader.GetDouble(13),reader.GetString(14)));
        }
        return cards;
    }
    public static List<Card> GetCardsNotInCollection(CardCollection collection)
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards WHERE cardId NOT IN(SELECT cardId FROM CardLinks WHERE collectionId=$id);";
        get.Parameters.AddWithValue("$id",collection.Id);
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            cards.Add(new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(5),reader.GetString(6),reader.GetInt32(7),reader.GetInt32(8),reader.GetString(9),
            reader.GetString(10),reader.GetString(11),reader.GetString(12),reader.GetDouble(13),reader.GetString(14)));
        }
        return cards;
    }
    public static bool AddCard(Card card)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var add=connection.CreateCommand();
            add.CommandText="INSERT INTO CataloguedCards(dateAdded,initialPrice,scryfallUUID,name,manaCost,imageAddress,oracleText,power,toughness,typeLine,treatment,setCode,collectorCode,lastKnownPrice,flavourText) VALUES($dateAdded,$initialPrice,$scryfallUUID,$name,$manaCost,$imageAddress,$oracleText,$power,$toughness,$typeLine,$treatment,$setCode,$collectorCode,$lastKnownPrice,$flavourText);";
            add.Parameters.AddWithValue("$dateAdded",card.DateAdded);
            add.Parameters.AddWithValue("$initialPrice",card.InitialPrice);
            add.Parameters.AddWithValue("$scryfallUUID",card.ScryfallUUID);
            add.Parameters.AddWithValue("$name",card.Name);
            add.Parameters.AddWithValue("$manaCost",card.ManaCost);
            add.Parameters.AddWithValue("$imageAddress",card.ArtUrl);
            add.Parameters.AddWithValue("$oracleText",card.OracleText);
            add.Parameters.AddWithValue("$power",card.Power);
            add.Parameters.AddWithValue("$toughness",card.Toughness);
            add.Parameters.AddWithValue("$typeLine",card.TypeLine);
            add.Parameters.AddWithValue("$treatment",card.Treatment);
            add.Parameters.AddWithValue("$setCode",card.SetCode);
            add.Parameters.AddWithValue("$collectorCode",card.CollectorCode);
            add.Parameters.AddWithValue("$lastKnownPrice",card.LastKnownPrice);
            add.Parameters.AddWithValue("$flavourText",card.FlavourText);
            add.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static bool DeleteCard(Card card)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var del=connection.CreateCommand();
            del.CommandText="DELETE CataloguedCards WHERE cardId=$cardId;";
            del.Parameters.AddWithValue("$id",card.Id);
            del.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static bool UpdatePrice(Card card)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var del=connection.CreateCommand();
            del.CommandText="UPDATE CataloguedCards SET lastKnownPrice=$price WHERE cardId=$cardId;";
            del.Parameters.AddWithValue("$price",card.LastKnownPrice);
            del.Parameters.AddWithValue("$id",card.Id);
            del.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
}