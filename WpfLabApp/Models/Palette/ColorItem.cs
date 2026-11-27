using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Media;
using WpfLabApp.Common;
using WpfLabApp.Services.Implementations;

namespace WpfLabApp.Models
{
    /// <summary>
    /// Модель элемента цветовой палитры (оттенка)
    /// </summary>
    public class ColorItem : ObservableObject
    {
        private string _name = string.Empty;
        private string _description = string.Empty;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string Shade { get; set; } = string.Empty;
        public string HexCode { get; set; } = string.Empty;
        public string RgbCode { get; set; } = string.Empty;
        public byte R { get; set; }
        public byte G { get; set; }
        public byte B { get; set; }

        public string Description
        {
            get => _description;
            set => SetProperty(ref _description, value);
        }

        public string DescriptionKey { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public bool IsBaseColor { get; set; }
        public string TextColorHex { get; set; } = "#FFFFFF";

        private SolidColorBrush? _brush;
        public SolidColorBrush Brush
        {
            get
            {
                if (_brush == null)
                {
                    var color = (Color)ColorConverter.ConvertFromString(HexCode);
                    _brush = new SolidColorBrush(color);
                    _brush.Freeze();
                }
                return _brush;
            }
        }

        private SolidColorBrush? _textBrush;
        public SolidColorBrush TextBrush
        {
            get
            {
                if (_textBrush == null)
                {
                    var color = (Color)ColorConverter.ConvertFromString(TextColorHex);
                    _textBrush = new SolidColorBrush(color);
                    _textBrush.Freeze();
                }
                return _textBrush;
            }
        }

        public void RefreshLocalization()
        {
            if (IsBaseColor)
            {
                var template = LocalizationService.Instance.GetString("Palette_Shade_BaseFormat", "{0} 500 (Базовый)");
                Name = string.Format(CultureInfo.CurrentUICulture, template, Category);
            }
            else if (!string.IsNullOrEmpty(Category) && !string.IsNullOrEmpty(Shade))
            {
                Name = $"{Category} {Shade}";
            }

            if (!string.IsNullOrEmpty(DescriptionKey))
            {
                Description = LocalizationService.Instance.GetString(DescriptionKey, Description);
            }
        }
    }

    /// <summary>
    /// Модель группы цветов палитры (например, Primary, Accent и т.д.)
    /// </summary>
    public class ColorGroup : ObservableObject
    {
        private string _groupName = string.Empty;
        private string _subtitle = string.Empty;
        private string _role = string.Empty;

        public string GroupName
        {
            get => _groupName;
            set => SetProperty(ref _groupName, value);
        }

        public string EnglishName { get; set; } = string.Empty;
        public string BaseHex { get; set; } = string.Empty;
        public string BaseRgb { get; set; } = string.Empty;

        public string Subtitle
        {
            get => _subtitle;
            set => SetProperty(ref _subtitle, value);
        }

        public string Role
        {
            get => _role;
            set => SetProperty(ref _role, value);
        }

        public string GroupNameKey { get; set; } = string.Empty;
        public string SubtitleKey { get; set; } = string.Empty;
        public string RoleKey { get; set; } = string.Empty;

        public string AccentBorderHex { get; set; } = "#3B82F6";
        public List<ColorItem> Shades { get; set; } = new();

        private SolidColorBrush? _baseBrush;
        public SolidColorBrush BaseBrush
        {
            get
            {
                if (_baseBrush == null)
                {
                    var color = (Color)ColorConverter.ConvertFromString(BaseHex);
                    _baseBrush = new SolidColorBrush(color);
                    _baseBrush.Freeze();
                }
                return _baseBrush;
            }
        }

        public void RefreshLocalization()
        {
            if (!string.IsNullOrEmpty(GroupNameKey))
            {
                GroupName = LocalizationService.Instance.GetString(GroupNameKey, GroupName);
            }

            if (!string.IsNullOrEmpty(SubtitleKey))
            {
                Subtitle = LocalizationService.Instance.GetString(SubtitleKey, Subtitle);
            }

            if (!string.IsNullOrEmpty(RoleKey))
            {
                Role = LocalizationService.Instance.GetString(RoleKey, Role);
            }

            foreach (var shade in Shades)
            {
                shade.RefreshLocalization();
            }
        }
    }
}
