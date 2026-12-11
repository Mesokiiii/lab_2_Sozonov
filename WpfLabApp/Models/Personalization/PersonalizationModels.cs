using WpfLabApp.Common;
using WpfLabApp.Services.Implementations;

namespace WpfLabApp.Models.Personalization;

/// <summary>
/// Опция темы приложения для выпадающего списка персонализации (ТЗ 1.1.1.1).
/// Поддерживает динамическую локализацию отображаемого имени.
/// </summary>
public class ThemeOption : ObservableObject
{
    private string _name;

    public string NameKey { get; }
    public string DefaultName { get; }
    public string Description { get; }
    public string PreviewColorHex { get; }
    public string PreviewBorderHex { get; }
    public string Code { get; }

    public string Name
    {
        get => _name;
        private set => SetProperty(ref _name, value);
    }

    public ThemeOption(
        string nameKey,
        string defaultName,
        string description,
        string previewColorHex,
        string previewBorderHex,
        string code)
    {
        NameKey = nameKey;
        DefaultName = defaultName;
        Description = description;
        PreviewColorHex = previewColorHex;
        PreviewBorderHex = previewBorderHex;
        Code = code;
        _name = LocalizationService.Instance.GetString(nameKey, defaultName);
    }

    public void RefreshLocalization()
    {
        Name = LocalizationService.Instance.GetString(NameKey, DefaultName);
    }
}

/// <summary>
/// Опция языка приложения для выпадающего списка персонализации (ТЗ 1.1.1.2).
/// </summary>
public record LanguageOption(
    string DisplayName,
    string NativeName,
    string CultureCode,
    string FlagEmoji
);

/// <summary>
/// Опция шрифтовой гарнитуры (ТЗ 1.1.2.1).
/// </summary>
public record FontOption(
    string FontFamilyName,
    string Category,
    string SampleText
);
