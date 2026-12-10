namespace Codex.Classes;
public abstract class CardCollection{
    public int Id{get;set;}
    public string Name{get;set;}
    public string FaceImageURL{get;set;}
    public CardCollection(int id,string name,string faceImageURL){
        Id=id;
        Name=name;
        FaceImageURL=faceImageURL;
    }
}
