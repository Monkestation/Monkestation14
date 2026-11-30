using Content.Goobstation.Shared.ServerCurrency;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Goobstation.Shared._Monkestation.Tokens;

[Serializable, NetSerializable]
public sealed class TokenPurchaseData
{
    public int Id { get; set; }

    /// <summary>
    /// The UserId of the purchasing user
    /// </summary>
    public required Guid UserId { get; set; }

    /// <summary>
    /// The username of the purchasing user
    /// </summary>
    public required string UserName { get; set; }

    /// <summary>
    /// The ProtoId of the purchases prototype
    /// </summary>
    public required ProtoId<TokenListingPrototype> TokenType { get; set; }

    /// <summary>
    /// The round the token was purchased during
    /// </summary>
    public required int PurchaseRound { get; set; }

    /// <summary>
    /// The admin who granted this token, null if the token was purchased
    /// </summary>
    public Guid? GrantingAdmin { get; set; }

    /// <summary>
    /// The username of the granting admin
    /// </summary>
    public string? GrantingAdminUsername { get; set; }

    /// <summary>
    /// The round the token was used
    /// </summary>
    public int? UsedRound { get; set; }

    /// <summary>
    /// The admin who marked the token as used, null if unused or used through self service
    /// </summary>
    public Guid? UsingAdmin { get; set; }

    /// <summary>
    /// The username of the using admin
    /// </summary>
    public string? UsingAdminUsername { get; set; }
}
