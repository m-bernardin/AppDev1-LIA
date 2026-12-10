using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using LangResources=Codex.Lang.Resources;
namespace Codex.Lang;
public class LocalizationService : ObservableObject{
    public string this[string key] =>
        LangResources.ResourceManager.GetString(
            key,
            LangResources.Culture
        ) ?? key;
    public void SwitchCulture(CultureInfo culture){
        LangResources.Culture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        OnPropertyChanged("Item[]");    
    }
}
