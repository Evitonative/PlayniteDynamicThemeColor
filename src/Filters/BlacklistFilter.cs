using System;
using DynamicThemeColor.Model.Filters;
using JetBrains.Annotations;
using Playnite.SDK.Models;

namespace DynamicThemeColor.Filters;

[UsedImplicitly]
[SchemeFilter("c1dc94b8-2373-48b3-8933-9af361d0f228",
    "Blacklist Game", "Evito", 1,
    "Exclude a game.")]
public class BlacklistFilter : SchemeFilter<BlacklistSettings> {
    public override string Name =>
        "Blacklist " + (!string.IsNullOrWhiteSpace(Settings.GameName) ? Settings.GameName : "Game");

    public override bool? ApplyGameFilter(Game game) {
        return Guid.TryParse(Settings.GameId, out Guid gameId) && game.Id == gameId ? true : null;
    }
}

public class BlacklistSettings : ContextMenuAddedFilterSettings {
}
