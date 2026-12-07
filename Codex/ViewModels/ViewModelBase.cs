using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Codex.ViewModels;

public abstract class ViewModelBase : ObservableObject{
    protected static async Task LoadImage(string url,Image output){
        using var client = new HttpClient();
        var bytes = await client.GetByteArrayAsync(url);
        using var stream = new MemoryStream(bytes);
        output.Source=new Bitmap(stream);
    }
}
