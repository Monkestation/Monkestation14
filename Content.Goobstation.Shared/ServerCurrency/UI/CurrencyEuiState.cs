// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Shared._Monkestation.Tokens;
using Content.Shared.Eui;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Goobstation.Shared.ServerCurrency.UI
{
    [Serializable, NetSerializable]
    public sealed class CurrencyEuiState(List<TokenInventoryData> purchases) : EuiStateBase
    {
        public List<TokenInventoryData> TokensData { get; set; } = purchases; // Monkestation edit
    }
    public static class CurrencyEuiMsg
    {
        [Serializable, NetSerializable]
        public sealed class Close : EuiMessageBase
        {
        }

        [Serializable, NetSerializable]
        public sealed class Buy : EuiMessageBase
        {
            public ProtoId<TokenListingPrototype> TokenId;
        }

        // Monkestation edit start - add use
        [Serializable, NetSerializable]
        public sealed class Use : EuiMessageBase
        {
            public ProtoId<TokenListingPrototype> TokenId;
        }
        // Monkestation edit end
    }
}
