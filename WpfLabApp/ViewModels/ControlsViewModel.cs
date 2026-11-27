using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using WpfLabApp.Common;
using WpfLabApp.Models;
using WpfLabApp.Models.Personalization;
using WpfLabApp.Services.Implementations;

namespace WpfLabApp.ViewModels;

/// <summary>
/// Модель представления вкладки «1.3. Элементы управления» (ТЗ 1.3 + Лаб 2).
/// Управляет данными TreeView, DataGrid (основной и целевой), ProgressBar, меню и журналом событий.
/// </summary>
public class ControlsViewModel : ObservableObject
{
    private static readonly (string Key, string Fallback)[] AvailableStatusDefinitions =
    {
        ("Controls_Status_Success", "Успешно"),
        ("Controls_Status_InProgress", "В обработке"),
        ("Controls_Status_MainThread", "Основной поток"),
        ("Controls_Status_AccentTask", "Акцентная задача"),
        ("Controls_Status_PendingApproval", "Ожидание подтверждения"),
        ("Controls_Status_SyncFailed", "Сбой синхронизации")
    };

    private static readonly (string Key, string Fallback)[] AllKnownStatusDefinitions =
    {
        ("Controls_Status_Success", "Успешно"),
        ("Controls_Status_InProgress", "В обработке"),
        ("Controls_Status_MainThread", "Основной поток"),
        ("Controls_Status_AccentTask", "Акцентная задача"),
        ("Controls_Status_PendingApproval", "Ожидание подтверждения"),
        ("Controls_Status_SyncFailed", "Сбой синхронизации"),
        ("Controls_Status_ChecksumFailed", "Сбой контрольной суммы")
    };

    private string _eventLog;
    private string _selectedTreeItemText;
    private string _selectedDataGridItemText;
    private double _progressValue = 75;
    private bool _isIndeterminateActive = true;
    private ProjectTreeNode? _selectedNode;
    private DataGridSampleItem? _selectedItem;
    private DataGridSampleItem? _selectedTargetItem;
    private DataGridSampleItem? _copiedItem;

    private DateTime? _lastLogTimestamp;
    private Func<string>? _lastLogFormatter;
    private Func<string> _inspectorFormatter;

    private string _editName = string.Empty;
    private string _editCategory = string.Empty;
    private string _editStatus;
    private StatusCategory _editStatusType = StatusCategory.Info;
    private bool _editIsActive = true;

    public ObservableCollection<ProjectTreeNode> ProjectNodes { get; }
    public ObservableCollection<DataGridSampleItem> DataItems { get; }
    public ObservableCollection<DataGridSampleItem> TargetDataItems { get; } = new();

    public IReadOnlyList<StatusCategory> AvailableStatusTypes { get; } = Enum.GetValues<StatusCategory>();
    public ObservableCollection<string> AvailableStatuses { get; } = new();

    public string EventLog
    {
        get => _eventLog;
        set => SetProperty(ref _eventLog, value);
    }

    public string SelectedTreeItemText
    {
        get => _selectedTreeItemText;
        set => SetProperty(ref _selectedTreeItemText, value);
    }

    public string SelectedDataGridItemText
    {
        get => _selectedDataGridItemText;
        set => SetProperty(ref _selectedDataGridItemText, value);
    }

    public double ProgressValue
    {
        get => _progressValue;
        set => SetProperty(ref _progressValue, Math.Clamp(value, 0, 100));
    }

    public bool IsIndeterminateActive
    {
        get => _isIndeterminateActive;
        set => SetProperty(ref _isIndeterminateActive, value);
    }

    public ProjectTreeNode? SelectedNode
    {
        get => _selectedNode;
        set
        {
            if (SetProperty(ref _selectedNode, value) && value != null)
            {
                var node = value;
                SelectedTreeItemText = FormatSelectedTreeItem(node);
                LogLocalizedEvent(() => Format("Controls_Log_TreeNodeSelected", node.Name, node.NodeType));
            }
        }
    }

    public DataGridSampleItem? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (SetProperty(ref _selectedItem, value))
            {
                if (value != null)
                {
                    var item = value;
                    EditName = item.Name;
                    EditCategory = item.Category;
                    EditStatus = item.Status;
                    EditStatusType = item.StatusType;
                    EditIsActive = item.IsActive;
                    UpdateSelectedItemInspector(item);
                    LogLocalizedEvent(() => Format("Controls_Log_GridRowSelected", item.Id, item.Name, item.Status));
                }
                else
                {
                    SetInspectorMessage(() => L(
                        "Controls_VM_GridSelectHint",
                        "Выберите строку в таблице выше для просмотра подробной информации"));
                }
            }
        }
    }

    public DataGridSampleItem? SelectedTargetItem
    {
        get => _selectedTargetItem;
        set => SetProperty(ref _selectedTargetItem, value);
    }

    public string EditName
    {
        get => _editName;
        set => SetProperty(ref _editName, value);
    }

    public string EditCategory
    {
        get => _editCategory;
        set => SetProperty(ref _editCategory, value);
    }

    public string EditStatus
    {
        get => _editStatus;
        set => SetProperty(ref _editStatus, value);
    }

    public StatusCategory EditStatusType
    {
        get => _editStatusType;
        set => SetProperty(ref _editStatusType, value);
    }

    public bool EditIsActive
    {
        get => _editIsActive;
        set => SetProperty(ref _editIsActive, value);
    }

    public RelayCommand AddRowCommand { get; }
    public RelayCommand UpdateRowCommand { get; }
    public RelayCommand DeleteRowCommand { get; }
    public RelayCommand ResetRowsCommand { get; }
    public RelayCommand CopyRowCommand { get; }
    public RelayCommand PasteRowCommand { get; }
    public RelayCommand DeleteTargetRowCommand { get; }
    public RelayCommand<object?> ToggleActiveCommand { get; }

    public RelayCommand ExpandAllTreeCommand { get; }
    public RelayCommand CollapseAllTreeCommand { get; }
    public RelayCommand<object?> ExpandSelectedNodeCommand { get; }
    public RelayCommand<object?> CollapseSelectedNodeCommand { get; }
    public RelayCommand<object?> CopyNodeNameCommand { get; }

    public RelayCommand<object?> SetProgressCommand { get; }
    public RelayCommand<object?> MenuActionCommand { get; }

    public ControlsViewModel()
    {
        _eventLog = L(
            "Controls_VM_EventLogInitial",
            "Готово • Выполните действие в меню, таблице или дереве для фиксации события");
        _selectedTreeItemText = L(
            "Controls_VM_TreeInitial",
            "WpfLabApp (Решение) — Корневой проект .NET 8");
        _inspectorFormatter = () => L(
            "Controls_VM_GridSelectHint",
            "Выберите строку в таблице выше для просмотра подробной информации");
        _selectedDataGridItemText = _inspectorFormatter();
        _editStatus = L("Controls_Status_InProgress", "В обработке");

        PopulateAvailableStatuses();

        ProjectNodes = ProjectTreeNode.GetSampleProjectStructure();
        AttachTreeNodeListeners(ProjectNodes);

        DataItems = DataGridSampleItem.GetSampleItems();

        AddRowCommand = new RelayCommand(AddNewItem);
        UpdateRowCommand = new RelayCommand(UpdateSelectedItem, () => SelectedItem != null);
        DeleteRowCommand = new RelayCommand(DeleteSelectedItem, () => SelectedItem != null);
        ResetRowsCommand = new RelayCommand(ResetItems);
        CopyRowCommand = new RelayCommand(CopySelectedItem, () => SelectedItem != null);
        PasteRowCommand = new RelayCommand(PasteCopiedItem, () => _copiedItem != null);
        DeleteTargetRowCommand = new RelayCommand(DeleteSelectedTargetItem, () => SelectedTargetItem != null);
        ToggleActiveCommand = new RelayCommand<object?>(ToggleItemActive, p => (p as DataGridSampleItem ?? SelectedItem) != null);

        ExpandAllTreeCommand = new RelayCommand(() => SetTreeExpansion(true));
        CollapseAllTreeCommand = new RelayCommand(() => SetTreeExpansion(false));
        ExpandSelectedNodeCommand = new RelayCommand<object?>(p => SetSingleNodeExpansion(p as ProjectTreeNode ?? SelectedNode, true), p => (p as ProjectTreeNode ?? SelectedNode) != null);
        CollapseSelectedNodeCommand = new RelayCommand<object?>(p => SetSingleNodeExpansion(p as ProjectTreeNode ?? SelectedNode, false), p => (p as ProjectTreeNode ?? SelectedNode) != null);
        CopyNodeNameCommand = new RelayCommand<object?>(CopyNodeName, p => (p as ProjectTreeNode ?? SelectedNode) != null);

        SetProgressCommand = new RelayCommand<object?>(SetProgress);
        MenuActionCommand = new RelayCommand<object?>(p =>
        {
            string rawParam = p?.ToString() ?? string.Empty;
            LogLocalizedEvent(() => Format("Controls_Log_MenuAction", ResolveMenuParameter(rawParam)));
        });

        LocalizationService.Instance.LanguageChanged += OnLanguageChanged;
    }

    public void LogEvent(string action)
    {
        _lastLogTimestamp = DateTime.Now;
        _lastLogFormatter = null;
        EventLog = $"[{_lastLogTimestamp:HH:mm:ss}] {action}";
    }

    private void LogLocalizedEvent(Func<string> messageFactory)
    {
        _lastLogTimestamp = DateTime.Now;
        _lastLogFormatter = messageFactory;
        EventLog = $"[{_lastLogTimestamp:HH:mm:ss}] {messageFactory()}";
    }

    private void SetInspectorMessage(Func<string> formatter)
    {
        _inspectorFormatter = formatter;
        SelectedDataGridItemText = formatter();
    }

    private void UpdateSelectedItemInspector(DataGridSampleItem item)
    {
        SetInspectorMessage(() => FormatInspector(item));
    }

    private static string FormatInspector(DataGridSampleItem item)
    {
        string activeText = item.IsActive
            ? L("Controls_VM_Yes", "Да")
            : L("Controls_VM_No", "Нет");
        return Format("Controls_VM_InspectorFormat", item.Id, item.Name, item.Category, item.Status, activeText);
    }

    private static string FormatSelectedTreeItem(ProjectTreeNode node)
    {
        return $"{node.Icon} {node.Name} — {node.Info} ({node.NodeType})";
    }

    private void OnLanguageChanged(LanguageOption _)
    {
        bool editNameMatchesSelected = SelectedItem != null && string.Equals(EditName, SelectedItem.Name, StringComparison.Ordinal);
        bool editCategoryMatchesSelected = SelectedItem != null && string.Equals(EditCategory, SelectedItem.Category, StringComparison.Ordinal);
        bool editStatusMatchesSelected = SelectedItem != null && string.Equals(EditStatus, SelectedItem.Status, StringComparison.Ordinal);

        int selectedStatusIndex = -1;
        for (int i = 0; i < AvailableStatuses.Count; i++)
        {
            if (string.Equals(AvailableStatuses[i], EditStatus, StringComparison.Ordinal))
            {
                selectedStatusIndex = i;
                break;
            }
        }

        foreach (var node in ProjectNodes)
        {
            node.RefreshLocalization();
        }

        foreach (var item in DataItems)
        {
            item.RefreshLocalization();
        }

        foreach (var item in TargetDataItems)
        {
            item.RefreshLocalization();
        }

        _copiedItem?.RefreshLocalization();

        PopulateAvailableStatuses();

        if (SelectedItem != null)
        {
            if (editNameMatchesSelected)
            {
                EditName = SelectedItem.Name;
            }

            if (editCategoryMatchesSelected)
            {
                EditCategory = SelectedItem.Category;
            }

            if (editStatusMatchesSelected)
            {
                EditStatus = SelectedItem.Status;
            }
            else if (selectedStatusIndex >= 0 && selectedStatusIndex < AvailableStatuses.Count)
            {
                EditStatus = AvailableStatuses[selectedStatusIndex];
            }
        }
        else if (selectedStatusIndex >= 0 && selectedStatusIndex < AvailableStatuses.Count)
        {
            EditStatus = AvailableStatuses[selectedStatusIndex];
        }

        SelectedTreeItemText = SelectedNode != null
            ? FormatSelectedTreeItem(SelectedNode)
            : L("Controls_VM_TreeInitial", "WpfLabApp (Решение) — Корневой проект .NET 8");

        SelectedDataGridItemText = _inspectorFormatter();

        if (_lastLogTimestamp == null)
        {
            EventLog = L(
                "Controls_VM_EventLogInitial",
                "Готово • Выполните действие в меню, таблице или дереве для фиксации события");
        }
        else if (_lastLogFormatter != null)
        {
            EventLog = $"[{_lastLogTimestamp:HH:mm:ss}] {_lastLogFormatter()}";
        }
    }

    private void PopulateAvailableStatuses()
    {
        for (int i = 0; i < AvailableStatusDefinitions.Length; i++)
        {
            var (key, fallback) = AvailableStatusDefinitions[i];
            string localized = L(key, fallback);
            if (i < AvailableStatuses.Count)
            {
                if (!string.Equals(AvailableStatuses[i], localized, StringComparison.Ordinal))
                {
                    AvailableStatuses[i] = localized;
                }
            }
            else
            {
                AvailableStatuses.Add(localized);
            }
        }
    }

    private void AddNewItem()
    {
        int nextId = DataItems.Count > 0 ? DataItems.Max(i => i.Id) + 1 : 101;
        bool useDefaultName = string.IsNullOrWhiteSpace(EditName);
        bool useDefaultCategory = string.IsNullOrWhiteSpace(EditCategory);
        bool useDefaultStatus = string.IsNullOrWhiteSpace(EditStatus);

        string name = useDefaultName ? Format("Controls_VM_DefaultTaskName", nextId) : EditName.Trim();
        string category = useDefaultCategory ? L("Controls_VM_DefaultCategory", "Очередь обработки") : EditCategory.Trim();
        string status = useDefaultStatus ? GetDefaultStatusText(EditStatusType) : EditStatus.Trim();

        var newItem = new DataGridSampleItem
        {
            Id = nextId,
            Name = name,
            Category = category,
            CategoryResourceKey = useDefaultCategory ? "Controls_VM_DefaultCategory" : null,
            Status = status,
            StatusResourceKey = ResolveStatusResourceKey(status, useDefaultStatus ? EditStatusType : null),
            StatusType = EditStatusType,
            Date = DateTime.Now,
            IsActive = EditIsActive
        };

        DataItems.Add(newItem);
        SelectedItem = newItem;
        LogLocalizedEvent(() => Format("Controls_Log_RowAdded", newItem.Id, newItem.Name));
    }

    private void UpdateSelectedItem()
    {
        if (SelectedItem == null) return;

        var item = SelectedItem;
        string newName = string.IsNullOrWhiteSpace(EditName) ? item.Name : EditName.Trim();
        if (!string.Equals(newName, item.Name, StringComparison.Ordinal))
        {
            item.NameResourceKey = null;
        }
        item.Name = newName;

        string newCategory = string.IsNullOrWhiteSpace(EditCategory) ? item.Category : EditCategory.Trim();
        if (!string.Equals(newCategory, item.Category, StringComparison.Ordinal))
        {
            item.CategoryResourceKey = null;
        }
        item.Category = newCategory;

        bool useDefaultStatus = string.IsNullOrWhiteSpace(EditStatus);
        string newStatus = useDefaultStatus ? GetDefaultStatusText(EditStatusType) : EditStatus.Trim();
        item.Status = newStatus;
        item.StatusResourceKey = ResolveStatusResourceKey(newStatus, useDefaultStatus ? EditStatusType : null);
        item.StatusType = EditStatusType;
        item.IsActive = EditIsActive;
        item.Date = DateTime.Now;

        UpdateSelectedItemInspector(item);
        LogLocalizedEvent(() => Format("Controls_Log_RowUpdated", item.Id, item.Name));
    }

    private void DeleteSelectedItem()
    {
        if (SelectedItem == null) return;

        var removed = SelectedItem;
        DataItems.Remove(removed);
        SelectedItem = DataItems.FirstOrDefault();
        SetInspectorMessage(() => Format("Controls_Log_RowDeletedInspector", removed.Id));
        LogLocalizedEvent(() => Format("Controls_Log_RowDeleted", removed.Id, ResolveItemName(removed)));
    }

    private void ResetItems()
    {
        DataItems.Clear();
        foreach (var item in DataGridSampleItem.GetSampleItems())
        {
            DataItems.Add(item);
        }

        TargetDataItems.Clear();
        SelectedItem = null;
        SelectedTargetItem = null;
        SetInspectorMessage(() => L(
            "Controls_Log_GridResetInspector",
            "Таблица сброшена к начальным 8 демонстрационным строкам"));
        LogLocalizedEvent(() => L(
            "Controls_Log_GridReset",
            "Основная таблица сброшена к 8 строкам, целевая таблица очищена"));
    }

    private void CopySelectedItem()
    {
        if (SelectedItem == null) return;

        var copied = SelectedItem.Clone();
        _copiedItem = copied;
        try
        {
            Clipboard.SetText($"#{copied.Id} {copied.Name} [{copied.Category}] - {copied.Status}");
        }
        catch
        {
            // Игнорируем возможную блокировку буфера обмена Windows
        }

        CommandManager.InvalidateRequerySuggested();
        LogLocalizedEvent(() => Format("Controls_Log_RowCopied", copied.Id, ResolveItemName(copied)));
    }

    private void PasteCopiedItem()
    {
        if (_copiedItem == null) return;

        var pasted = _copiedItem.Clone();
        pasted.Id = TargetDataItems.Count > 0 ? TargetDataItems.Max(i => i.Id) + 1 : 201;
        pasted.Date = DateTime.Now;

        TargetDataItems.Add(pasted);
        SelectedTargetItem = pasted;
        LogLocalizedEvent(() => Format("Controls_Log_RowPasted", pasted.Id, pasted.Name));
    }

    private void DeleteSelectedTargetItem()
    {
        if (SelectedTargetItem == null) return;

        var removed = SelectedTargetItem;
        TargetDataItems.Remove(removed);
        SelectedTargetItem = TargetDataItems.FirstOrDefault();
        LogLocalizedEvent(() => Format("Controls_Log_TargetRowDeleted", removed.Id, ResolveItemName(removed)));
    }

    private void ToggleItemActive(object? parameter)
    {
        var item = parameter as DataGridSampleItem ?? SelectedItem;
        if (item == null) return;

        item.IsActive = !item.IsActive;
        if (item == SelectedItem)
        {
            EditIsActive = item.IsActive;
            UpdateSelectedItemInspector(item);
        }

        int itemId = item.Id;
        bool isActiveSnapshot = item.IsActive;
        LogLocalizedEvent(() => Format(
            "Controls_Log_ActiveToggled",
            itemId,
            isActiveSnapshot
                ? L("Controls_VM_Active", "Активен")
                : L("Controls_VM_Inactive", "Неактивен")));
    }

    private void SetProgress(object? parameter)
    {
        string raw = parameter?.ToString()?.Trim() ?? string.Empty;
        if (!double.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double value))
        {
            return;
        }

        if (raw.StartsWith('+') || raw.StartsWith('-'))
        {
            ProgressValue += value;
        }
        else
        {
            ProgressValue = value;
        }

        double progressSnapshot = ProgressValue;
        LogLocalizedEvent(() => Format("Controls_Log_ProgressSet", progressSnapshot));
    }

    private void SetTreeExpansion(bool expand)
    {
        void Recurse(IEnumerable<ProjectTreeNode> nodes)
        {
            foreach (var node in nodes)
            {
                node.IsExpanded = expand;
                if (node.Children.Count > 0)
                {
                    Recurse(node.Children);
                }
            }
        }

        Recurse(ProjectNodes);
        if (!expand && ProjectNodes.Count > 0)
        {
            ProjectNodes[0].IsExpanded = true;
        }

        LogLocalizedEvent(() => expand
            ? L("Controls_Log_TreeExpandAll", "Все узлы дерева развернуты")
            : L("Controls_Log_TreeCollapseAll", "Все вложенные ветки дерева свернуты"));
    }

    private void SetSingleNodeExpansion(ProjectTreeNode? node, bool expand)
    {
        if (node == null) return;
        node.IsExpanded = expand;
        LogLocalizedEvent(() => Format(
            expand ? "Controls_Log_TreeNodeExpanded" : "Controls_Log_TreeNodeCollapsed",
            node.Name));
    }

    private void CopyNodeName(object? parameter)
    {
        var node = parameter as ProjectTreeNode ?? SelectedNode;
        if (node == null) return;

        try
        {
            Clipboard.SetText(node.Name);
        }
        catch
        {
            // Игнорируем блокировку буфера обмена
        }

        LogLocalizedEvent(() => Format("Controls_Log_TreeNodeCopied", node.Name));
    }

    private void AttachTreeNodeListeners(IEnumerable<ProjectTreeNode> nodes)
    {
        foreach (var node in nodes)
        {
            node.PropertyChanged += OnTreeNodePropertyChanged;
            if (node.Children.Count > 0)
            {
                AttachTreeNodeListeners(node.Children);
            }
        }
    }

    private void OnTreeNodePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ProjectTreeNode.IsSelected) && sender is ProjectTreeNode node && node.IsSelected)
        {
            SelectedNode = node;
        }
    }

    private static string ResolveItemName(DataGridSampleItem item)
    {
        return string.IsNullOrEmpty(item.NameResourceKey)
            ? item.Name
            : L(item.NameResourceKey, item.Name);
    }

    private static string ResolveMenuParameter(string rawParam)
    {
        return string.IsNullOrEmpty(rawParam) ? rawParam : L(rawParam, rawParam);
    }

    private static string? ResolveStatusResourceKey(string statusText, StatusCategory? defaultCategory)
    {
        if (defaultCategory.HasValue)
        {
            return GetDefaultStatusKey(defaultCategory.Value);
        }

        foreach (var (key, fallback) in AllKnownStatusDefinitions)
        {
            if (string.Equals(L(key, fallback), statusText, StringComparison.OrdinalIgnoreCase))
            {
                return key;
            }
        }

        return null;
    }

    private static string GetDefaultStatusKey(StatusCategory category) => category switch
    {
        StatusCategory.Success => "Controls_Status_Success",
        StatusCategory.Error => "Controls_Status_SyncFailed",
        StatusCategory.Accent => "Controls_Status_AccentTask",
        StatusCategory.Info => "Controls_Status_InProgress",
        StatusCategory.Primary => "Controls_Status_MainThread",
        StatusCategory.Warning => "Controls_Status_PendingApproval",
        _ => "Controls_Status_InProgress"
    };

    private static string GetDefaultStatusText(StatusCategory category) => category switch
    {
        StatusCategory.Success => L("Controls_Status_Success", "Успешно"),
        StatusCategory.Error => L("Controls_Status_SyncFailed", "Сбой синхронизации"),
        StatusCategory.Accent => L("Controls_Status_AccentTask", "Акцентная задача"),
        StatusCategory.Info => L("Controls_Status_InProgress", "В обработке"),
        StatusCategory.Primary => L("Controls_Status_MainThread", "Основной поток"),
        StatusCategory.Warning => L("Controls_Status_PendingApproval", "Ожидание подтверждения"),
        _ => L("Controls_Status_InProgress", "В обработке")
    };

    private static string L(string key, string fallback) =>
        LocalizationService.Instance.GetString(key, fallback);

    private static string Format(string key, params object[] args) =>
        LocalizationService.Instance.Format(key, args);
}
