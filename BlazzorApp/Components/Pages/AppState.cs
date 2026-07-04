namespace BlazzorApp.Components.Pages;

public class AppState
{
    public bool IsLoggedIn { get; set; } = false;
    public string CurrentUser { get; set; } = "Administrator";
        
    // Нигоҳдории ҳолати Тема (false = Dark Mode, true = Light Mode)
    public bool IsLightMode { get; set; } = false;
    
    // Нигоҳдории забони ҷорӣ
    public string CurrentLanguage { get; set; } = "English";

    // Ҳодиса барои огоҳ кардани саҳифаҳо ҳангоми тағйирот
    public event Action? OnChange;

    public void ToggleTheme()
    {
        IsLightMode = !IsLightMode;
        NotifyStateChanged();
    }

    public void ChangeLanguage(string lang)
    {
        CurrentLanguage = lang;
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}