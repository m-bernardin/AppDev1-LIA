using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using Microsoft.Data.Sqlite;

public class CardDao
{
    public static List<Card> GetAllCards()
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards;";
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            using var getBans=connection.CreateCommand();
            getBans.CommandText="SELECT name FROM Formats WHERE FormatId IN(SELECT FormatId FROM Bans WHERE cardId=$id);";
            getBans.Parameters.AddWithValue("$id",reader.GetInt32(0));
            using var reader2=getBans.ExecuteReader();
            List<string> bans=new List<string>();
            while (reader2.Read())
            {
                bans.Add(reader2.GetString(0));
            }
            cards.Add(new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(6),reader.GetString(7),reader.GetInt32(8),reader.GetInt32(9),reader.GetString(10),
            reader.GetString(11),reader.GetString(12),reader.GetString(13),reader.GetDouble(14),reader.GetString(15),bans));
        }
        return cards;
    }
    public static List<Card> GetCardsInCollection(int id)
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards WHERE cardId IN(SELECT cardId FROM CardLinks WHERE collectionId=$id);";
        get.Parameters.AddWithValue("$id",id);
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            using var getBans=connection.CreateCommand();
            getBans.CommandText="SELECT name FROM Formats WHERE FormatId IN(SELECT FormatId FROM Bans WHERE cardId=$id);";
            getBans.Parameters.AddWithValue("$id",reader.GetInt32(0));
            using var reader2=getBans.ExecuteReader();
            List<string> bans=new List<string>();
            while (reader2.Read())
            {
                bans.Add(reader2.GetString(0));
            }
            cards.Add(new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(6),reader.GetString(7),reader.GetInt32(8),reader.GetInt32(9),reader.GetString(10),
            reader.GetString(11),reader.GetString(12),reader.GetString(13),reader.GetDouble(14),reader.GetString(15),bans));
        }
        return cards;
    }
    public static List<Card> getCardsFromCollectionByName(int id,string name)
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards WHERE cardId IN(SELECT cardId FROM CardLinks WHERE collectionId=$id) AND LOWER(name) LIKE $name;";
        get.Parameters.AddWithValue("$id",id);
        get.Parameters.AddWithValue("$name","%"+name.ToLower()+"%");
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            using var getBans=connection.CreateCommand();
            getBans.CommandText="SELECT name FROM Formats WHERE FormatId IN(SELECT FormatId FROM Bans WHERE cardId=$id);";
            getBans.Parameters.AddWithValue("$id",reader.GetInt32(0));
            using var reader2=getBans.ExecuteReader();
            List<string> bans=new List<string>();
            while (reader2.Read())
            {
                bans.Add(reader2.GetString(0));
            }
            cards.Add(new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(6),reader.GetString(7),reader.GetInt32(8),reader.GetInt32(9),reader.GetString(10),
            reader.GetString(11),reader.GetString(12),reader.GetString(13),reader.GetDouble(14),reader.GetString(15),bans));
        }
        return cards;
    }
    public static List<Card> getCardsFromCollectionByType(int id,string type)
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards WHERE cardId IN(SELECT cardId FROM CardLinks WHERE collectionId=$id) AND LOWER(typeLine) LIKE $type;";
        get.Parameters.AddWithValue("$id",id);
        get.Parameters.AddWithValue("$type","%"+type.ToLower()+"%");
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            using var getBans=connection.CreateCommand();
            getBans.CommandText="SELECT name FROM Formats WHERE FormatId IN(SELECT FormatId FROM Bans WHERE cardId=$id);";
            getBans.Parameters.AddWithValue("$id",reader.GetInt32(0));
            using var reader2=getBans.ExecuteReader();
            List<string> bans=new List<string>();
            while (reader2.Read())
            {
                bans.Add(reader2.GetString(0));
            }
            cards.Add(new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(6),reader.GetString(7),reader.GetInt32(8),reader.GetInt32(9),reader.GetString(10),
            reader.GetString(11),reader.GetString(12),reader.GetString(13),reader.GetDouble(14),reader.GetString(15),bans));
        }
        return cards;
    }
    public static List<Card> getCardsFromCollectionByOracle(int id,string oracle)
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards WHERE cardId IN(SELECT cardId FROM CardLinks WHERE collectionId=$id) AND LOWER(oracleText) LIKE $oracle;";
        get.Parameters.AddWithValue("$id",id);
        get.Parameters.AddWithValue("$oracle","%"+oracle.ToLower()+"%");
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            using var getBans=connection.CreateCommand();
            getBans.CommandText="SELECT name FROM Formats WHERE FormatId IN(SELECT FormatId FROM Bans WHERE cardId=$id);";
            getBans.Parameters.AddWithValue("$id",reader.GetInt32(0));
            using var reader2=getBans.ExecuteReader();
            List<string> bans=new List<string>();
            while (reader2.Read())
            {
                bans.Add(reader2.GetString(0));
            }
            cards.Add(new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(6),reader.GetString(7),reader.GetInt32(8),reader.GetInt32(9),reader.GetString(10),
            reader.GetString(11),reader.GetString(12),reader.GetString(13),reader.GetDouble(14),reader.GetString(15),bans));
        }
        return cards;
    }
    public static List<Card> GetCardsNotInCollection(int id)
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards WHERE cardId NOT IN(SELECT cardId FROM CardLinks WHERE collectionId=$id);";
        get.Parameters.AddWithValue("$id",id);
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            using var getBans=connection.CreateCommand();
            getBans.CommandText="SELECT name FROM Formats WHERE FormatId IN(SELECT FormatId FROM Bans WHERE cardId=$id);";
            getBans.Parameters.AddWithValue("$id",reader.GetInt32(0));
            using var reader2=getBans.ExecuteReader();
            List<string> bans=new List<string>();
            while (reader2.Read())
            {
                bans.Add(reader2.GetString(0));
            }
            cards.Add(new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(6),reader.GetString(7),reader.GetInt32(8),reader.GetInt32(9),reader.GetString(10),
            reader.GetString(11),reader.GetString(12),reader.GetString(13),reader.GetDouble(14),reader.GetString(15),bans));
        }
        return cards;
    }
    public static Card GetFirstCardWithName(string name)
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards WHERE name=$name";
        get.Parameters.AddWithValue("$name",name);
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            using var getBans=connection.CreateCommand();
            getBans.CommandText="SELECT name FROM Formats WHERE FormatId IN(SELECT FormatId FROM Bans WHERE cardId=$id);";
            getBans.Parameters.AddWithValue("$id",reader.GetInt32(0));
            using var reader2=getBans.ExecuteReader();
            List<string> bans=new List<string>();
            while (reader2.Read())
            {
                bans.Add(reader2.GetString(0));
            }
            return new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(6),reader.GetString(7),reader.GetInt32(8),reader.GetInt32(9),reader.GetString(10),
            reader.GetString(11),reader.GetString(12),reader.GetString(13),reader.GetDouble(14),reader.GetString(15),bans);
        }
        return null;
    }
    public static bool AddCard(Card card)
    {
        if(card==null)return false;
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
            if(card.ManaCost==null)card.ManaCost="";
            add.Parameters.AddWithValue("$manaCost",card.ManaCost);
            add.Parameters.AddWithValue("$imageAddress",card.ArtUrl);
            if(card.OracleText==null)card.OracleText="";
            add.Parameters.AddWithValue("$oracleText",card.OracleText);
            add.Parameters.AddWithValue("$power",card.Power);
            add.Parameters.AddWithValue("$toughness",card.Toughness);
            add.Parameters.AddWithValue("$typeLine",card.TypeLine);
            add.Parameters.AddWithValue("$treatment",card.Treatment);
            add.Parameters.AddWithValue("$setCode",card.SetCode);
            if(card.CollectorCode==null)card.CollectorCode="";
            add.Parameters.AddWithValue("$collectorCode",card.CollectorCode);
            add.Parameters.AddWithValue("$lastKnownPrice",card.LastKnownPrice);
            if(card.FlavourText==null)card.FlavourText="";
            add.Parameters.AddWithValue("$flavourText",card.FlavourText);
            add.ExecuteNonQuery();
            using var getFormats=connection.CreateCommand();
            getFormats.CommandText="SELECT formatId,name FROM Formats;";
            using var reader=getFormats.ExecuteReader();
            while (reader.Read())
            {
                if (card.Bans.Contains(reader.GetString(1)))
                {
                    using var getId=connection.CreateCommand();
                    getId.CommandText="SELECT last_insert_rowid() FROM CataloguedCards;";
                    int id=Convert.ToInt32(getId.ExecuteScalar());
                    using var ban=connection.CreateCommand();
                    ban.CommandText="INSERT INTO Bans(cardId,formatId) VALUES($cardId,$formatId);";
                    ban.Parameters.AddWithValue("$cardId",id);
                    ban.Parameters.AddWithValue("$formatId",reader.GetInt32(0));
                    ban.ExecuteNonQuery();
                }
            }
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static bool DeleteCard(int id)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var del=connection.CreateCommand();
            del.CommandText="DELETE CataloguedCards WHERE cardId=$cardId;";
            del.Parameters.AddWithValue("$id",id);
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
            del.Parameters.AddWithValue("$cardId",card.Id);
            del.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static List<Card> GetPremiers(int id)
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM CataloguedCards WHERE cardId IN(SELECT cardId FROM CardLinks WHERE collectionId=$id AND premier=true);";
        get.Parameters.AddWithValue("$id",id);
        using var reader=get.ExecuteReader();
        List<Card> cards=new List<Card>();
        while (reader.Read())
        {
            using var getBans=connection.CreateCommand();
            getBans.CommandText="SELECT name FROM Formats WHERE FormatId IN(SELECT FormatId FROM Bans WHERE cardId=$id);";
            getBans.Parameters.AddWithValue("$id",reader.GetInt32(0));
            using var reader2=getBans.ExecuteReader();
            List<string> bans=new List<string>();
            while (reader2.Read())
            {
                bans.Add(reader2.GetString(0));
            }
            cards.Add(new Card(reader.GetInt32(0),reader.GetInt32(1),reader.GetDouble(2),reader.GetString(3),reader.GetString(4),
            reader.GetString(5),reader.GetString(6),reader.GetString(7),reader.GetInt32(8),reader.GetInt32(9),reader.GetString(10),
            reader.GetString(11),reader.GetString(12),reader.GetString(13),reader.GetDouble(14),reader.GetString(15),bans));
        }
        return cards;
    }
}