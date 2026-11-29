using System.Collections.Generic;
using DynamicThemeColor.Model;

namespace DynamicThemeColor.UI.ViewModels.SchemeEditor;

// TODO: OPTIONAL CONFIG FOR BRUSHES
public abstract class EditorBrushPropertyValue : ObservableObject {
    public abstract bool SupportsAlpha { get; }
    public abstract IEnumerable<string> Validate();
    public abstract ColorScheme.IBrushDefinition IntoBrushDefinition();
    public abstract void FromColorReference(ColorScheme.IColorReference colorReference);
}
