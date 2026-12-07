using System;
using System.Security.Cryptography.X509Certificates;
using Avalonia.Controls;
using Microsoft.Data.Sqlite;

public class Database
{
    private static string source="Data Source=Codex.db";
    public static void Initialize()
    {
        try
        {
            using var connection=new SqliteConnection(source);
            connection.Open();
            using var createFormat=connection.CreateCommand();
            createFormat.CommandText=@"CREATE TABLE IF NOT EXISTS Formats(
                                        formatId INTEGER,
                                        name TEXT,
                                        deckSize INTEGER,
                                        enforceColourIdentity BOOLEAN,
                                        strictSize BOOLEAN,
                                        premierCard BOOLEAN,
                                        maxPremiers INTEGER,
                                        minPremiers INTEGER,

                                        CONSTRAINT PK_Formats PRIMARY KEY(formatId AUTOINCREMENT),
                                        CONSTRAINT CH_deckSize_positive CHECK(deckSize>=0)
                                    );
                                    ";
            createFormat.ExecuteNonQuery();
            using var createCatalogue=connection.CreateCommand();
            createCatalogue.CommandText="""
                        CREATE TABLE IF NOT EXISTS CataloguedCards(
                            cardId INTEGER,
                            dateAdded INTEGER,
                            initialPrice REAL,
                            scryfallUUID TEXT,
                            name TEXT,
                            manaCost TEXT,
                            imageAddress TEXT,
                            oracleText TEXT,
                            power INTEGER,
                            toughness INTEGER,
                            typeLine TEXT,
                            treatment TEXT,
                            setCode TEXT,
                            collectorCode INTEGER,
                            lastKnownPrice REAL,
                            flavourText TEXT,

                            CONSTRAINT PK_CataloguedCards PRIMARY KEY(cardId AUTOINCREMENT)
                        );

                    """;
            createCatalogue.ExecuteNonQuery();
            using var createBans=connection.CreateCommand();
            createBans.CommandText="""
                CREATE TABLE  IF NOT EXISTS Bans(
                    banId INTEGER,
                    formatId INTEGER,
                    cardId INTEGER,

                    CONSTRAINT PK_Bans PRIMARY KEY(banId AUTOINCREMENT),
                    CONSTRAINT FK_Bans_Formats FOREIGN KEY (formatId)
                        REFERENCES Formats(formatId) ON DELETE CASCADE,
                    CONSTRAINT FK_Bans_CataloguedCards FOREIGN KEY (cardId)
                        REFERENCES CataloguedCards(cardId)
                );
            """;
            createBans.ExecuteNonQuery();
            using var createCollections=connection.CreateCommand();
            createCollections.CommandText="""
                CREATE TABLE IF NOT EXISTS Collections(
                    collectionId INTEGER,
                    formatId INTEGER,
                    name TEXT,
                    type TEXT,
                    imageUrl TEXT,
                    CONSTRAINT PK_Collections PRIMARY KEY(collectionId),
                    CONSTRAINT FK_Collections_Formats FOREIGN KEY (formatId)
                        REFERENCES Formats(formatId)
                    );
                """;
            createCollections.ExecuteNonQuery();
            using var createLinks=connection.CreateCommand();
            createLinks.CommandText="""
                    CREATE TABLE IF NOT EXISTS CardLinks(
                        linkId INTEGER,
                        cardId INTEGER,
                        collectionId INTEGER,
                        premier BOOLEAN,

                        CONSTRAINT PK_CardLinks PRIMARY KEY(linkId AUTOINCREMENT),
                        CONSTRAINT FK_CardLinks_CataloguedCards FOREIGN KEY (cardId)
                            REFERENCES CataloguedCards(cardId) ON DELETE CASCADE,
                        CONSTRAINT FK_CardLinks_Collections FOREIGN KEY (collectionId)
                            REFERENCES Collections(collectionId) ON DELETE CASCADE
                    );

            """;
            createLinks.ExecuteNonQuery();
            //SAddDefaults();
        }catch(SqliteException e)
        {
            Console.WriteLine(e);
        }
    }
    private static void AddDefaults()
    {
        try
        {
            using var connection=new SqliteConnection(source);
            connection.Open();
            using var addFormat=connection.CreateCommand();
            addFormat.CommandText="INSERT INTO Formats(name,deckSize,enforceColourIdentity,strictSize,premierCard,maxPremiers,minPremiers) VALUES('commander',100,true,true,true,1,1),('standard',60,false,false,false,0,0),('modern',60,false,false,false,0,0);";
            addFormat.ExecuteNonQuery();
        }
        catch (SqliteException e)
        {
            Console.WriteLine(e);
        }
        try
        {
            using var connection=new SqliteConnection(source);
            connection.Open();
            using var addCollections=connection.CreateCommand();
            addCollections.CommandText="INSERT INTO Collections(name,type,imageUrl) VALUES('Collection','BINDER',''),('Wishlist','BINDER','')";
            addCollections.ExecuteNonQuery();
        }
        catch (SqliteException e)
        {
            Console.WriteLine(e);
        }
    }
    public static string GetDBSource()
    {
        return source;
    }
}