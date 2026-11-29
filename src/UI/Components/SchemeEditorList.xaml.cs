using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DynamicThemeColor.Model;
using DynamicThemeColor.UI.ViewModels.SchemeEditor;
using Playnite.SDK;

namespace DynamicThemeColor.UI.Components;

public partial class SchemeEditorList {
    public ICommand AddVariableCommand { get; set; }

    public static readonly DependencyProperty ValuesProperty = DependencyProperty.Register(
        nameof(Values), typeof(ObservableCollection<EditorBrushPropertyViewModel>), typeof(SchemeEditorList),
        new PropertyMetadata(new ObservableCollection<EditorBrushPropertyViewModel>()));

    public ObservableCollection<EditorBrushPropertyViewModel> Values {
        get { return (ObservableCollection<EditorBrushPropertyViewModel>)GetValue(ValuesProperty); }
        set { SetValue(ValuesProperty, value); }
    }

    private BrushType[] AvailableBrushTypes { get; }

    public SchemeEditorList() {
        AddVariableCommand = new RelayCommand(ExecuteAddVariable);
        AvailableBrushTypes = (BrushType[])Enum.GetValues(typeof(BrushType));

        InitializeComponent();
    }

    private void ExecuteAddVariable() {
        Values.Add(new EditorBrushPropertyViewModel(AvailableBrushTypes));
    }

    private void UIElement_OnGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) {
        if (sender is FrameworkElement { DataContext: EditorBrushPropertyViewModel vm }) {
            vm.OnTextBoxFocusChanged(true);
        }

        if (sender is TextBox textBox) {
            textBox.SelectAll();
        }
    }

    private void UIElement_OnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) {
        if (sender is FrameworkElement { DataContext: EditorBrushPropertyViewModel vm }) {
            vm.OnTextBoxFocusChanged(false);
        }
    }
}

