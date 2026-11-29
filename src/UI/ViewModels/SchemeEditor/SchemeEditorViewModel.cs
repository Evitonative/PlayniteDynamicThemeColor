using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using DynamicThemeColor.Core;
using DynamicThemeColor.Model;
using Playnite.SDK;

namespace DynamicThemeColor.UI.ViewModels.SchemeEditor;

public class SchemeEditorViewModel : ObservableObject {
    public string DisplayName { get; set; } = string.Empty;
    public ObservableCollection<EditableString> Authors { get; } = [];
    public string Version { get; set; } = "1"; // TODO: store int instead
    public string InheritsScheme { get; set; } = string.Empty;

    public string AddAuthorInput {
        get;
        set {
            if (value == field) return;
            field = value;
            OnPropertyChanged();
        }
    } = string.Empty;

    public ObservableCollection<EditorBrushPropertyViewModel> Variables { get; } = [];
    public ObservableCollection<EditorBrushPropertyViewModel> Brushes { get; } = [];

    public SchemeEditorViewLayout ActiveView {
        get;
        set {
            if (value == field) return;
            field = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsTabbedView));
            OnPropertyChanged(nameof(IsHorizontalView));
            OnPropertyChanged(nameof(IsVerticalView));
        }
    } = SchemeEditorViewLayout.Horizontal; // TODO: persistence

    public bool IsTabbedView => ActiveView == SchemeEditorViewLayout.Tabbed;
    public bool IsHorizontalView => ActiveView == SchemeEditorViewLayout.Horizontal;
    public bool IsVerticalView => ActiveView == SchemeEditorViewLayout.Vertical;

    public ICommand SaveCommand { get; }
    public ICommand SaveAsCommand { get; }
    public ICommand OpenCommand { get; }

    public ICommand AddAuthorCommand { get; }

    public ICommand UpdateUiCommand { get; }
    public ICommand ResetUiCommand { get; }

    private readonly ColorScheme scheme = new();
    private readonly IPlayniteAPI playniteApi;
    private readonly Func<SchemeEngine> schemeEngine;
    private readonly Func<ThemingEngine> themingEngine;
    private Guid[] originalSchemeList;

    public SchemeEditorViewModel(IPlayniteAPI playniteApi, Func<SchemeEngine> schemeEngine, Func<ThemingEngine> themingEngine) {
        this.playniteApi = playniteApi;
        this.schemeEngine = schemeEngine;
        this.themingEngine = themingEngine;

        scheme.Id = Guid.NewGuid();
        scheme.Inherits = Guid.Parse("acf38ef2-09da-4e3e-a24a-8cd8719fb2bc");
        scheme.Themes = [new ColorScheme.PlayniteTheme{ Name = "Harmony"}];

        RegisteredColorScheme registeredScheme = new(scheme, null);
        this.schemeEngine().RegisteredSchemes.Add(scheme.Id, registeredScheme);

        SaveCommand = new RelayCommand(ExecuteSave);
        SaveAsCommand = new RelayCommand(ExecuteSaveAs);
        OpenCommand = new RelayCommand(ExecuteOpen);

        AddAuthorCommand = new RelayCommand(ExecuteAddAuthor, CanAddAuthor);

        UpdateUiCommand = new RelayCommand(ExecuteUpdateUi);
        ResetUiCommand = new RelayCommand(ExecuteResetUi);
    }

    private void ExecuteSave() {

    }

    private void ExecuteSaveAs() {

    }

    private void ExecuteOpen() {

    }

    private bool CanAddAuthor() {
        return !string.IsNullOrWhiteSpace(AddAuthorInput);
    }

    private void ExecuteAddAuthor() {
        if (string.IsNullOrWhiteSpace(AddAuthorInput)) return;

        EditableString editableAuthor = new() {
            Value = AddAuthorInput,
            EditAction = EditAuthor,
            CanEdit = CanAddAuthor,
        };

        Authors.Add(editableAuthor);
        AddAuthorInput = string.Empty;
    }

    private void EditAuthor(EditableString editableAuthor) {
        if (string.IsNullOrWhiteSpace(AddAuthorInput)) return;
        editableAuthor.Value = AddAuthorInput;
        AddAuthorInput = string.Empty;
        OnPropertyChanged(nameof(Authors));
    }

    private void ExecuteUpdateUi() {
        Dictionary<string, ColorScheme.IColorReference> variableValues = (
            from itemVm in Variables
            let validationResults = itemVm.Validate()
            where !validationResults.HasItems() // TODO SOMETHING IF DOESNT HAVE ITEMS
            select itemVm
        ).ToDictionary(
            itemVm => itemVm.Name,
            ColorScheme.IColorReference (itemVm) => itemVm.Value.IntoBrushDefinition()
        );

        Dictionary<string, ColorScheme.IBrushDefinition> brushValues = (
            from itemVm in Brushes
            let validationResults = itemVm.Validate()
            where !validationResults.HasItems() // TODO SOMETHING IF DOESNT HAVE ITEMS
            select itemVm
        ).ToDictionary(
            itemVm => itemVm.Name,
            itemVm => itemVm.Value.IntoBrushDefinition()
        );

        scheme.Variables = variableValues;
        scheme.Brushes = brushValues;
        ManipulateSchemeEngine();
    }

    private void ManipulateSchemeEngine() {
        themingEngine().UnapplyPalette();

        SchemeEngine engine = schemeEngine();
        if (originalSchemeList == null ) {
            originalSchemeList = new Guid[engine.ActiveSchemeChain.Count];
            engine.ActiveSchemeChain.CopyTo(originalSchemeList);
        }

        engine.ActiveSchemeChain.Clear();
        engine.ActiveSchemeChain.Add(Guid.Parse("acf38ef2-09da-4e3e-a24a-8cd8719fb2bc")); // TODO PROPPER RESOLUTION
        engine.ActiveSchemeChain.Add(scheme.Id);

        engine.RefreshBrushes(forceColorScheme: scheme.Id);
        themingEngine().ApplyPalette(playniteApi.MainView.SelectedGames.FirstOrDefault());
    }

    private void ExecuteResetUi() {
        if (originalSchemeList == null) return;
        schemeEngine().PrepareSchemes();
        schemeEngine().RefreshBrushes();
        themingEngine().ApplyPalette(playniteApi.MainView.SelectedGames.FirstOrDefault());
    }
}

public enum SchemeEditorViewLayout {
    Tabbed, Horizontal, Vertical,
}
