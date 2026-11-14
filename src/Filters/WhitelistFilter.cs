using System;
using DynamicThemeColor.Model.Filters;
using JetBrains.Annotations;
using Playnite.SDK.Models;

namespace DynamicThemeColor.Filters;

[UsedImplicitly]
[SchemeFilter("aa174ae3-8842-487d-8f28-eb5a9c9eee6c",
    "Whitelist Game", "Evito", 1,
    "Include a game.")]
public class WhitelistFilter : SchemeFilter<WhitelistSettings> {
    public override string Name =>
        "Whitelist " + (!string.IsNullOrWhiteSpace(Settings.GameName) ? Settings.GameName : "Game");

    public override bool? ApplyGameFilter(Game game) {
        return Guid.TryParse(Settings.GameId, out Guid gameId) && game.Id == gameId ? false : null;
    }
}

public class WhitelistSettings : ContextMenuAddedFilterSettings {
}
