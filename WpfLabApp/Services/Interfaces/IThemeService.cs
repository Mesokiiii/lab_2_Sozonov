using System.Windows.Media;
using WpfLabApp.Models.Personalization;

namespace WpfLabApp.Services.Interfaces;

/// <summary>
/// Контракт сервиса динамического переключения тем оформления и глобального шрифта приложения.
/// </summary>
public interface IThemeService
{
    IReadOnlyList<ThemeOption> AvailableThemes { get; }
    ThemeOption CurrentTheme { get; }
    string ResolvedThemeCode { get; }
    FontFamily CurrentFontFamily { get; }

    event Action<ThemeOption>? ThemeChanged;
    event Action<FontFamily>? FontChanged;

    void SetTheme(ThemeOption theme);
    void SetTheme(string themeCode);
    void SetFontFamily(string fontFamilyName);
}
