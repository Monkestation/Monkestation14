using Content.Goobstation.Shared.ServerCurrency;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Goobstation.Shared._Monkestation.Tokens;

[Serializable, NetSerializable]
public sealed class TokenInventoryData
{
    /// <summary>
    /// The ProtoId of the purchases prototype
    /// </summary>
    public required ProtoId<TokenListingPrototype> TokenType { get; set; }

    /// <summary>
    /// How many of this token the player has
    /// </summary>
    public required int Count { get; set; }

    /// <summary>
    /// If the player can self-service. False indicates the token type cannot self-service, or the user is currently disallowed from self-service.
    /// </summary>
    public required bool CanSelfService { get; set; }
}
