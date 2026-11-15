using System.Collections.Generic;
using System.Linq;
using System.Windows;
using DynamicThemeColor.Model;
using Playnite.SDK;

namespace DynamicThemeColor.UI.ViewModels;

public class SchemeSelectorViewModel : ObservableObject {
    public RegisteredColorScheme SelectedItem { get; set => SetValue(ref field, value); }
    public IEnumerable<RegisteredColorScheme> Candidates { get; }
    public string DescriptionMessage { get; }
    public bool RememberChoice { get; set => SetValue(ref field, value); } = true;

    public RelayCommand<Window> SelectCommand { get; }

    public SchemeSelectorViewModel(IEnumerable<RegisteredColorScheme> candidates, string theme) {
        Candidates = candidates;
        SelectedItem = Candidates?.FirstOrDefault();

        DescriptionMessage = string.Format(
            ResourceProvider.GetString("LOCDTC.Dialog.SchemeSelect.Description"),
            theme ?? "unknown");

        SelectCommand = new RelayCommand<Window>(ExecuteSelect, _ => SelectedItem != null);
    }

    private static void ExecuteSelect(Window window) {
        window?.DialogResult = true;
    }
}
