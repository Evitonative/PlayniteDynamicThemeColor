using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DynamicThemeColor.Model.Filters;
using MaterialColorUtilities.Palettes;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

// ReSharper disable RedundantDefaultMemberInitializer
namespace DynamicThemeColor.Model;

public class AddonSettings : ObservableObject {
    // Settings Version
    public int Version { get; set => SetValue(ref field, value); } = 2;

    // View Targets
    public bool ApplyInListView { get; set => SetValue(ref field, value); } = true;
    public bool ApplyInDetailsView { get; set => SetValue(ref field, value); } = true;
    public bool ApplyInGridView { get; set => SetValue(ref field, value); } = true;
    public bool ApplyInFullscreen { get; set => SetValue(ref field, value); } = true;

    // Asset Priority Order
    public ObservableCollection<GameAssetType> AssetPriority { get; set => SetValue(ref field, value); } = [];

    // Extraction & Fallback Defaults
    [JsonConverter(typeof(StringEnumConverter))]
    public Style PaletteStyle { get; set => SetValue(ref field, value); } = Style.TonalSpot;
    public int ColorSelectionRange { get; set => SetValue(ref field, value); } = 1;
    public string FallbackSeedColor { get; set => SetValue(ref field, value); } = "#80FF80";
    public bool UseFallbackOnMissing { get; set => SetValue(ref field, value); } = true;

    // Scheme Settings
    public Dictionary<Guid, Dictionary<string, bool>> SchemeOptionOverrides { get; set => SetValue(ref field, value); } = new();

    // Filters
    public ObservableCollection<FilterConfiguration> GameFilters { get; set => SetValue(ref field, value); } = [];
    public ObservableCollection<FilterConfiguration> SeedFilters { get; set => SetValue(ref field, value); } = [];
    public ObservableCollection<FilterConfiguration> PaletteFilters { get; set => SetValue(ref field, value); } = [];
    public ObservableCollection<FilterConfiguration> BrushFilters { get; set => SetValue(ref field, value); } = [];
    public bool EditFilterAfterAdding { get; set => SetValue(ref field, value); } = true;

    // Advanced
    public bool CacheDisabled { get; set => SetValue(ref field, value); } = false;
    public Dictionary<string, Guid> RememberedSchemeForThemes { get; } = new();

    public void EnsureAllEnumsPresent() {
        Array allValues = Enum.GetValues(typeof(GameAssetType));

        foreach (GameAssetType v in allValues) {
            bool notFound = true;

            foreach (GameAssetType existingValue in AssetPriority) {
                if (existingValue.Equals(v)) notFound = false;
            }

            if (notFound) AssetPriority.Add(v);
        }
    }
}
