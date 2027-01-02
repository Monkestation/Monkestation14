using System.Linq;
using System.Threading.Tasks;
using Content.Goobstation.Shared._Monkestation.Tokens;
using Content.Goobstation.Shared.ServerCurrency;
using Content.Server.Administration;
using Content.Server.Chat.Managers;
using Content.Server.Database;
using Content.Server.EUI;
using Content.Shared.Chat;
using Content.Shared.Eui;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;

namespace Content.Goobstation.Server._Monkestation.Tokens;

public sealed partial class TokensPanelEui : BaseEui
{
    [Dependency] private ILogManager _log = default!;
    [Dependency] private IChatManager _chat = default!;
    [Dependency] private TokenManager _tokens = default!;

    private readonly ISawmill _sawmill;

    private string PlayerName { get; set; } = string.Empty;
    private NetUserId? PlayerId { get; set; }
    private List<TokenPurchaseData>? _purchases;

    public TokensPanelEui()
    {
        IoCManager.InjectDependencies(this);

        _sawmill = _log.GetSawmill("admin.tokens_ui");
    }

    public override EuiStateBase GetNewState()
    {
        return new TokensPanelEuiState(PlayerName, _purchases ?? []);
    }

    public override void HandleMessage(EuiMessageBase msg)
    {
        base.HandleMessage(msg);
        switch (msg)
        {
            case TokensPanelEuiStateMsg.AddToken m:
                AddToken(m.Token);
                break;
            case TokensPanelEuiStateMsg.UseToken m:
                UseToken(m.Token);
                break;
        }
    }

    public void ChangePlayer(NetUserId? playerId, string playerName)
    {
        if (playerId == null)
        {
            PlayerId = playerId;
            PlayerName = playerName;
            _purchases = null;
            StateDirty();
            return;
        }

        var playerPurchasesTask = _tokens.GetPlayerTokenPurchaseData(playerId.Value);
        playerPurchasesTask.ContinueWith(task =>
        {
            // Result can be problematic, but isn't here because we are in a ContinueWith
#pragma warning disable RA0004
            var data = task.Result;
#pragma warning restore RA0004
            PlayerId = playerId;
            PlayerName = playerName;
            _purchases = data;
            StateDirty();
        },
        TaskContinuationOptions.OnlyOnRanToCompletion);
    }

    private void UpdatePurchases()
    {
        if (PlayerId == null)
        {
            _purchases = null;
            StateDirty();
            return;
        }
        var playerPurchasesTask = _tokens.GetPlayerTokenPurchaseData(PlayerId.Value);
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

    private void AddToken(ProtoId<TokenListingPrototype> token)
    {
        if (!PlayerId.HasValue)
        {
            return;
        }
        Task.Run(() => _tokens.GrantToken(PlayerId.Value, token, Player.UserId)).GetAwaiter().GetResult();
    }

    private void UseToken(ProtoId<TokenListingPrototype> token)
    {
        if (PlayerId == null)
        {
            return;
        }

        var result = Task.Run(() => _tokens.TryUseToken(PlayerId.Value, token, Player.UserId)).GetAwaiter().GetResult();
        if (!result)
        {
            var message = Loc.GetString("ms-tokens-panel-use-error");
            var wrappedMessage = Loc.GetString("chat-manager-server-wrap-message", ("message", message));
            _chat.ChatMessageToOne(ChatChannel.Server, message, wrappedMessage, default, false, Player.Channel);
        }
    }

    public override void Opened()
    {
        base.Opened();
        _tokens.OnTokenCountChange += SyncTokenData;
    }

    public override void Closed()
    {
        base.Closed();
        _tokens.OnTokenCountChange -= SyncTokenData;
    }

    private void SyncTokenData(Guid obj)
    {
        if (PlayerId != null && obj == PlayerId.Value)
        {
            UpdatePurchases();
        }
    }
}
