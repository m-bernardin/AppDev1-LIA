using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

public class CollectionsDao {
    public static List<Binder> GetBinders()
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM Collections WHERE type='BINDER';";
        using var reader=get.ExecuteReader();
        List<Binder> binders=new List<Binder>();
        while (reader.Read())
        {
            binders.Add(new Binder(reader.GetInt32(0),reader.GetString(2),reader.GetString(3)));
        }
        return binders;
    }
    public static bool AddBinder(Binder binder)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var add=connection.CreateCommand();
            add.CommandText="INSERT INTO Collections(name,type,imageUrl) VALUES($name,'BINDER',$imageUrl);";
            add.Parameters.AddWithValue("$name",binder.Name);
            add.Parameters.AddWithValue("$imageUrl",binder.FaceImageURL);
            add.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static bool RemoveCollection(int id)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var del=connection.CreateCommand();
            del.CommandText="DELETE FROM Collections WHERE collectionId=$id;";
            del.Parameters.AddWithValue("$name",id);
            del.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static bool UpdateBinder(Binder binder)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var add=connection.CreateCommand();
            add.CommandText="UPDATE Collections SET name=$name,imageUrl=$imageUrl;";
            add.Parameters.AddWithValue("$name",binder.Name);
            add.Parameters.AddWithValue("$imageUrl",binder.FaceImageURL);
            add.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static List<Deck> GetDecks()
    {
        using var connection= new SqliteConnection(Database.GetDBSource());
        connection.Open();
        using var get=connection.CreateCommand();
        get.CommandText="SELECT * FROM Collections WHERE type='DECK';";
        using var reader=get.ExecuteReader();
        List<Deck> decks=new List<Deck>();
        while (reader.Read())
        {
            using var getFormat=connection.CreateCommand();
            getFormat.CommandText="SELECT * FROM Formats WHERE formatId=$formatId;";
            getFormat.Parameters.AddWithValue("$formatId",reader.GetInt32(1));
            using var reader2=getFormat.ExecuteReader();
            reader2.Read();
            Format format=new Format(reader2.GetInt32(0),reader2.GetString(1),reader2.GetInt32(2),reader2.GetBoolean(3),reader2.GetBoolean(4),reader2.GetBoolean(5),reader2.GetInt32(6),reader2.GetInt32(7));
            decks.Add(new Deck(reader.GetInt32(0),reader.GetString(2),reader.GetString(4),format));
        }
        return decks;
    }
    public static bool AddDeck(Deck deck)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var add=connection.CreateCommand();
            add.CommandText="INSERT INTO Collections(formatId,name,type,imageUrl) VALUES($formatId,$name,'DECK',$imageUrl);";
            add.Parameters.AddWithValue("$formatId",deck.PlayFormat.Id);
            add.Parameters.AddWithValue("$name",deck.Name);
            add.Parameters.AddWithValue("$imageUrl",deck.FaceImageURL);
            add.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static bool UpdateDeck(Deck deck)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var add=connection.CreateCommand();
            add.CommandText="UPDATE Collections SET formatId=$formatId,name=$name,imageUrl=$imageUrl;";
            add.Parameters.AddWithValue("$format",deck.PlayFormat.Id);
            add.Parameters.AddWithValue("$name",deck.Name);
            add.Parameters.AddWithValue("$imageUrl",deck.FaceImageURL);
            add.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static bool AddCardToCollection(int cardId,int collectionId,bool premier)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var foreignKey=connection.CreateCommand();
            foreignKey.CommandText="PRAGMA foreign_keys = 1;";
            foreignKey.ExecuteNonQuery();
            using var add=connection.CreateCommand();
            add.CommandText="INSERT INTO CardLinks(cardId,collectionId,premier) VALUES($cardId,$collectionId,$premier);";
            add.Parameters.AddWithValue("$cardId",cardId);
            add.Parameters.AddWithValue("$collectionId",collectionId);
            add.Parameters.AddWithValue("$premier",premier);
            Console.WriteLine(add.CommandText);
            Console.WriteLine(add.Parameters[0].Value);
            Console.WriteLine(add.Parameters[1].Value);
            add.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static bool RemoveCardFromCollection(int cardId,int collectionId)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var add=connection.CreateCommand();
            add.CommandText="DELETE CardLinks WHERE cardId=$cardId AND collectionId=$collectionId;";
            add.Parameters.AddWithValue("$cardId",cardId);
            add.Parameters.AddWithValue("$collectionId",collectionId);
            add.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
    public static bool UpdatePremier(Card card,CardCollection collection,bool premier)
    {
        try
        {
            using var connection= new SqliteConnection(Database.GetDBSource());
            connection.Open();
            using var add=connection.CreateCommand();
            add.CommandText="UPDATE CardLinks SET premier=$premier WHERE cardId=$cardId AND collectionId=$collectionId;";
            add.Parameters.AddWithValue("$cardId",card.Id);
            add.Parameters.AddWithValue("$collectionId",collection.Id);
            add.Parameters.AddWithValue("$premier",premier);
            add.ExecuteNonQuery();
            return true;
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
            return false;
        }
    }
}
