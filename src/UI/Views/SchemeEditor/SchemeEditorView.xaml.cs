using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using DynamicThemeColor.UI.ViewModels.SchemeEditor;
using JetBrains.Annotations;

namespace DynamicThemeColor.UI.Views.SchemeEditor;

public partial class SchemeEditorView  {
    [CanBeNull] private Window hostWindow;

    public SchemeEditorView() {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e) {
        hostWindow = Window.GetWindow(this);
        if (hostWindow is null) return;
        hostWindow.Closing += OnHostWindowClosing;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e) {
        if (hostWindow is null) return;
        hostWindow.Closing -= OnHostWindowClosing;
        hostWindow = null;
    }

    private void OnHostWindowClosing([CanBeNull] object sender, CancelEventArgs e) {
        /*MessageBoxResult result = MessageBox.Show(
            "Are you sure you want to close?",
            "Confirm Close",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            e.Cancel = true;
        }*/
    }

    private void SaveCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        => CanExecuteVmCommand(e, (DataContext as SchemeEditorViewModel)?.SaveCommand);

    private void SaveCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        => ExecuteVmCommand(e, (DataContext as SchemeEditorViewModel)?.SaveCommand);

    private void SaveAsCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        => CanExecuteVmCommand(e, (DataContext as SchemeEditorViewModel)?.SaveAsCommand);

    private void SaveAsCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        => ExecuteVmCommand(e, (DataContext as SchemeEditorViewModel)?.SaveAsCommand);

    private void OpenCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        => CanExecuteVmCommand(e, (DataContext as SchemeEditorViewModel)?.OpenCommand);

    private void OpenCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        => ExecuteVmCommand(e, (DataContext as SchemeEditorViewModel)?.OpenCommand);

    private void CloseCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e) {
        e.CanExecute = hostWindow is not null;
        e.Handled = true;
    }

    private void CloseCommand_Executed(object sender, ExecutedRoutedEventArgs e) {
        hostWindow?.Close();
        e.Handled = true;
    }

    private void CanExecuteVmCommand(CanExecuteRoutedEventArgs e, [CanBeNull] ICommand command) {
        e.CanExecute = DataContext is SchemeEditorViewModel && command?.CanExecute(e.Parameter) == true;
        e.Handled = true;
    }

    private void ExecuteVmCommand(ExecutedRoutedEventArgs e, [CanBeNull] ICommand command) {
        if (DataContext is not SchemeEditorViewModel || command?.CanExecute(e.Parameter) != true)
            return;

        command.Execute(e.Parameter);
        e.Handled = true;
    }
}
