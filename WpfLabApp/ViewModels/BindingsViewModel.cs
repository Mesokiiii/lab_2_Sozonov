using System;
using System.Windows.Input;
using WpfLabApp.Common;
using WpfLabApp.Models.Personalization;
using WpfLabApp.Services.Implementations;

namespace WpfLabApp.ViewModels;

/// <summary>
/// Модель представления вкладки «2.1. Типы привязки и UpdateSourceTrigger».
/// Демонстрирует все режимы <see cref="System.Windows.Data.BindingMode"/> и <see cref="System.Windows.Data.UpdateSourceTrigger"/>.
/// </summary>
public class BindingsViewModel : ObservableObject
{
    private const string InitialModeFallback = "Начальное значение";
    private const string PropertyChangedFallback = "Печатайте здесь...";
    private const string LostFocusFallback = "Нажмите Tab после ввода";
    private const string ExplicitFallback = "Нажмите кнопку обновления";
    private const string DefaultTriggerFallback = "Поведение по умолчанию";
    private const string WaitingForChangesFallback = "Ожидание изменений...";

    private int _changeCounter;
    private string _modeSourceText;
    private string _oneWayToSourceTargetText = string.Empty;

    private string _propertyChangedText;
    private string _lostFocusText;
    private string _explicitText;
    private string _defaultTriggerText;

    private string _lastUpdatedInfo;

    private bool _isUpdatingLocalization;
    private bool _isModeSourceModified;
    private bool _isPropertyChangedModified;
    private bool _isLostFocusModified;
    private bool _isExplicitModified;
    private bool _isDefaultTriggerModified;

    private bool _hasRecordedUpdate;
    private string _lastUpdatedTimestamp = string.Empty;
    private string _lastUpdatedProperty = string.Empty;
    private string _lastUpdatedValue = string.Empty;

    public BindingsViewModel()
    {
        var loc = LocalizationService.Instance;
        _modeSourceText = loc.GetString("Bindings_InitialModeText", InitialModeFallback);
        _propertyChangedText = loc.GetString("Bindings_DefaultPropertyChangedText", PropertyChangedFallback);
        _lostFocusText = loc.GetString("Bindings_DefaultLostFocusText", LostFocusFallback);
        _explicitText = loc.GetString("Bindings_DefaultExplicitText", ExplicitFallback);
        _defaultTriggerText = loc.GetString("Bindings_DefaultTriggerText", DefaultTriggerFallback);
        _lastUpdatedInfo = loc.GetString("Bindings_WaitingForChanges", WaitingForChangesFallback);

        ChangeModeSourceCommand = new RelayCommand(ChangeModeSource);
        ResetModeSourceCommand = new RelayCommand(ResetModeSource);

        loc.LanguageChanged += OnLanguageChanged;
    }

    public ICommand ChangeModeSourceCommand { get; }
    public ICommand ResetModeSourceCommand { get; }

    public string ModeSourceText
    {
        get => _modeSourceText;
        set
        {
            if (SetProperty(ref _modeSourceText, value) && !_isUpdatingLocalization)
            {
                _isModeSourceModified = true;
                RecordUpdate(nameof(ModeSourceText), value);
            }
        }
    }

    public string OneWayToSourceTargetText
    {
        get => _oneWayToSourceTargetText;
        set
        {
            if (SetProperty(ref _oneWayToSourceTargetText, value) && !_isUpdatingLocalization)
            {
                RecordUpdate(nameof(OneWayToSourceTargetText), value);
            }
        }
    }

    public string PropertyChangedText
    {
        get => _propertyChangedText;
        set
        {
            if (SetProperty(ref _propertyChangedText, value) && !_isUpdatingLocalization)
            {
                _isPropertyChangedModified = true;
                RecordUpdate(nameof(PropertyChangedText), value);
            }
        }
    }

    public string LostFocusText
    {
        get => _lostFocusText;
        set
        {
            if (SetProperty(ref _lostFocusText, value) && !_isUpdatingLocalization)
            {
                _isLostFocusModified = true;
                RecordUpdate(nameof(LostFocusText), value);
            }
        }
    }

    public string ExplicitText
    {
        get => _explicitText;
        set
        {
            if (SetProperty(ref _explicitText, value) && !_isUpdatingLocalization)
            {
                _isExplicitModified = true;
                RecordUpdate(nameof(ExplicitText), value);
            }
        }
    }

    public string DefaultTriggerText
    {
        get => _defaultTriggerText;
        set
        {
            if (SetProperty(ref _defaultTriggerText, value) && !_isUpdatingLocalization)
            {
                _isDefaultTriggerModified = true;
                RecordUpdate(nameof(DefaultTriggerText), value);
            }
        }
    }

    public string LastUpdatedInfo
    {
        get => _lastUpdatedInfo;
        private set => SetProperty(ref _lastUpdatedInfo, value);
    }

    private void ChangeModeSource()
    {
        _changeCounter++;
        ModeSourceText = LocalizationService.Instance.Format(
            "Bindings_ChangedFromVmFormat",
            _changeCounter,
            DateTime.Now.ToString("HH:mm:ss"));
    }

    private void ResetModeSource()
    {
        _changeCounter = 0;
        ModeSourceText = LocalizationService.Instance.GetString("Bindings_InitialModeText", InitialModeFallback);
        _isModeSourceModified = false;
    }

    private void RecordUpdate(string propertyName, string value)
    {
        _hasRecordedUpdate = true;
        _lastUpdatedTimestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        _lastUpdatedProperty = propertyName;
        _lastUpdatedValue = value;

        LastUpdatedInfo = LocalizationService.Instance.Format(
            "Bindings_PropertyUpdatedFormat",
            _lastUpdatedTimestamp,
            _lastUpdatedProperty,
            _lastUpdatedValue);
    }

    private void OnLanguageChanged(LanguageOption _)
    {
        var loc = LocalizationService.Instance;
        _isUpdatingLocalization = true;
        try
        {
            if (!_isModeSourceModified)
            {
                ModeSourceText = loc.GetString("Bindings_InitialModeText", InitialModeFallback);
            }

            if (!_isPropertyChangedModified)
            {
                PropertyChangedText = loc.GetString("Bindings_DefaultPropertyChangedText", PropertyChangedFallback);
            }

            if (!_isLostFocusModified)
            {
                LostFocusText = loc.GetString("Bindings_DefaultLostFocusText", LostFocusFallback);
            }

            if (!_isExplicitModified)
            {
                ExplicitText = loc.GetString("Bindings_DefaultExplicitText", ExplicitFallback);
            }

            if (!_isDefaultTriggerModified)
            {
                DefaultTriggerText = loc.GetString("Bindings_DefaultTriggerText", DefaultTriggerFallback);
            }

            LastUpdatedInfo = _hasRecordedUpdate
                ? loc.Format("Bindings_PropertyUpdatedFormat", _lastUpdatedTimestamp, _lastUpdatedProperty, _lastUpdatedValue)
                : loc.GetString("Bindings_WaitingForChanges", WaitingForChangesFallback);
        }
        finally
        {
            _isUpdatingLocalization = false;
        }
    }
}
