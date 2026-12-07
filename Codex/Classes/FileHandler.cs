using System;
using System.Reflection.Metadata;
using System.Threading;
using Codex.Classes;
using Microsoft.VisualBasic.FileIO;

public class FileHandler
{
    public static bool AddFromFile(string path)
    {
        using(TextFieldParser parser=new TextFieldParser(path))
            {
                parser.TextFieldType = FieldType.Delimited;
                parser.SetDelimiters(",");
                parser.ReadFields();
                while (!parser.EndOfData)
                {
                    Thread.Sleep(750);
                    string[] fields = parser.ReadFields();
                    Console.WriteLine(fields[0]);
                    for(int i = 0; i < int.Parse(fields[0]); i++)
                    {
                        Card card=ScryfallCall.CardNamed(fields[1]);
                        Console.WriteLine(card);
                        CardDao.AddCard(card);
                    }
                }
            }
        return true;
    }
}