using System.Globalization;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using WpfLabApp.Common;
using WpfLabApp.Models.Personalization;
using WpfLabApp.Services.Interfaces;

namespace WpfLabApp.Services.Implementations;

/// <summary>
/// Синглтон-сервис динамического переключения тем оформления и шрифта приложения во время выполнения.
/// Подменяет цветовой ResourceDictionary в Application.Current.Resources.MergedDictionaries
/// и уведомляет ViewModels через события ThemeChanged / FontChanged.
/// </summary>
public class ThemeService : ObservableObject, IThemeService
{
    private const string ThemeDictionaryMarker = "/Theme/Theme.";
    private const string ThemeUriTemplate = "pack://application:,,,/WpfLabResources;component/Theme/Theme.{0}.xaml";

    private static ThemeService? _instance;
    public static ThemeService Instance => _instance ??= new ThemeService();

    private ThemeOption _currentTheme;
    private string _resolvedThemeCode = "DarkSlate";
    private FontFamily _currentFontFamily = new("Segoe UI");

    public IReadOnlyList<ThemeOption> AvailableThemes { get; }

    public ThemeOption CurrentTheme
    {
        get => _currentTheme;
        private set
        {
            if (SetProperty(ref _currentTheme, value))
            {
                OnPropertyChanged(nameof(ResolvedThemeCode));
            }
        }
    }

    public string ResolvedThemeCode
    {
        get => _resolvedThemeCode;
        private set => SetProperty(ref _resolvedThemeCode, value);
    }

    public FontFamily CurrentFontFamily
    {
        get => _currentFontFamily;
        private set => SetProperty(ref _currentFontFamily, value);
    }

    public event Action<ThemeOption>? ThemeChanged;
    public event Action<FontFamily>? FontChanged;

    private ThemeService()
    {
        AvailableThemes = new List<ThemeOption>
        {
            new("Main_ThemeDark", "Тёмная (Dark Slate)", "Современная глубокая тёмная палитра Slate", "#0F172A", "#3B82F6", "DarkSlate"),
            new("Main_ThemeLight", "Светлая (Modern Light)", "Чистая светлая корпоративная тема", "#F8FAFC", "#2563EB", "Light"),
            new("Main_ThemeCyberpunk", "Киберпанк (Neon)", "Высококонтрастная неоновая палитра", "#070712", "#EC4899", "Cyberpunk"),
            new("Main_ThemeSystem", "Системная", "Автоматическое следование настройкам Windows", "#334155", "#64748B", "System")
        };

        _currentTheme = AvailableThemes[0];

        LocalizationService.Instance.LanguageChanged += _ =>
        {
            foreach (var theme in AvailableThemes)
            {
                theme.RefreshLocalization();
            }
            OnPropertyChanged(nameof(CurrentTheme));
        };

        try
        {
            SystemEvents.UserPreferenceChanged += OnSystemPreferenceChanged;
        }
        catch
        {
            // Игнорируем, если системные события недоступны
        }
    }

    public void SetTheme(ThemeOption theme)
    {
        if (theme == null) return;
        SetTheme(theme.Code);
    }

    public void SetTheme(string themeCode)
    {
        if (string.IsNullOrWhiteSpace(themeCode)) return;

        var target = AvailableThemes.FirstOrDefault(
            t => string.Equals(t.Code, themeCode, StringComparison.OrdinalIgnoreCase));
        if (target == null) return;

        string resolved = ResolveThemeCode(target.Code);
        bool sameChoice = string.Equals(_currentTheme.Code, target.Code, StringComparison.OrdinalIgnoreCase)
                          && string.Equals(_resolvedThemeCode, resolved, StringComparison.OrdinalIgnoreCase);
        if (sameChoice)
        {
            return;
        }

        ApplyThemeDictionary(resolved);
        ResolvedThemeCode = resolved;
        CurrentTheme = target;
        ThemeChanged?.Invoke(target);
    }

    public void SetFontFamily(string fontFamilyName)
    {
        if (string.IsNullOrWhiteSpace(fontFamilyName)) return;
        if (string.Equals(_currentFontFamily.Source, fontFamilyName, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var font = new FontFamily(fontFamilyName);
        if (Application.Current != null)
        {
            Application.Current.Resources["AppFontFamily"] = font;
        }

        CurrentFontFamily = font;
        FontChanged?.Invoke(font);
    }

    private void OnSystemPreferenceChanged(object? sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category != UserPreferenceCategory.General && e.Category != UserPreferenceCategory.Color)
        {
            return;
        }

        if (!string.Equals(_currentTheme.Code, "System", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        Application.Current?.Dispatcher.Invoke(() =>
        {
            string resolved = ResolveThemeCode("System");
            if (!string.Equals(_resolvedThemeCode, resolved, StringComparison.OrdinalIgnoreCase))
            {
                ApplyThemeDictionary(resolved);
                ResolvedThemeCode = resolved;
                ThemeChanged?.Invoke(_currentTheme);
            }
        });
    }

    private static string ResolveThemeCode(string themeCode)
    {
        if (!string.Equals(themeCode, "System", StringComparison.OrdinalIgnoreCase))
        {
            return themeCode;
        }

        try
        {
            var value = Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme",
                0);
            if (value is int intVal && intVal == 1)
            {
                return "Light";
            }
        }
        catch
        {
            // При ошибке доступа к реестру используем тёмную тему по умолчанию
        }

        return "DarkSlate";
    }

    private static void ApplyThemeDictionary(string resolvedCode)
    {
        var app = Application.Current;
        if (app == null) return;

        var merged = app.Resources.MergedDictionaries;
        var newDict = new ResourceDictionary
        {
            Source = new Uri(string.Format(CultureInfo.InvariantCulture, ThemeUriTemplate, resolvedCode), UriKind.Absolute)
        };

        int existingIndex = -1;
        for (int i = 0; i < merged.Count; i++)
        {
            var src = merged[i].Source?.OriginalString;
            if (src != null && (src.Contains(ThemeDictionaryMarker, StringComparison.OrdinalIgnoreCase)
                                || src.Contains("/Theme/Colors.xaml", StringComparison.OrdinalIgnoreCase)))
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
            merged.Insert(0, newDict);
        }
    }
}
