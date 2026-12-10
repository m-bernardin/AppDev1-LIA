namespace Codex.Classes;
public class Binder : CardCollection{
    public Binder(int id, string name, string faceImageURL) : base(id, name, faceImageURL){
        if(FaceImageURL.Equals(""))FaceImageURL="https://cards.scryfall.io/small/front/c/3/c3192390-1518-49fc-8716-f2c7a0384f39.jpg";
    }
}
