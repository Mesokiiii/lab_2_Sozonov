using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using WpfLabApp.Services.Implementations;

namespace WpfLabApp.Models
{
    /// <summary>
    /// Модель узла иерархического дерева (TreeView)
    /// </summary>
    public class ProjectTreeNode : INotifyPropertyChanged
    {
        private string _name = string.Empty;
        private string _info = string.Empty;
        private bool _isExpanded;
        private bool _isSelected;

        public string? NameResourceKey { get; set; }
        public string? InfoResourceKey { get; set; }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Icon { get; set; } = "📁";
        public string NodeType { get; set; } = "Folder";

        public string Info
        {
            get => _info;
            set
            {
                if (_info != value)
                {
                    _info = value;
                    OnPropertyChanged();
                }
            }
        }

        public string BadgeColor { get; set; } = "#3B82F6";
        public ObservableCollection<ProjectTreeNode> Children { get; set; } = new ObservableCollection<ProjectTreeNode>();

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public void RefreshLocalization()
        {
            var loc = LocalizationService.Instance;
            if (!string.IsNullOrEmpty(NameResourceKey))
            {
                Name = loc.GetString(NameResourceKey, Name);
            }

            if (!string.IsNullOrEmpty(InfoResourceKey))
            {
                Info = loc.GetString(InfoResourceKey, Info);
            }

            foreach (var child in Children)
            {
                child.RefreshLocalization();
            }
        }

        private static ProjectTreeNode CreateLocalizedNode(
            string? nameKey,
            string fallbackName,
            string icon,
            string nodeType,
            string? infoKey,
            string fallbackInfo,
            string badgeColor,
            bool isExpanded = false)
        {
            var loc = LocalizationService.Instance;
            return new ProjectTreeNode
            {
                NameResourceKey = nameKey,
                InfoResourceKey = infoKey,
                Name = string.IsNullOrEmpty(nameKey) ? fallbackName : loc.GetString(nameKey, fallbackName),
                Icon = icon,
                NodeType = nodeType,
                Info = string.IsNullOrEmpty(infoKey) ? fallbackInfo : loc.GetString(infoKey, fallbackInfo),
                BadgeColor = badgeColor,
                IsExpanded = isExpanded
            };
        }

        /// <summary>
        /// Создает демонстрационную структуру файлов и каталогов проекта
        /// </summary>
        public static ObservableCollection<ProjectTreeNode> GetSampleProjectStructure()
        {
            var root = CreateLocalizedNode(
                "Controls_Tree_RootName", "WpfLabApp (Решение)",
                "📦", "Solution",
                "Controls_Tree_RootInfo", "Корневой проект .NET 8",
                "#3B82F6", isExpanded: true);

            // Ветка "Исходный код (.cs)"
            var srcNode = CreateLocalizedNode(
                "Controls_Tree_SrcName", "Исходный код (.cs)",
                "📁", "Folder",
                "Controls_Tree_SrcInfo", "5 файлов C#",
                "#3B82F6", isExpanded: true);
            srcNode.Children.Add(CreateLocalizedNode(
                null, "App.xaml.cs",
                "⚡", "Source",
                "Controls_Tree_AppCsInfo", "Точка входа и инициализация",
                "#10B981"));
            srcNode.Children.Add(CreateLocalizedNode(
                null, "MainWindow.xaml.cs",
                "💻", "Source",
                "Controls_Tree_MainWinCsInfo", "Логика навигации",
                "#10B981"));

            var modelsFolder = CreateLocalizedNode(
                null, "Models",
                "📁", "Folder",
                "Controls_Tree_ModelsInfo", "Модели данных",
                "#3B82F6", isExpanded: true);
            modelsFolder.Children.Add(CreateLocalizedNode(
                null, "DataModels.cs",
                "📄", "Source",
                "Controls_Tree_DataModelsInfo", "Классы узлов и записей",
                "#10B981"));
            srcNode.Children.Add(modelsFolder);

            var viewsFolder = CreateLocalizedNode(
                null, "Views",
                "📁", "Folder",
                "Controls_Tree_ViewsInfo", "Код представлений",
                "#3B82F6", isExpanded: true);
            viewsFolder.Children.Add(CreateLocalizedNode(
                null, "ControlsPart1View.xaml.cs",
                "📄", "Source",
                "Controls_Tree_P1CsInfo", "События Part 1",
                "#10B981"));
            viewsFolder.Children.Add(CreateLocalizedNode(
                null, "ControlsPart2View.xaml.cs",
                "📄", "Source",
                "Controls_Tree_P2CsInfo", "События Part 2",
                "#10B981"));
            srcNode.Children.Add(viewsFolder);

            // Ветка "Разметка (.xaml)"
            var xamlNode = CreateLocalizedNode(
                "Controls_Tree_XamlName", "Разметка (.xaml)",
                "📁", "Folder",
                "Controls_Tree_XamlInfo", "Интерфейс WPF",
                "#8B5CF6", isExpanded: true);
            xamlNode.Children.Add(CreateLocalizedNode(
                null, "App.xaml",
                "💠", "Markup",
                "Controls_Tree_AppXamlInfo", "Словарь стилей приложения",
                "#8B5CF6"));
            xamlNode.Children.Add(CreateLocalizedNode(
                null, "MainWindow.xaml",
                "💠", "Markup",
                "Controls_Tree_MainWinXamlInfo", "Оболочка окна и вкладки",
                "#8B5CF6"));
            xamlNode.Children.Add(CreateLocalizedNode(
                null, "ControlsPart1View.xaml",
                "💠", "Markup",
                "Controls_Tree_P1XamlInfo", "Базовые элементы управления",
                "#8B5CF6"));
            xamlNode.Children.Add(CreateLocalizedNode(
                null, "ControlsPart2View.xaml",
                "💠", "Markup",
                "Controls_Tree_P2XamlInfo", "Дерево, таблица, прогресс, меню",
                "#8B5CF6"));

            // Ветка "Стили и темы"
            var stylesNode = CreateLocalizedNode(
                "Controls_Tree_StylesName", "Стили и темы",
                "📁", "Folder",
                null, "ResourceDictionary",
                "#06B6D4", isExpanded: false);
            stylesNode.Children.Add(CreateLocalizedNode(
                null, "AppStyles.xaml",
                "🎨", "Style",
                "Controls_Tree_StylesXamlInfo", "Цветовая схема и стили",
                "#06B6D4"));

            // Ветка "Ресурсы (.png, .ico)"
            var resNode = CreateLocalizedNode(
                "Controls_Tree_ResName", "Ресурсы (.png, .ico)",
                "📁", "Folder",
                "Controls_Tree_ResInfo", "Медиа и ассеты",
                "#10B981", isExpanded: false);
            resNode.Children.Add(CreateLocalizedNode(
                null, "logo.png",
                "🖼️", "Image",
                "Controls_Tree_LogoInfo", "Логотип приложения (48 КБ)",
                "#10B981"));
            resNode.Children.Add(CreateLocalizedNode(
                null, "favicon.ico",
                "🖼️", "Icon",
                "Controls_Tree_FaviconInfo", "Иконка окна (16 КБ)",
                "#10B981"));
            resNode.Children.Add(CreateLocalizedNode(
                null, "SegoeUI-Variable.ttf",
                "🔤", "Font",
                "Controls_Tree_FontInfo", "Шрифт интерфейса",
                "#10B981"));

            // Ветка "Конфигурация"
            var configNode = CreateLocalizedNode(
                "Controls_Tree_ConfigName", "Конфигурация",
                "📁", "Folder",
                "Controls_Tree_ConfigInfo", "Параметры сборки",
                "#EF4444", isExpanded: false);
            configNode.Children.Add(CreateLocalizedNode(
                null, "WpfLabApp.csproj",
                "⚙️", "Config",
                "Controls_Tree_CsprojInfo", "MSBuild конфигурация проекта",
                "#EF4444"));
            configNode.Children.Add(CreateLocalizedNode(
                null, "appsettings.json",
                "⚙️", "Config",
                "Controls_Tree_AppSettingsInfo", "Настройки окружения",
                "#EF4444"));

            root.Children.Add(srcNode);
            root.Children.Add(xamlNode);
            root.Children.Add(stylesNode);
            root.Children.Add(resNode);
            root.Children.Add(configNode);

            return new ObservableCollection<ProjectTreeNode> { root };
        }
    }

    /// <summary>
    /// Тип статуса для цветного бейджа (включает цвета палитры п. 1.2.2)
    /// </summary>
    public enum StatusCategory
    {
        Primary,
        Accent,
        Success,
        Error,
        Info,
        Warning
    }

    /// <summary>
    /// Элемент данных для демонстрационной таблицы (DataGrid)
    /// </summary>
    public class DataGridSampleItem : INotifyPropertyChanged
    {
        private int _id;
        private string _name = string.Empty;
        private string _category = string.Empty;
        private DateTime _date;
        private bool _isActive;
        private string _status = string.Empty;
        private StatusCategory _statusType;

        public string? NameResourceKey { get; set; }
        public string? CategoryResourceKey { get; set; }
        public string? StatusResourceKey { get; set; }

        public int Id
        {
            get => _id;
            set
            {
                if (_id != value)
                {
                    _id = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Category
        {
            get => _category;
            set
            {
                if (_category != value)
                {
                    _category = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime Date
        {
            get => _date;
            set
            {
                if (_date != value)
                {
                    _date = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(FormattedDate));
                }
            }
        }

        public string FormattedDate => Date.ToString("dd.MM.yyyy HH:mm");

        public DataGridSampleItem Clone()
        {
            return new DataGridSampleItem
            {
                Id = Id,
                Name = Name,
                NameResourceKey = NameResourceKey,
                Category = Category,
                CategoryResourceKey = CategoryResourceKey,
                Status = Status,
                StatusResourceKey = StatusResourceKey,
                StatusType = StatusType,
                Date = Date,
                IsActive = IsActive
            };
        }

        public void RefreshLocalization()
        {
            var loc = LocalizationService.Instance;
            if (!string.IsNullOrEmpty(NameResourceKey))
            {
                Name = loc.GetString(NameResourceKey, Name);
            }

            if (!string.IsNullOrEmpty(CategoryResourceKey))
            {
                Category = loc.GetString(CategoryResourceKey, Category);
            }

            if (!string.IsNullOrEmpty(StatusResourceKey))
            {
                Status = loc.GetString(StatusResourceKey, Status);
            }
        }

        public StatusCategory StatusType
        {
            get => _statusType;
            set
            {
                if (_statusType != value)
                {
                    _statusType = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(BadgeBackground));
                    OnPropertyChanged(nameof(BadgeForeground));
                    OnPropertyChanged(nameof(BadgeBorder));
                }
            }
        }

        public string Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive != value)
                {
                    _isActive = value;
                    OnPropertyChanged();
                }
            }
        }

        // Цвета бейджа статуса (соответствуют палитре приложения п. 1.2.2)
        public string BadgeBackground => StatusType switch
        {
            StatusCategory.Primary => "#1E1B4B",
            StatusCategory.Accent => "#2E1065",
            StatusCategory.Success => "#064E3B",
            StatusCategory.Error => "#450A0A",
            StatusCategory.Info => "#083344",
            StatusCategory.Warning => "#451A03",
            _ => "#1E293B"
        };

        public string BadgeForeground => StatusType switch
        {
            StatusCategory.Primary => "#93C5FD",
            StatusCategory.Accent => "#C4B5FD",
            StatusCategory.Success => "#34D399",
            StatusCategory.Error => "#F87171",
            StatusCategory.Info => "#22D3EE",
            StatusCategory.Warning => "#FBBF24",
            _ => "#94A3B8"
        };

        public string BadgeBorder => StatusType switch
        {
            StatusCategory.Primary => "#3B82F6",
            StatusCategory.Accent => "#8B5CF6",
            StatusCategory.Success => "#10B981",
            StatusCategory.Error => "#EF4444",
            StatusCategory.Info => "#06B6D4",
            StatusCategory.Warning => "#F59E0B",
            _ => "#475569"
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private static DataGridSampleItem CreateSampleItem(
            int id,
            string nameKey,
            string fallbackName,
            string categoryKey,
            string fallbackCategory,
            string statusKey,
            string fallbackStatus,
            StatusCategory statusType,
            DateTime date,
            bool isActive)
        {
            var loc = LocalizationService.Instance;
            return new DataGridSampleItem
            {
                Id = id,
                NameResourceKey = nameKey,
                Name = loc.GetString(nameKey, fallbackName),
                CategoryResourceKey = categoryKey,
                Category = loc.GetString(categoryKey, fallbackCategory),
                StatusResourceKey = statusKey,
                Status = loc.GetString(statusKey, fallbackStatus),
                StatusType = statusType,
                Date = date,
                IsActive = isActive
            };
        }

        /// <summary>
        /// Создает набор демонстрационных строк таблицы, демонстрирующих все цвета палитры
        /// </summary>
        public static ObservableCollection<DataGridSampleItem> GetSampleItems()
        {
            return new ObservableCollection<DataGridSampleItem>
            {
                CreateSampleItem(
                    101,
                    "Controls_Sample_101_Name", "Модуль авторизации OAuth 2.0",
                    "Controls_Sample_101_Cat", "Безопасность",
                    "Controls_Status_Success", "Успешно",
                    StatusCategory.Success,
                    DateTime.Now.AddDays(-6).AddHours(2),
                    true),
                CreateSampleItem(
                    102,
                    "Controls_Sample_102_Name", "Парсер сетевых пакетов TCP/IP",
                    "Controls_Sample_102_Cat", "Сетевой стек",
                    "Controls_Status_SyncFailed", "Сбой синхронизации",
                    StatusCategory.Error,
                    DateTime.Now.AddDays(-5).AddHours(5),
                    false),
                CreateSampleItem(
                    103,
                    "Controls_Sample_103_Name", "Интеграция API GraphQL Gateway",
                    "Controls_Sample_103_Cat", "Интеграция",
                    "Controls_Status_AccentTask", "Акцентная задача",
                    StatusCategory.Accent,
                    DateTime.Now.AddDays(-4).AddHours(3),
                    true),
                CreateSampleItem(
                    104,
                    "Controls_Sample_104_Name", "Компилятор шейдеров DirectX 12",
                    "Controls_Sample_104_Cat", "Рендеринг",
                    "Controls_Status_InProgress", "В обработке",
                    StatusCategory.Info,
                    DateTime.Now.AddDays(-3).AddHours(1),
                    true),
                CreateSampleItem(
                    105,
                    "Controls_Sample_105_Name", "Ядро сервиса очередей сообщений",
                    "Controls_Sample_105_Cat", "Инфраструктура",
                    "Controls_Status_MainThread", "Основной поток",
                    StatusCategory.Primary,
                    DateTime.Now.AddDays(-2).AddHours(4),
                    true),
                CreateSampleItem(
                    106,
                    "Controls_Sample_106_Name", "Кэш-провайдер Redis Cluster",
                    "Controls_Sample_106_Cat", "База данных",
                    "Controls_Status_PendingApproval", "Ожидание подтверждения",
                    StatusCategory.Warning,
                    DateTime.Now.AddDays(-1).AddHours(7),
                    true),
                CreateSampleItem(
                    107,
                    "Controls_Sample_107_Name", "Генератор PDF-отчетов аналитики",
                    "Controls_Sample_107_Cat", "Документооборот",
                    "Controls_Status_Success", "Успешно",
                    StatusCategory.Success,
                    DateTime.Now.AddHours(-6),
                    true),
                CreateSampleItem(
                    108,
                    "Controls_Sample_108_Name", "Служба фонового бэкапа хранилища",
                    "Controls_Sample_108_Cat", "Резервное копирование",
                    "Controls_Status_ChecksumFailed", "Сбой контрольной суммы",
                    StatusCategory.Error,
                    DateTime.Now.AddHours(-2),
                    false)
            };
        }
    }
}
