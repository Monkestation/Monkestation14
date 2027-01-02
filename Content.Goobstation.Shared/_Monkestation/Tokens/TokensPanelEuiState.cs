using Content.Goobstation.Shared.ServerCurrency;
using Content.Shared.Eui;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Goobstation.Shared._Monkestation.Tokens;

[Serializable, NetSerializable]
public sealed class TokensPanelEuiState(
    string playerName,
    List<TokenPurchaseData> purchases)
    : EuiStateBase
{
    public string PlayerName { get; set; } = playerName;
    public List<TokenPurchaseData> TokensData { get; set; } = purchases;
}

public static class TokensPanelEuiStateMsg
{
    [Serializable, NetSerializable]
    public sealed class AddToken(ProtoId<TokenListingPrototype> token) : EuiMessageBase
    {
        public ProtoId<TokenListingPrototype> Token { get; } = token;
    }

    [Serializable, NetSerializable]
    public sealed class UseToken(ProtoId<TokenListingPrototype> token) : EuiMessageBase
    {
        public ProtoId<TokenListingPrototype> Token { get; } = token;
    }
}
