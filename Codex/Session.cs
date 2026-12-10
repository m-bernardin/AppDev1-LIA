using System.Collections.Generic;

public class Session{
    private static Session instance;
    public static List<Card> OpenCards{get;set;}
    public static Session Get(){
        if(instance==null)instance=new Session();
        return instance;
    }
    private Session(){Get();}
    public int CurrentCollectionId{get; set;}
    public int CurrentCollectionType{get; set;}
}
