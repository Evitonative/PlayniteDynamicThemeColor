using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using DynamicThemeColor.Core;
using DynamicThemeColor.Filters;
using DynamicThemeColor.Model.Filters;
using DynamicThemeColor.UI.ViewModels.SchemeEditor;
using DynamicThemeColor.UI.Views.SchemeEditor;
using DynamicThemeColor.Utils;
using JetBrains.Annotations;
using Playnite.SDK;
using Playnite.SDK.Models;
using Playnite.SDK.Plugins;

namespace DynamicThemeColor;

public partial class Addon {
    private readonly string menuRoot = ResourceProvider.GetString("LOCDTC.Generic.AddonName");

    public override IEnumerable<MainMenuItem> GetMainMenuItems(GetMainMenuItemsArgs args) {
        yield return new MainMenuItem() {
            Description = ResourceProvider.GetString("LOCDTC.Context.Menu.Option.SchemeEditor.Open"),
            Action = _ => OpenSchemeEditor(PlayniteApi, SchemeEngine, ThemingEngine),
            MenuSection = $"@{menuRoot}",
        };
    }

    public override IEnumerable<GameMenuItem> GetGameMenuItems(GetGameMenuItemsArgs menuItemsArgs) {
        yield return new GameMenuItem {
            Description = ResourceProvider.GetString("LOCDTC.Context.Game.Option.CopyGameId"),
            Action = args => {
                Guid? selectedGame = args.Games.FirstOrDefault()?.Id;
                if (selectedGame == null) return;
                Clipboard.SetText(selectedGame.ToString());
            },
            MenuSection = menuRoot,
        };

        GameMenuItem blacklistFilterItem = CreateGameFilterMenuItem(typeof(BlacklistFilter),
            "LOCDTC.Context.Game.Option.Filtering.Blacklist");
        if (blacklistFilterItem != null) yield return blacklistFilterItem;

        GameMenuItem whitelistFilterItem = CreateGameFilterMenuItem(typeof(WhitelistFilter),
            "LOCDTC.Context.Game.Option.Filtering.Whitelist");
        if (whitelistFilterItem != null) yield return whitelistFilterItem;

        if (GetFilterId<OverrideSeedFilter>().HasValue) {
            yield return new GameMenuItem {
                Description = ResourceProvider.GetString("LOCDTC.Context.Game.Option.SeedColor.Title"),
                Action = OnSeedColorMenuClick,
                MenuSection = menuRoot,
            };
        }
    }

    private static Guid? GetFilterId<TFilter>() where TFilter : SchemeFilter =>
        typeof(TFilter).GetCustomAttribute<SchemeFilterAttribute>()?.FilterId;

    private static void OpenSchemeEditor(IPlayniteAPI playniteApi, SchemeEngine schemeEngine,
        ThemingEngine themingEngine) {
        Window window = playniteApi.Dialogs.CreateWindow(new WindowCreationOptions {
            ShowCloseButton = true,
            ShowMaximizeButton = true,
            ShowMinimizeButton = true,
        });

        SchemeEditorViewModel editorViewModel = new(playniteApi, () => schemeEngine, () => themingEngine);
        SchemeEditorView editorView = new() { DataContext = editorViewModel };

        window.Title = ResourceProvider.GetString("LOCDTC.SchemeEditor.Title");
        window.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        window.MinWidth = 1280;
        window.MinHeight = 720;
        window.Icon = new BitmapImage(
            new Uri("pack://application:,,,/DynamicThemeColor;component/assets/img/icon.ico", UriKind.Absolute)
        );
        window.Content = editorView;
        window.Show();
    }

    [CanBeNull]
    private GameMenuItem CreateGameFilterMenuItem(Type filterType, string translationKey) {
        Guid? filterId = filterType.GetCustomAttribute<SchemeFilterAttribute>()?.FilterId;
        if (!filterId.HasValue) return null;

        return new GameMenuItem {
            Description = ResourceProvider.GetString(translationKey),
            Action = args => OnGameFilterMenuClick(args, filterId.Value, translationKey),
            MenuSection = menuRoot,
        };
    }

    private void OnGameFilterMenuClick(GameMenuItemActionArgs args, Guid filterId, string translationKey) {
        bool shiftHeld = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
        foreach (Game game in args.Games) ExecuteListFilterAction(filterId, translationKey, game, shiftHeld);
    }

    private void OnSeedColorMenuClick(GameMenuItemActionArgs args) {
        Guid? filterId = GetFilterId<OverrideSeedFilter>();
        if (!filterId.HasValue) return;
        foreach (Game game in args.Games) ApplySeedColorForGame(filterId.Value, game);
    }

    private void ExecuteListFilterAction(Guid filterId, string translationKey, [CanBeNull] Game game, bool shiftHeld) {
        if (game == null) return;

        string title = ResourceProvider.GetString(translationKey);
        string duplicateMessage = ResourceProvider.GetString($"{translationKey}.Duplicate");

        ObservableCollection<FilterConfiguration> collection = GetFiltersCollection(FilterStage.Game);
        List<FilterConfiguration> existingMatches = GetMatchingConfigurations<ContextMenuAddedFilterSettings>(filterId, game, collection);

        if (existingMatches.Count > 0) {
            if (!ConfirmReplaceExistingFilter(title, duplicateMessage)) return;

            RemoveConfigurations(collection, existingMatches);
            PersistFilterChanges();
            return;
        }

        bool filterAdded = TryAddFilter<ContextMenuAddedFilterSettings>(
            filterId,
            FilterStage.Game, settings => {
                settings.GameId = game.Id.ToString();
                settings.GameName = game.Name;
            });

        if (!filterAdded) {
            PlayniteApi.Dialogs.ShowMessage(
                ResourceProvider.GetString($"{translationKey}.Failed"),
                title, MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!shiftHeld) {
            PlayniteApi.Dialogs.ShowMessage(
                $"{ResourceProvider.GetString($"{translationKey}.Success")}\n\n" +
                $"{ResourceProvider.GetString("LOCDTC.Context.Game.Option.Filtering.Success.SkipNote")}",
                title, MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void ApplySeedColorForGame(Guid filterId, [CanBeNull] Game game) {
        if (game == null) return;

        string title = ResourceProvider.GetString("LOCDTC.Context.Game.Option.SeedColor.Title");
        string duplicateMessage = ResourceProvider.GetString("LOCDTC.Context.Game.Option.SeedColor.Duplicate");

        ObservableCollection<FilterConfiguration> collection = GetFiltersCollection(FilterStage.Seed);
        List<FilterConfiguration> existingMatches = GetMatchingConfigurations<OverrideSeedColorSettings>(filterId, game, collection);

        if (existingMatches.Count > 0) {
            DuplicateSeedAction action = PromptDuplicateSeedAction(title, duplicateMessage);

            // ReSharper disable once SwitchStatementMissingSomeEnumCasesNoDefault
            switch (action) {
                case DuplicateSeedAction.Cancel:
                    return;
                case DuplicateSeedAction.Remove:
                    RemoveConfigurations(collection, existingMatches);
                    PersistFilterChanges();
                    return;
            }
        }

        if (!ColorPicker.ExecutePickColor(out string newColor)) return;

        if (existingMatches.Count > 0) {
            RemoveConfigurations(collection, existingMatches);
        }

        TryAddFilter<OverrideSeedColorSettings>(
            filterId, FilterStage.Seed,
            settings => {
                settings.GameId = game.Id.ToString();
                settings.GameName = game.Name;
                settings.Hex = newColor;
            });
    }

    private bool ConfirmReplaceExistingFilter(string title, string message) =>
        PlayniteApi.Dialogs.ShowMessage(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) ==
        MessageBoxResult.Yes;

    private DuplicateSeedAction PromptDuplicateSeedAction(string title, string message) {
        MessageBoxOption replaceOption = new(
            ResourceProvider.GetString("LOCDTC.Context.Game.Option.SeedColor.Duplicate.Replace"),
            isDefault: true);
        MessageBoxOption removeOption = new(
            ResourceProvider.GetString("LOCDTC.Context.Game.Option.SeedColor.Duplicate.Remove"));
        MessageBoxOption cancelOption = new(
            ResourceProvider.GetString("LOCDTC.Generic.Button.Cancel"),
            isCancel: true);

        MessageBoxOption selected = PlayniteApi.Dialogs.ShowMessage(
            message,
            title,
            MessageBoxImage.Question,
            [replaceOption, removeOption, cancelOption]);

        if (selected == replaceOption) return DuplicateSeedAction.Replace;
        return selected == removeOption ? DuplicateSeedAction.Remove : DuplicateSeedAction.Cancel;
    }

    private static void RemoveConfigurations(
        ObservableCollection<FilterConfiguration> collection,
        IEnumerable<FilterConfiguration> matches) {
        foreach (FilterConfiguration match in matches) collection.Remove(match);
    }

    private static List<FilterConfiguration> GetMatchingConfigurations<TSettings>(
        Guid filterId, Game game, ObservableCollection<FilterConfiguration> collection)
        where TSettings : ContextMenuAddedFilterSettings => [
        .. collection
            .Where(f => {
                if (f.FilterId != filterId) return false;
                if (!FilterRegistry.TryGetFilterInstance(f.InstanceId, out SchemeFilter instance))
                    return false;
                if (instance?.FilterConfiguration?.Settings is not TSettings settings) return false;
                if (!Guid.TryParse(settings.GameId, out Guid id)) return false;
                return id == game.Id;
            }),
    ];

    private bool TryAddFilter<TFilterSettings>(Guid filterId, FilterStage stage,
        Action<TFilterSettings> configure)
        where TFilterSettings : ContextMenuAddedFilterSettings {
        FilterConfiguration filterConfig = FilterRegistry.CreateNewFilterInstance(filterId, stage);
        if (filterConfig == null) return false;

        if (!FilterRegistry.TryGetFilterInstance(filterConfig.InstanceId, out SchemeFilter filterInstance))
            return false;

        if (filterInstance.FilterConfiguration?.Settings is not TFilterSettings settings)
            return false;

        configure(settings);
        GetFiltersCollection(stage).Add(filterConfig);
        PersistFilterChanges();
        return true;
    }

    private void PersistFilterChanges() {
        SettingsView.EndEditRefresh();
        SavePluginSettings(AddonSettings);
    }

    private ObservableCollection<FilterConfiguration> GetFiltersCollection(FilterStage stage) {
        return stage switch {
            FilterStage.Game => AddonSettings.GameFilters,
            FilterStage.Seed => AddonSettings.SeedFilters,
            FilterStage.Palette => AddonSettings.PaletteFilters,
            FilterStage.Brush => AddonSettings.BrushFilters,
            _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, null),
        };
    }

    private enum DuplicateSeedAction {
        Replace, Remove, Cancel,
    }
}
