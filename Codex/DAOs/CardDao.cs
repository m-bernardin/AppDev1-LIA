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
}