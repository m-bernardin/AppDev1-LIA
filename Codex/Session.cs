using System.Collections.Generic;

public class Session
{
    private static Session instance;
    public List<Card> OpenCards{get;set;}
    public static Session Get(){
        if(instance==null)instance=new Session();
        return instance;
    }
    public int CurrentCollectionId{get; set;}
    public int CurrentCollectionType{get; set;}
}
