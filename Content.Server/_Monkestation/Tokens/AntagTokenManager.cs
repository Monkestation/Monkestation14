using System.Diagnostics;
using System.Linq;
using Content.Goobstation.Shared.ServerCurrency;
using Robust.Shared.Network;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Server._Monkestation.Tokens;

public sealed partial class AntagTokenManager
{
    public event Action<(Guid, ProtoId<TokenListingPrototype>)>? OnTokenConsumed;

    [ViewVariables]
    private readonly Dictionary<NetUserId, UsedTokenData> _activatedTokens = [];

    public bool HasActiveToken(ICommonSession session)
    {
        return _activatedTokens.TryGetValue(session.UserId, out var data) && !data.PreSelected;
    }

    public bool CanSelfService(NetUserId playerId)
    {
        return !_activatedTokens.ContainsKey(playerId);
    }

    public bool SelfService(NetUserId playerId, ProtoId<TokenListingPrototype> token)
    {
        if (!CanSelfService(playerId))
        {
            return false;
        }

        _activatedTokens.Add(playerId, new UsedTokenData(token));
        return true;
    }

    public void PreSelect(ICommonSession session)
    {
        if (_activatedTokens.TryGetValue(session.UserId, out var data))
        {
            data.PreSelected = true;
        }
    }

    public void MakeAntag(ICommonSession session)
    {
        if (!_activatedTokens.TryGetValue(session.UserId, out var data))
            return;
        data.PreSelected = true;
        data.AntagSelected = true;
        OnTokenConsumed?.Invoke((session.UserId, data.Token));
    }

    public void ResetTokens()
    {
        _activatedTokens.Clear();
    }

    private record UsedTokenData(ProtoId<TokenListingPrototype> Token)
    {
        public bool PreSelected { get; set; }
        public bool AntagSelected { get; set; }
    }
}
