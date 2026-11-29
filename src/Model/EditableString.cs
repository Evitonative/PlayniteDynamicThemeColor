using System;
using System.Collections.Generic;
using DynamicThemeColor.Model.Filters;

namespace DynamicThemeColor.Model;

public class EditableString : ObservableObject, IEditableItem {
    public string Value {
        get;
        set {
            if (value == field) return;
            field = value;
            OnPropertyChanged();
        }
    }

    public Action<EditableString> EditAction;
    public Func<bool> CanEdit;

    public override string ToString() {
        return Value;
    }

    public void Edit() {
        EditAction?.Invoke(this);
    }

    bool IEditableItem.CanEdit() {
        return CanEdit?.Invoke() ?? true;
    }
}
