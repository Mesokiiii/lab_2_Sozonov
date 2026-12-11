using System.Windows.Media;
using WpfLabApp.Common;
using WpfLabApp.Models.Personalization;
using WpfLabApp.Services.Implementations;

namespace WpfLabApp.ViewModels;

/// <summary>
/// Главная модель представления окна приложения (MainWindow).
/// Инкапсулирует статусную строку, выбранную вкладку, смену темы, языка и шрифта.
/// </summary>
public class MainWindowViewModel : ObservableObject
{
    private string _statusMessage;
    private int _selectedTabIndex = 0;

    public IReadOnlyList<LanguageOption> AvailableLanguages => LocalizationService.Instance.AvailableLanguages;

    public LanguageOption SelectedLanguage
    {
        get => LocalizationService.Instance.CurrentLanguage;
        set
        {
            if (value != null && !Equals(LocalizationService.Instance.CurrentLanguage, value))
            {
                LocalizationService.Instance.SetLanguage(value);
                OnPropertyChanged();
            }
        }
    }

    public IReadOnlyList<ThemeOption> AvailableThemes => ThemeService.Instance.AvailableThemes;

    public ThemeOption SelectedTheme
    {
        get => ThemeService.Instance.CurrentTheme;
        set
        {
            if (value != null && !Equals(ThemeService.Instance.CurrentTheme, value))
            {
                ThemeService.Instance.SetTheme(value);
                OnPropertyChanged();
            }
        }
    }

    public FontFamily CurrentFontFamily => ThemeService.Instance.CurrentFontFamily;

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set => SetProperty(ref _selectedTabIndex, value);
    }

    public MainWindowViewModel()
    {
        _statusMessage = LocalizationService.Instance.GetString(
            "Common_StatusReady",
            "Готово • Выберите вкладку для перехода к элементам лабораторной работы");

        NotificationService.Instance.NotificationReceived += message =>
        {
            StatusMessage = message;
        };

        LocalizationService.Instance.LanguageChanged += language =>
        {
            OnPropertyChanged(nameof(SelectedLanguage));
            StatusMessage = LocalizationService.Instance.Format("Common_StatusLanguageChanged", language.DisplayName);
        };

        ThemeService.Instance.ThemeChanged += theme =>
        {
            OnPropertyChanged(nameof(SelectedTheme));
            StatusMessage = LocalizationService.Instance.Format("Common_StatusThemeChanged", theme.Name);
        };

        ThemeService.Instance.FontChanged += _ =>
        {
            OnPropertyChanged(nameof(CurrentFontFamily));
        };
    }
}
