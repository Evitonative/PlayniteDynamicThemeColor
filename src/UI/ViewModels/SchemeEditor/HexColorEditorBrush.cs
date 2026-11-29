using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Input;
using DynamicThemeColor.Model;
using DynamicThemeColor.Utils;
using Playnite.SDK;

namespace DynamicThemeColor.UI.ViewModels.SchemeEditor;

public class HexColorEditorBrush : EditorBrushPropertyValue {
    public override bool SupportsAlpha => true;

    public string ColorHex {
        get;
        set {
            if (value == field) return;
            field = value;
            OnPropertyChanged();
        }
    } = "#FFFFFF";

    public ICommand PickColorCommand { get; }

    public HexColorEditorBrush() {
        PickColorCommand = new RelayCommand(ExecuteColorPicker);
    }

    private void ExecuteColorPicker() {
        if (!ColorPicker.ExecutePickColor(out string color, defaultColor: ColorHex)) return;
        ColorHex = color;
        OnPropertyChanged(nameof(ColorHex));
    }

    public override IEnumerable<string> Validate() {
        if (string.IsNullOrEmpty(ColorHex) ||
            !ColorHex.StartsWith("#") ||
            ColorHex.Length != 7 || !uint.TryParse(ColorHex.Substring(1), NumberStyles.HexNumber, null, out uint _))
            yield return ResourceProvider.GetString("LOCDTC.SchemeEditor.Validation.Hex.Invalid");
    }

    public override ColorScheme.IBrushDefinition IntoBrushDefinition() {
        return new ColorScheme.HexBrush {
            Value = ColorHex,
        };
    }

    public override void FromColorReference(ColorScheme.IColorReference colorReference) {
        if (colorReference is not ColorScheme.HexBrush hexBrush) return;
        ColorHex = hexBrush.Value;
    }
}
