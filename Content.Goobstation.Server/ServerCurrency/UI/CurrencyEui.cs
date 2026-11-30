// SPDX-License-Identifier: AGPL-3.0-or-later

using System.Threading.Tasks;
using Content.Goobstation.Common.ServerCurrency;
using Content.Goobstation.Server._Monkestation.Tokens;
using Content.Goobstation.Shared._Monkestation.Tokens;
using Content.Goobstation.Shared.ServerCurrency;
using Content.Goobstation.Shared.ServerCurrency.UI;
using Content.Server.Administration.Notes;
using Content.Server.Chat.Managers;
using Content.Server.EUI;
using Content.Shared.Chat;
using Content.Shared.Eui;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Goobstation.Server.ServerCurrency.UI
{
    public sealed partial class CurrencyEui : BaseEui
    {
        [Dependency] private ICommonCurrencyManager _currencyMan = default!;
        [Dependency] private IAdminNotesManager _notesMan = default!;
        [Dependency] private IPrototypeManager _protoMan = default!;

        // Monkestation edit start
        [Dependency] private TokenManager _tokens = default!;
        [Dependency] private IChatManager _chat = default!;
        private List<TokenInventoryData>? _purchases;
        // Monkestation edit end

        public CurrencyEui()
        {
            IoCManager.InjectDependencies(this);
        }

        public override void Opened()
        {
            base.Opened();
            UpdatePurchases();
            _tokens.OnTokenCountChange += OnTokensOnOnTokenCountChange;
        }

        public override void Closed()
        {
            base.Closed();
            _tokens.OnTokenCountChange -= OnTokensOnOnTokenCountChange;
        }

        private void OnTokensOnOnTokenCountChange(Guid guid)
        {
            if (guid == Player.UserId)
                UpdatePurchases();
        }

        public override EuiStateBase GetNewState()
        {
            return new CurrencyEuiState(_purchases ?? []); // Monkestation edit - include purchases
        }

        private void UpdatePurchases()
        {
            var playerPurchasesTask = _tokens.GetPlayerTokenInventory(Player.UserId);
            playerPurchasesTask.ContinueWith(task =>
                {
                    // Result can be problematic, but isn't here because we are in a ContinueWith
#pragma warning disable RA0004
                    var data = task.Result;
#pragma warning restore RA0004
                    _purchases = data;
                    StateDirty();
                },
                TaskContinuationOptions.OnlyOnRanToCompletion);

        }

        public override void HandleMessage(EuiMessageBase msg)
        {
            base.HandleMessage(msg);
            switch (msg)
            {
                case CurrencyEuiMsg.Buy Buy:

                    BuyToken(Buy.TokenId, Player);
                    // StateDirty(); - Monkestation edit - will be marked dirty by the token count updating
                    break; //grrr fix formatting

                // Monkestation edit start - Handle use
                case CurrencyEuiMsg.Use use:
                    UseToken(use.TokenId);
                    break;
            }
        }

        private async void BuyToken(ProtoId<TokenListingPrototype> tokenId, ICommonSession playerName)
        {
            // Monkestation edit - move logic to token manager
            await _tokens.TryPurchaseToken(Player.UserId, tokenId);

            // var balance = _currencyMan.GetBalance(Player.UserId);
            //
            // if (!_protoMan.TryIndex<TokenListingPrototype>(tokenId, out var token))
            //     return;
            //
            // if (balance < token.Price)
            //     return;
            //
            // await _notesMan.AddAdminRemark(Player, Player.UserId, 0,
            //     Loc.GetString(token.AdminNote), 0, false, null);
            // _currencyMan.RemoveCurrency(Player.UserId, token.Price);
        }

        // Monkestation edit - handle use token
        private void UseToken(ProtoId<TokenListingPrototype> tokenId)
        {
            var success = Task.Run(() => _tokens.SelfServiceToken(Player.UserId, tokenId)).GetAwaiter().GetResult();
            if (success.Item1)
            {
                if (success.Item2)
                    UpdatePurchases();
                return;
            }

            var message = Loc.GetString("ms-balanceui-token-use-error");
            var wrappedMessage = Loc.GetString("chat-manager-server-wrap-message", ("message", message));
            _chat.ChatMessageToOne(ChatChannel.Server, message, wrappedMessage, default, false, Player.Channel);
        }
        // Monkestaiton edit end
    }
}
