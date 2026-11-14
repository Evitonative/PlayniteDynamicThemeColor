using System;
using System.Collections.Generic;

namespace DynamicThemeColor.Model.Filters;

public class FilterConfiguration : ObservableObject {
    public Guid FilterId {
        get;
        set => SetValue(ref field, value);
    }

    public Guid InstanceId {
        get;
        set => SetValue(ref field, value);
    }

    public bool IsEnabled {
        get;
        set {
            SetValue(ref field, value);
            OnPropertyChanged(string.Empty);
        }
    } = true;

    public object Settings {
        get;
        set => SetValue(ref field, value);
    }
}
