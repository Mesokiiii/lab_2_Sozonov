using WpfLabApp.Models.Personalization;

namespace WpfLabApp.Services.Interfaces;

/// <summary>
/// Сервис динамической локализации интерфейса приложения (WPF ResourceDictionary).
/// </summary>
public interface ILocalizationService
{
    IReadOnlyList<LanguageOption> AvailableLanguages { get; }
    LanguageOption CurrentLanguage { get; }
    string CurrentCultureCode { get; }
    event Action<LanguageOption>? LanguageChanged;

    void SetLanguage(string cultureCode);
    void SetLanguage(LanguageOption language);
    string GetString(string key, string? fallback = null);
    string Format(string key, params object[] args);
}
