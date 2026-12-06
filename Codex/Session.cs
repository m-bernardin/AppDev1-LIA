public class Session
{
    private static Session instance;
    public static Session Get(){
        if(instance==null)instance=new Session();
        return instance;
    }
    public int CurrentCollectionId{get; set;}
}
