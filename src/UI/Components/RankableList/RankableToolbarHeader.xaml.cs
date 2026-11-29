using System.Collections;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using DynamicThemeColor.Model.Filters;
using Playnite.SDK;

namespace DynamicThemeColor.UI.Components.RankableList;

public partial class RankableToolbarHeader {
    public static readonly DependencyProperty AdditionalButtonsProperty = DependencyProperty.Register(
        nameof(AdditionalButtons), typeof(ObservableCollection<FrameworkElement>), typeof(RankableToolbarHeader),
        new PropertyMetadata(null));

    public ObservableCollection<FrameworkElement> AdditionalButtons {
        get => (ObservableCollection<FrameworkElement>)GetValue(AdditionalButtonsProperty);
        set => SetValue(AdditionalButtonsProperty, value);
    }

    public static readonly DependencyProperty AdditionalButtonsAlignmentProperty = DependencyProperty.Register(
        nameof(AdditionalButtonsAlignment), typeof(HorizontalAlignment), typeof(RankableToolbarHeader),
        new PropertyMetadata(HorizontalAlignment.Left));

    public HorizontalAlignment AdditionalButtonsAlignment {
        get { return (HorizontalAlignment)GetValue(AdditionalButtonsAlignmentProperty); }
        set { SetValue(AdditionalButtonsAlignmentProperty, value); }
    }

    public static readonly DependencyProperty TargetSelectorProperty = DependencyProperty.Register(
        nameof(TargetSelector), typeof(Selector), typeof(RankableToolbarHeader),
        new PropertyMetadata(null, OnTargetSelectorChanged));

    public Selector TargetSelector {
        get { return (Selector)GetValue(TargetSelectorProperty); }
        set { SetValue(TargetSelectorProperty, value); }
    }

    private IList TargetList => TargetSelector?.ItemsSource as IList;

    public ICommand RemoveCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }

    public RankableToolbarHeader() {
        AdditionalButtons = [];

        RemoveCommand = new RelayCommand(RemoveItem, CanRemoveItem);
        EditCommand = new RelayCommand(EditItem, CanEditItem);
        MoveUpCommand = new RelayCommand(MoveItemUp, CanMoveItemUp);
        MoveDownCommand = new RelayCommand(MoveItemDown, CanMoveItemDown);

        InitializeComponent();
    }

    private static void OnTargetSelectorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
        if (d is not RankableToolbarHeader) return;

        if (e.OldValue is Selector oldSelector) {
            oldSelector.SelectionChanged -= OnTargetSelectionChanged;
        }
        if (e.NewValue is Selector newSelector) {
            newSelector.SelectionChanged += OnTargetSelectionChanged;
        }
        CommandManager.InvalidateRequerySuggested();
    }

    private static void OnTargetSelectionChanged(object sender, SelectionChangedEventArgs e) {
        CommandManager.InvalidateRequerySuggested();
    }

    private bool CanRemoveItem() =>
        TargetSelector?.SelectedItem is { } item &&
        TargetList is { } list &&
        list.Contains(item);

    private void RemoveItem() {
        if (TargetList is not { } list||
            TargetSelector?.SelectedItem is not { } item) return;

        int idx = list.IndexOf(item);
        if (idx < 0) return;

        if (TargetSelector is DataGrid grid) {
            grid.CancelEdit(DataGridEditingUnit.Row);
        }

        list.RemoveAt(idx);
        if (list.Count > 0) {
            int newIdx = idx >= list.Count ? list.Count - 1 : idx;
            TargetSelector.SelectedItem = list[newIdx];
        } else TargetSelector.SelectedItem = null;
    }

    private bool CanEditItem() => TargetSelector?.SelectedItem is IEditableItem editable && editable.CanEdit();

    private void EditItem() {
        if (TargetSelector?.SelectedItem is not IEditableItem editable) return;
        editable.Edit();
    }

    private bool CanMoveItemUp() =>
        TargetSelector?.SelectedItem is { } item &&
        TargetList is { } list &&
        list.IndexOf(item) > 0;

    private void MoveItemUp() {
        if (TargetList is not { } list || TargetSelector?.SelectedItem is not { } item) return;
        int index = list.IndexOf(item);
        if (index <= 0) return;

        if (TargetSelector is DataGrid grid) {
            grid.CommitEdit(DataGridEditingUnit.Row, true);
        }

        list.RemoveAt(index);
        list.Insert(index - 1, item);
        TargetSelector.SelectedItem = item;
    }

    private bool CanMoveItemDown() =>
        TargetSelector?.SelectedItem is { } item &&
        TargetList is { } list &&
        list.IndexOf(item) is >= 0 and var idx &&
        idx < list.Count - 1;

    private void MoveItemDown() {
        if (TargetList is not { } list || TargetSelector?.SelectedItem is not { } item) return;
        int index = list.IndexOf(item);
        if (index < 0 || index >= list.Count - 1) return;

        if (TargetSelector is DataGrid grid) {
            grid.CommitEdit(DataGridEditingUnit.Row, true);
        }

        list.RemoveAt(index);
        list.Insert(index + 1, item);
        TargetSelector.SelectedItem = item;
    }

    private void AdditionalButtons_Updated(object sender, DataTransferEventArgs e) {
        if (sender is not ItemsControl itemsControl) return;

        double minWidth = (double)itemsControl.FindResource("ToolbarButtonWidth");
        Thickness margin = (Thickness)itemsControl.FindResource("Layout.Spacing.BetweenTrailing");

        foreach (object item in itemsControl.Items) {
            if (itemsControl.ItemContainerGenerator.ContainerFromItem(item) is not FrameworkElement element) continue;
            element.MinWidth = minWidth;
            element.Margin = margin;
        }
    }
}
