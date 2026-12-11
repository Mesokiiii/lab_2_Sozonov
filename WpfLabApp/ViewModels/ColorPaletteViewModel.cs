using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Threading;
using WpfLabApp.Common;
using WpfLabApp.Models;
using WpfLabApp.Models.Personalization;
using WpfLabApp.Services.Implementations;

namespace WpfLabApp.ViewModels;

/// <summary>
/// Модель представления вкладки «1.2. Цветовая палитра» (ТЗ 1.2).
/// Предоставляет коллекции базовых цветов и 50 математически выверенных оттенков.
/// </summary>
public class ColorPaletteViewModel : ObservableObject
{
    private enum NotificationKind
    {
        Initial,
        SelectedShade,
        CopiedHex,
        CopiedRgb
    }

    private ColorItem? _selectedColor;
    private string _statusNotification;
    private bool _isNotificationActive;
    private DispatcherTimer? _notificationTimer;
    private NotificationKind _notificationKind = NotificationKind.Initial;
    private string? _lastCopiedValue;

    public string CurrentThemeName => ColorPaletteData.CurrentThemeName;
    public string ThemeDescription => ColorPaletteData.ThemeDescription;

    public ColorGroup PrimaryGroup { get; } = ColorPaletteData.GetPrimaryGroup();
    public ColorGroup AccentGroup { get; } = ColorPaletteData.GetAccentGroup();
    public ColorGroup SuccessGroup { get; } = ColorPaletteData.GetSuccessGroup();
    public ColorGroup ErrorGroup { get; } = ColorPaletteData.GetErrorGroup();
    public ColorGroup InfoGroup { get; } = ColorPaletteData.GetInfoGroup();

    public ObservableCollection<ColorGroup> AllGroups { get; }

    public ColorItem? SelectedColor
    {
        get => _selectedColor;
        set
        {
            if (SetProperty(ref _selectedColor, value))
            {
                OnPropertyChanged(nameof(SelectedShade));
                OnPropertyChanged(nameof(HasSelectedColor));
                OnPropertyChanged(nameof(SelectedColorRoleText));
                if (value != null)
                {
                    _notificationKind = NotificationKind.SelectedShade;
                    ShowNotification(FormatLocalized(
                        "Palette_Status_SelectedShade",
                        "Выбран оттенок: {0} ({1})",
                        value.Name,
                        value.HexCode));
                }
            }
        }
    }

    public ColorItem? SelectedShade
    {
        get => SelectedColor;
        set => SelectedColor = value;
    }

    public bool HasSelectedColor => _selectedColor != null;

    public string SelectedColorRoleText => _selectedColor == null
        ? string.Empty
        : FormatLocalized("Palette_Inspector_DesignRoleFormat", "Роль в дизайне: {0}", _selectedColor.Description);

    public string StatusNotification
    {
        get => _statusNotification;
        set => SetProperty(ref _statusNotification, value);
    }

    public bool IsNotificationActive
    {
        get => _isNotificationActive;
        set => SetProperty(ref _isNotificationActive, value);
    }

    public RelayCommand<string> CopyHexCommand { get; }
    public RelayCommand<string> CopyRgbCommand { get; }
    public RelayCommand<ColorItem> SelectShadeCommand { get; }

    public ColorPaletteViewModel()
    {
        AllGroups = new ObservableCollection<ColorGroup>
        {
            PrimaryGroup,
            AccentGroup,
            SuccessGroup,
            ErrorGroup,
            InfoGroup
        };

        _selectedColor = PrimaryGroup.Shades.Find(s => s.Shade == "500") ?? PrimaryGroup.Shades[0];
        _statusNotification = LocalizationService.Instance.GetString(
            "Palette_Status_Initial",
            "Нажмите на любой оттенок в таблице или карточке для инспекции и копирования");

        CopyHexCommand = new RelayCommand<string>(paramHex =>
        {
            var hex = !string.IsNullOrEmpty(paramHex) ? paramHex : SelectedColor?.HexCode;
            if (string.IsNullOrEmpty(hex)) return;
            var label = LocalizationService.Instance.GetString("Palette_Clipboard_HexLabel", "HEX-код");
            NotificationService.Instance.CopyToClipboard(hex, label);
            _notificationKind = NotificationKind.CopiedHex;
            _lastCopiedValue = hex;
            ShowNotification(FormatLocalized(
                "Palette_Status_HexCopied",
                "HEX-код {0} скопирован в буфер обмена!",
                hex));
        });

        CopyRgbCommand = new RelayCommand<string>(paramRgb =>
        {
            var rgb = !string.IsNullOrEmpty(paramRgb) ? paramRgb : SelectedColor?.RgbCode;
            if (string.IsNullOrEmpty(rgb)) return;
            var label = LocalizationService.Instance.GetString("Palette_Clipboard_RgbLabel", "RGB-код");
            NotificationService.Instance.CopyToClipboard(rgb, label);
            _notificationKind = NotificationKind.CopiedRgb;
            _lastCopiedValue = rgb;
            ShowNotification(FormatLocalized(
                "Palette_Status_RgbCopied",
                "RGB-код {0} скопирован в буфер обмена!",
                rgb));
        });

        SelectShadeCommand = new RelayCommand<ColorItem>(shade =>
        {
            if (shade != null)
            {
                SelectedColor = shade;
            }
        });

        LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
        ThemeService.Instance.ThemeChanged += OnThemeChanged;
    }

    private void OnThemeChanged(ThemeOption _)
    {
        OnPropertyChanged(nameof(CurrentThemeName));
        OnPropertyChanged(nameof(ThemeDescription));
    }

    private void OnLanguageChanged(LanguageOption _)
    {
        foreach (var group in AllGroups)
        {
            group.RefreshLocalization();
        }

        OnPropertyChanged(nameof(CurrentThemeName));
        OnPropertyChanged(nameof(ThemeDescription));
        OnPropertyChanged(nameof(SelectedColorRoleText));

        StatusNotification = _notificationKind switch
        {
            NotificationKind.SelectedShade when _selectedColor != null => FormatLocalized(
                "Palette_Status_SelectedShade",
                "Выбран оттенок: {0} ({1})",
                _selectedColor.Name,
                _selectedColor.HexCode),
            NotificationKind.CopiedHex when !string.IsNullOrEmpty(_lastCopiedValue) => FormatLocalized(
                "Palette_Status_HexCopied",
                "HEX-код {0} скопирован в буфер обмена!",
                _lastCopiedValue),
            NotificationKind.CopiedRgb when !string.IsNullOrEmpty(_lastCopiedValue) => FormatLocalized(
                "Palette_Status_RgbCopied",
                "RGB-код {0} скопирован в буфер обмена!",
                _lastCopiedValue),
            _ => LocalizationService.Instance.GetString(
                "Palette_Status_Initial",
                "Нажмите на любой оттенок в таблице или карточке для инспекции и копирования")
        };
    }

    private static string FormatLocalized(string key, string fallbackTemplate, params object[] args)
    {
        var template = LocalizationService.Instance.GetString(key, fallbackTemplate);
        try
        {
            return string.Format(CultureInfo.CurrentUICulture, template, args);
        }
        catch
        {
            return template;
        }
    }

    private void ShowNotification(string message)
    {
        StatusNotification = message;
        IsNotificationActive = true;

        _notificationTimer?.Stop();
        _notificationTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(3)
        };
        _notificationTimer.Tick += (_, _) =>
        {
            IsNotificationActive = false;
            _notificationTimer?.Stop();
        };
        _notificationTimer.Start();
    }
}
