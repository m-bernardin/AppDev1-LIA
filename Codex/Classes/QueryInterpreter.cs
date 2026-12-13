namespace Codex.Classes;
using System;
using System.Collections.Generic;
using Codex.DAOs;

public class QueryInterpreter{
    public static List<Card> Search(int id,string search){
        if(!search.Contains(":"))return CardDao.getCardsFromCollectionByName(id,search);
        else{
            string[] searches=search.Split(':');
            if(searches[0].Equals("o")) return CardDao.getCardsFromCollectionByOracle(id,searches[1]);
            if(searches[0].Equals("t")) return CardDao.getCardsFromCollectionByType(id,searches[1]);
            return new List<Card>();
        }
    }
}
