using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using DynamicThemeColor.Model;
using Playnite.SDK;

namespace DynamicThemeColor.UI.ViewModels.SchemeEditor;

public class EditorBrushPropertyViewModel(ICollection<BrushType> availableTypes) : ObservableObject {
    public Guid InEditorId { get; } = Guid.NewGuid();

    public string Name {
        get;
        set {
            if (string.IsNullOrWhiteSpace(value)) {
                field = string.Empty;
                return;
            }

            field = value;
        }
    } = string.Empty;

    public string GuiName {
        get => string.IsNullOrWhiteSpace(Name) && !isFocused
            ? ResourceProvider.GetString("LOCDTC.SchemeEditor.Column.Name.Empty")
            : Name;
        set => Name = value;
    }

    public BrushType? Type {
        get;
        set {
            if (value == field) return;
            field = value;
            if (!value.HasValue) {
                field = null;
                OnPropertyChanged();
                return;
            }

            if (!editorBrushInstances.TryGetValue(value.Value, out EditorBrushPropertyValue newValue)) {
                newValue = value switch {
                    BrushType.Hex => new HexColorEditorBrush(),
                    BrushType.Material => new MaterialEditorBrush(),
                    _ => null,
                };

                if (newValue != null) editorBrushInstances[value.Value] = newValue;
            }

            Value = newValue;
            OnPropertyChanged();
        }
    }

    public ICollection<BrushType> AvailableTypes { get; } = availableTypes;

    public EditorBrushPropertyValue Value {
        get;
        private set {
            if (Equals(value, field)) return;
            field = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(SupportsAlpha));
        }
    }

    public double Alpha { get; set; }
    public bool SupportsAlpha => Value?.SupportsAlpha ?? false;

    private readonly ObservableConcurrentDictionary<BrushType, EditorBrushPropertyValue> editorBrushInstances = new();
    private bool isFocused;

    public IEnumerable<string> Validate() {
        if (string.IsNullOrWhiteSpace(Name)) yield return ResourceProvider.GetString("LOCDTC.SchemeEditor.Validation.NameEmpty");
        if (Alpha > 100) yield return ResourceProvider.GetString("LOCDTC.SchemeEditor.Validation.Alpha.TooLarge");
        if (Alpha < 0) yield return ResourceProvider.GetString("LOCDTC.SchemeEditor.Validation.Alpha.TooSmall");

        foreach (string valueError in Value?.Validate() ?? []) {
            yield return valueError;
        }
    }

    public void OnTextBoxFocusChanged(bool focused) {
        isFocused = focused;
        OnPropertyChanged(nameof(GuiName));
    }
}
