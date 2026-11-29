using System;
using System.Collections.Generic;
using DynamicThemeColor.Model;
using Playnite.SDK;

namespace DynamicThemeColor.UI.ViewModels.SchemeEditor;

public class MaterialEditorBrush : EditorBrushPropertyValue {
    public override bool SupportsAlpha => true;

    public ColorScheme.MaterialPalette Palette { get; set; } = ColorScheme.MaterialPalette.Primary;
    public Array MaterialPalettes { get; } = Enum.GetValues(typeof(ColorScheme.MaterialPalette));

    public int Tone {
        get;
        set => field = Math.Min(Math.Max(value, 0), 100);
    }

    public override IEnumerable<string> Validate() {
        if (!Enum.IsDefined(typeof(ColorScheme.MaterialPalette), Palette))
            yield return ResourceProvider.GetString("LOCDTC.SchemeEditor.Validation.Material.IllegalType");
        if (Tone > 100) yield return ResourceProvider.GetString("LOCDTC.SchemeEditor.Validation.Material.Tone.TooLarge");
        if (Tone < 0) yield return ResourceProvider.GetString("LOCDTC.SchemeEditor.Validation.Material.Tone.TooSmall");
    }

    public override ColorScheme.IBrushDefinition IntoBrushDefinition() {
        throw new System.NotImplementedException();
    }

    public override void FromColorReference(ColorScheme.IColorReference colorReference) {
        throw new System.NotImplementedException();
    }
}
