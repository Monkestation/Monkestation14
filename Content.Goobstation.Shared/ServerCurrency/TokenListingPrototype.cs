// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Monkestation.Tokens;
using Robust.Shared.Prototypes;

namespace Content.Goobstation.Shared.ServerCurrency;

[Prototype("tokenListing")]
public sealed partial class TokenListingPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField("name", required: true)]
    public string Name { get; private set; } = string.Empty;

    [DataField("label", required: true)]
    public string Label { get; private set; } = string.Empty;

    [DataField("description")]
    public string Description { get; private set; } = string.Empty;

    [DataField("price", required: true)]
    public int Price { get; private set; }

    [Obsolete("Token purchases no longer add an admin note")] // Monkestation edit
    [DataField("adminNote")]
    public string AdminNote { get; private set; } = string.Empty;

    /// <summary>
    /// The self-service action to perform, leave blank to disallow self-service
    /// </summary>
    // Monkestation addition
    [DataField, NonSerialized]
    public TokenUseData? SelfServiceData;
}
