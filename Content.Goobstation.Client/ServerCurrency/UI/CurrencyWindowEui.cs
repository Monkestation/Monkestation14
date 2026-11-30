// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Client.Eui;
using Content.Goobstation.Shared.ServerCurrency;
using Content.Goobstation.Shared.ServerCurrency.UI;
using Content.Shared.Eui;
using Robust.Shared.Prototypes;

namespace Content.Goobstation.Client.ServerCurrency.UI
{
    public sealed class CurrencyEui : BaseEui
    {
        private readonly CurrencyWindow _window;
        public CurrencyEui()
        {
            _window = new CurrencyWindow();
            _window.OnClose += () => SendMessage(new CurrencyEuiMsg.Close());
            _window.OnBuy += OnBuyMsg;
            _window.OnUse += OnUseMsg; // Monkestation edit
        }


        // Monkestation edit start - eui state
        public override void HandleState(EuiStateBase state)
        {
            if (state is not CurrencyEuiState s)
            {
                return;
            }

            _window.UpdatePanelState(s);
        }
        // Monkestation edit end

        private void OnBuyMsg(ProtoId<TokenListingPrototype> tokenId)
        {
            SendMessage(new CurrencyEuiMsg.Buy
            {
                TokenId = tokenId
            });
            SendMessage(new CurrencyEuiMsg.Close());
        }

        // Monkestation edit start - on use
        private void OnUseMsg(ProtoId<TokenListingPrototype> tokenId)
        {
            SendMessage(new CurrencyEuiMsg.Use
            {
                TokenId = tokenId,
            });
        }
        // Monkestation edit start - on use

        public override void Opened()
        {
            _window.OpenCentered();
        }
        public override void Closed()
        {
            _window.Close();
        }
    }
}
