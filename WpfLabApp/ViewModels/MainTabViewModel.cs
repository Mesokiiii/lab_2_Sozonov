using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using WpfLabApp.Common;
using WpfLabApp.Models.Personalization;
using WpfLabApp.Services.Implementations;

namespace WpfLabApp.ViewModels;

/// <summary>
/// Модель представления вкладки «1.1. Основное» (ТЗ 1.1).
/// Управляет списками персонализации (темы, языки, шрифты, кегль), динамической темой/локализацией и логикой Live Preview.
/// </summary>
public class MainTabViewModel : ObservableObject
{
    private const string DefaultCustomPreviewFallback =
        "Съешь же ещё этих мягких французских булок, да выпей чаю. 1234567890!@#$%^&*()";

    private ThemeOption? _selectedTheme;
    private LanguageOption? _selectedLanguage;
    private FontOption? _selectedFont;
    private double _fontSize = 14;
    private bool _isBold;
    private bool _isItalic;
    private string _customPreviewText;
    private bool _isSyncingTheme;
    private bool _isSyncingLanguage;
    private bool _isUpdatingLocalization;
    private bool _isCustomPreviewModified;

    public ObservableCollection<ThemeOption> AvailableThemes { get; } = new();
    public ObservableCollection<LanguageOption> AvailableLanguages { get; } = new();
    public ObservableCollection<FontOption> AvailableFonts { get; } = new();

    public ThemeOption? SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (SetProperty(ref _selectedTheme, value) && value != null && !_isSyncingTheme)
            {
                ThemeService.Instance.SetTheme(value);
            }
        }
    }

    public LanguageOption? SelectedLanguage
    {
        get => _selectedLanguage;
        set
        {
            if (SetProperty(ref _selectedLanguage, value) && value != null && !_isSyncingLanguage)
            {
                LocalizationService.Instance.SetLanguage(value);
            }
        }
    }

    public FontOption? SelectedFont
    {
        get => _selectedFont;
        set
        {
            if (SetProperty(ref _selectedFont, value) && value != null)
            {
                ThemeService.Instance.SetFontFamily(value.FontFamilyName);
            }
        }
    }

    public double FontSize
    {
        get => _fontSize;
        set => SetProperty(ref _fontSize, value);
    }

    public bool IsBold
    {
        get => _isBold;
        set => SetProperty(ref _isBold, value);
    }

    public bool IsItalic
    {
        get => _isItalic;
        set => SetProperty(ref _isItalic, value);
    }

    public string CustomPreviewText
    {
        get => _customPreviewText;
        set
        {
            if (SetProperty(ref _customPreviewText, value) && !_isUpdatingLocalization)
            {
                _isCustomPreviewModified = true;
            }
        }
    }

    public RelayCommand SetPresetSizeCommand { get; }

    public MainTabViewModel()
    {
        _customPreviewText = LocalizationService.Instance.GetString(
            "Main_CustomPreviewDefault",
            DefaultCustomPreviewFallback);

        SetPresetSizeCommand = new RelayCommand(param =>
        {
            if (param is double d)
            {
                FontSize = d;
            }
            else if (double.TryParse(param?.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double size))
            {
                FontSize = size;
            }
        });

        // Инициализация тем из общего ThemeService
        foreach (var theme in ThemeService.Instance.AvailableThemes)
        {
            AvailableThemes.Add(theme);
        }

        _isSyncingTheme = true;
        try
        {
            SelectedTheme = AvailableThemes.FirstOrDefault(
                t => string.Equals(t.Code, ThemeService.Instance.CurrentTheme.Code, StringComparison.OrdinalIgnoreCase))
                ?? AvailableThemes.FirstOrDefault();
        }
        finally
        {
            _isSyncingTheme = false;
        }

        ThemeService.Instance.ThemeChanged += OnThemeChanged;

        // Инициализация языков из общего LocalizationService
        foreach (var language in LocalizationService.Instance.AvailableLanguages)
        {
            AvailableLanguages.Add(language);
        }

        _isSyncingLanguage = true;
        try
        {
            SelectedLanguage = AvailableLanguages.FirstOrDefault(
                l => string.Equals(l.CultureCode, LocalizationService.Instance.CurrentCultureCode, StringComparison.OrdinalIgnoreCase))
                ?? AvailableLanguages.FirstOrDefault();
        }
        finally
        {
            _isSyncingLanguage = false;
        }

        LocalizationService.Instance.LanguageChanged += OnLanguageChanged;

        // Инициализация шрифтов
        AvailableFonts.Add(new FontOption("Segoe UI", "Sans-Serif", "Segoe UI — стандартный системный интерфейсный шрифт Windows"));
        AvailableFonts.Add(new FontOption("Arial", "Sans-Serif", "Arial — классический гротеск без засечек"));
        AvailableFonts.Add(new FontOption("Calibri", "Sans-Serif", "Calibri — современный скругленный гротеск"));
        AvailableFonts.Add(new FontOption("Consolas", "Monospace", "Consolas — моноширинный шрифт разработчиков"));
        AvailableFonts.Add(new FontOption("Times New Roman", "Serif", "Times New Roman — традиционная антиква с засечками"));
        AvailableFonts.Add(new FontOption("Trebuchet MS", "Sans-Serif", "Trebuchet MS — гуманистический гротеск"));
        AvailableFonts.Add(new FontOption("Verdana", "Sans-Serif", "Verdana — оптимизированный для экранов шрифт"));
        SelectedFont = AvailableFonts.FirstOrDefault(
            f => string.Equals(f.FontFamilyName, ThemeService.Instance.CurrentFontFamily.Source, StringComparison.OrdinalIgnoreCase))
            ?? AvailableFonts[0];
    }

    private void OnThemeChanged(ThemeOption newTheme)
    {
        _isSyncingTheme = true;
        try
        {
            var match = AvailableThemes.FirstOrDefault(
                t => string.Equals(t.Code, newTheme.Code, StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                SelectedTheme = match;
            }
        }
        finally
        {
            _isSyncingTheme = false;
        }
    }

    private void OnLanguageChanged(LanguageOption newLanguage)
    {
        _isSyncingLanguage = true;
        try
        {
            var match = AvailableLanguages.FirstOrDefault(
                l => string.Equals(l.CultureCode, newLanguage.CultureCode, StringComparison.OrdinalIgnoreCase));
            if (match != null)
            {
                SelectedLanguage = match;
            }
        }
        finally
        {
            _isSyncingLanguage = false;
        }

        if (!_isCustomPreviewModified)
        {
            _isUpdatingLocalization = true;
            try
            {
                CustomPreviewText = LocalizationService.Instance.GetString(
                    "Main_CustomPreviewDefault",
                    DefaultCustomPreviewFallback);
            }
            finally
            {
                _isUpdatingLocalization = false;
            }
        }
    }
}
