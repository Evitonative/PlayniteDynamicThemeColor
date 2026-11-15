using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using DynamicThemeColor.Core;
using DynamicThemeColor.Model.Filters;
using JetBrains.Annotations;
using Playnite.SDK;

namespace DynamicThemeColor.UI.ViewModels;

public class AddFilterViewModel : ObservableObject {
    [CanBeNull] public FilterCandidateViewModel SelectedItem { get; set => SetValue(ref field, value); }
    public List<FilterCandidateViewModel> Candidates { get; }
    public string DescriptionMessage { get; }
    public bool EditOnAdd { get; set => SetValue(ref field, value); }

    public RelayCommand<Window> SelectCommand { get; }

    public AddFilterViewModel(IEnumerable<FilterDescriptorNew> candidates, FilterStage stage, bool editOnAdd) {
        Candidates = [
            .. candidates
                .Select(c => new FilterCandidateViewModel(c.Attribute))
                .OrderBy(a => a.Name)
                .ThenBy(a => a.Version),
        ];
        SelectedItem = null;
        EditOnAdd = editOnAdd;

        DescriptionMessage = string.Format(
            ResourceProvider.GetString("LOCDTC.Dialog.FilterSelect.Description"), stage);
        SelectCommand = new RelayCommand<Window>(ExecuteSelect, window => SelectedItem != null);
    }

    private static void ExecuteSelect(Window window) {
        window?.DialogResult = true;
    }
}

public class FilterCandidateViewModel(SchemeFilterAttribute attribute) {
    public Guid FilterId => attribute.FilterId;
    public string Name => attribute.Name;
    public string Author => attribute.Author;
    public int Version => attribute.Version;
    public string Description => attribute.Description;
}
