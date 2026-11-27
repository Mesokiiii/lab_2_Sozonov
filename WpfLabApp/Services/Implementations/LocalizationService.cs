using System.Globalization;
using System.Windows;
using WpfLabApp.Common;
using WpfLabApp.Models.Personalization;
using WpfLabApp.Services.Interfaces;

namespace WpfLabApp.Services.Implementations;

/// <summary>
/// Синглтон-сервис динамического переключения языков приложения во время выполнения.
/// Подменяет языковой ResourceDictionary в Application.Current.Resources.MergedDictionaries
/// и уведомляет ViewModels через событие LanguageChanged.
/// </summary>
public class LocalizationService : ObservableObject, ILocalizationService
{
    private const string LangDictionaryMarker = "/Localization/Lang.";
    private const string LangUriTemplate = "pack://application:,,,/WpfLabResources;component/Localization/Lang.{0}.xaml";

    private static LocalizationService? _instance;
    public static LocalizationService Instance => _instance ??= new LocalizationService();

    private LanguageOption _currentLanguage;

    public IReadOnlyList<LanguageOption> AvailableLanguages { get; } = new List<LanguageOption>
    {
        new("Русский (ru-RU)", "Русский", "ru-RU", "🇷🇺"),
        new("English (en-US)", "English", "en-US", "🇺🇸"),
        new("Deutsch (de-DE)", "Deutsch", "de-DE", "🇩🇪"),
        new("Español (es-ES)", "Español", "es-ES", "🇪🇸"),
        new("Français (fr-FR)", "Français", "fr-FR", "🇫🇷")
    };

    public LanguageOption CurrentLanguage
    {
        get => _currentLanguage;
        private set
        {
            if (SetProperty(ref _currentLanguage, value))
            {
                OnPropertyChanged(nameof(CurrentCultureCode));
            }
        }
    }

    public string CurrentCultureCode => CurrentLanguage.CultureCode;

    public event Action<LanguageOption>? LanguageChanged;

    private LocalizationService()
    {
        _currentLanguage = AvailableLanguages[0];
    }

    public void SetLanguage(LanguageOption language)
    {
        if (language == null) return;
        SetLanguage(language.CultureCode);
    }

    public void SetLanguage(string cultureCode)
    {
        if (string.IsNullOrWhiteSpace(cultureCode)) return;

        var target = AvailableLanguages.FirstOrDefault(
            l => string.Equals(l.CultureCode, cultureCode, StringComparison.OrdinalIgnoreCase));
        if (target == null) return;

        if (string.Equals(_currentLanguage.CultureCode, target.CultureCode, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        ApplyLanguageDictionary(target.CultureCode);

        try
        {
            var culture = new CultureInfo(target.CultureCode);
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
        }
        catch
        {
            // Игнорируем возможную ошибку культуры на нестандартной ОС
        }

        CurrentLanguage = target;
        LanguageChanged?.Invoke(target);
    }

    public string GetString(string key, string? fallback = null)
    {
        if (Application.Current?.TryFindResource(key) is string found)
        {
            return found;
        }

        return fallback ?? key;
    }

    public string Format(string key, params object[] args)
    {
        var template = GetString(key);
        try
        {
            return string.Format(CultureInfo.CurrentUICulture, template, args);
        }
        catch
        {
            return template;
        }
    }

    private static void ApplyLanguageDictionary(string cultureCode)
    {
        var app = Application.Current;
        if (app == null) return;

        var merged = app.Resources.MergedDictionaries;
        var newDict = new ResourceDictionary
        {
            Source = new Uri(string.Format(CultureInfo.InvariantCulture, LangUriTemplate, cultureCode), UriKind.Absolute)
        };

        int existingIndex = -1;
        for (int i = 0; i < merged.Count; i++)
        {
            var src = merged[i].Source?.OriginalString;
            if (src != null && src.Contains(LangDictionaryMarker, StringComparison.OrdinalIgnoreCase))
            {
                existingIndex = i;
                break;
            }
        }

        if (existingIndex >= 0)
        {
            merged[existingIndex] = newDict;
        }
        else
        {
            merged.Add(newDict);
        }
    }
}
