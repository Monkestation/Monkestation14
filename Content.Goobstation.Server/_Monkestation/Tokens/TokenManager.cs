using System.Linq;
using System.Threading.Tasks;
using Content.Goobstation.Common.ServerCurrency;
using Content.Goobstation.Shared._Monkestation.Tokens;
using Content.Goobstation.Shared.ServerCurrency;
using Content.Server._Monkestation.Tokens;
using Content.Server.Administration;
using Content.Server.Database;
using Content.Server.GameTicking;
using Content.Shared.Database;
using Robust.Shared.Asynchronous;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;

namespace Content.Goobstation.Server._Monkestation.Tokens;

public sealed partial class TokenManager : IPostInjectInit
{
    [Dependency] private IServerDbManager _db = default!;
    [Dependency] private ITaskManager _task = default!;
    [Dependency] private IPrototypeManager _protoMan = default!;
    [Dependency] private ICommonCurrencyManager _currencyMan = default!;
    [Dependency] private IEntitySystemManager _systems = default!;
    [Dependency] private IPlayerLocator _playerLocator = default!;
    [Dependency] private AntagTokenManager _antagTokens = default!;

    public event Action<Guid>? OnTokenCountChange;

    private readonly List<Task> _pendingSaveTasks = new();

    private ISawmill _sawmill = default!;

    public void Initialize()
    {
        _sawmill = Logger.GetSawmill("token_manager");
    }

    public void PostInject()
    {
        _antagTokens.OnTokenConsumed += data => Task.Run(() => TryUseToken(data.Item1, data.Item2, null));
    }

    public void Shutdown()
    {
        _task.BlockWaitOnTask(Task.WhenAll(_pendingSaveTasks));
    }

    public async Task<bool> TryPurchaseToken(NetUserId userId, ProtoId<TokenListingPrototype> tokenId)
    {
        if (!_protoMan.TryIndex(tokenId, out var token))
        {
            return false;
        }

        if (!_currencyMan.CanAfford(userId, token.Price, out _))
        {
            return false;
        }

        var purchaseTask = PurchaseToken(userId, token);
        TrackPending(purchaseTask);
        var result = await purchaseTask;
        if (result)
        {
            OnTokenCountChange?.Invoke(userId);
        }
        return result;
    }

    public async Task GrantToken(Guid userId, ProtoId<TokenListingPrototype> tokenId, Guid admin)
    {
        if (!_protoMan.TryIndex(tokenId, out _))
        {
            _sawmill.Error($"Attempted to grant unknown token ID ${tokenId}.");
            return;
        }
        var task = _db.AddTokenPurchase(userId, tokenId, GetRoundId(), admin);
        TrackPending(task);
        await task;
        OnTokenCountChange?.Invoke(userId);
    }

    public async Task<bool> TryUseToken(Guid userId, ProtoId<TokenListingPrototype> tokenId, Guid? admin)
    {
        if (!_protoMan.TryIndex(tokenId, out _))
        {
            _sawmill.Error($"Attempted to use unknown token ID ${tokenId}.");
            return false;
        }

        var token = await _db.GetUnusedTokenOfType(userId, tokenId);

        if (token == null)
        {
            return false;
        }

        await UseToken(token.Id, admin);
        OnTokenCountChange?.Invoke(userId);
        return true;
    }

    private Task UseToken(int tokenPurchaseId, Guid? usingAdmin)
    {
        var task = Task.Run(() => _db.EditTokenPurchase(tokenPurchaseId, GetRoundId(), usingAdmin));
        TrackPending(task);
        return task;
    }

    public Task<List<MonkestationTokenPurchase>> GetPlayerTokenPurchases(NetUserId playerId)
    {
        return _db.GetTokenPurchases(playerId);
    }

    public async Task<List<TokenPurchaseData>> GetPlayerTokenPurchaseData(NetUserId playerId)
    {
        return GetPurchaseData(await GetPlayerTokenPurchases(playerId));
    }

    public async Task<List<TokenInventoryData>> GetPlayerTokenInventory(NetUserId playerId)
    {
        var data = await GetPlayerTokenPurchaseData(playerId);

        var counts = data.Where(purchase => purchase.UsedRound == null)
            .GroupBy(purchase => purchase.TokenType,
                purchase => purchase,
                (type, purchases) => new
                {
                    Key = type,
                    Count = purchases.Count(),
                })
            .ToDictionary(result => result.Key, result => result.Count);

        return
        [
            .. counts.Select(count => new TokenInventoryData
            {
                TokenType = count.Key,
                Count = count.Value,
                CanSelfService = CanSelfService(count.Key, playerId),
            }),
        ];
    }

    private bool CanSelfService(ProtoId<TokenListingPrototype> protoId, NetUserId playerId)
    {
        if (!_protoMan.TryIndex(protoId, out var listing))
        {
            return false;
        }

        return listing.SelfServiceData switch
        {
            AntagTokenUseData => _antagTokens.CanSelfService(playerId),
            _ => false,
        };
    }

    private async Task<bool> PurchaseToken(NetUserId userId, TokenListingPrototype token)
    {
        await _db.AddTokenPurchase(userId, token.ID, GetRoundId(), null);

        _currencyMan.RemoveCurrency(userId, token.Price);
        return true;
    }

    private async Task UseTokenInternal(int tokenPurchaseId, Guid? usingAdmin)
    {
        await _db.EditTokenPurchase(tokenPurchaseId, GetRoundId(), usingAdmin);
    }

    /// <summary>
    /// Track a database save task to make sure we block server shutdown on it.
    /// </summary>
    private async void TrackPending(Task task)
    {
        _pendingSaveTasks.Add(task);

        try
        {
            await task;
        }
        finally
        {
            _pendingSaveTasks.Remove(task);
        }
    }
    private int GetRoundId()
    {
        _systems.TryGetEntitySystem(out GameTicker? ticker);
        return ticker?.RoundId ?? 0;

    }

    private List<TokenPurchaseData> GetPurchaseData(List<MonkestationTokenPurchase> purchases)
    {
        var userIds = Task.WhenAll(purchases
                .SelectMany<MonkestationTokenPurchase, Guid?>(purchase =>
                    [purchase.UserId, purchase.GrantingAdmin, purchase.UsingAdmin])
                .Distinct()
                .Where(guid => guid.HasValue)
                .Select(guid => guid!.Value)
                .Select(guid => FindUsername(guid)
                    .ContinueWith(username => new
                    {
                        Guid = guid,
#pragma warning disable RA0004
                        Username = username.Result,
#pragma warning restore RA0004
                    })
                ))
            .GetAwaiter()
            .GetResult()
            .ToDictionary(result => result.Guid, result => result.Username);
        return [.. purchases.Select(purchase => GetPurchaseDatum(purchase, userIds)).OrderBy(purchase => purchase.UsedRound == null ? 0 : 1).ThenByDescending(purchase => purchase.PurchaseRound)];
    }

    private static TokenPurchaseData GetPurchaseDatum(MonkestationTokenPurchase purchase, Dictionary<Guid, string> usernameCache)
    {
        return new TokenPurchaseData
        {
            Id = purchase.Id,
            UserId = purchase.UserId,
            UserName = usernameCache.GetValueOrDefault(purchase.UserId, string.Empty),
            TokenType = purchase.TokenType,
            PurchaseRound = purchase.PurchaseRound,
            GrantingAdmin = purchase.GrantingAdmin,
            GrantingAdminUsername = purchase.GrantingAdmin == null
                ? string.Empty
                : usernameCache.GetValueOrDefault(purchase.GrantingAdmin.Value, string.Empty),
            UsedRound = purchase.UsedRound,
            UsingAdmin = purchase.UsingAdmin,
            UsingAdminUsername = purchase.UsingAdmin == null
                ? string.Empty
                : usernameCache.GetValueOrDefault(purchase.UsingAdmin.Value, string.Empty),
        };
    }

    private async Task<string> FindUsername(Guid id)
    {
        var lookupData = await _playerLocator.LookupIdAsync((NetUserId) id);
        return lookupData == null ? id.ToString() : lookupData.Username;
    }

    /// <summary>
    /// Attempts to use a token through its self-service me
    /// </summary>
    /// <param name="playerUserId">The user using the token</param>
    /// <param name="tokenId">ID of the token they are using</param>
    /// <returns>Tuple, first value is if the self-service succeeded, second is if the token list needs refreshed and the token hasn't yet been consumed</returns>
    public async Task<(bool, bool)> SelfServiceToken(NetUserId playerUserId, ProtoId<TokenListingPrototype> tokenId)
    {
        if (!_protoMan.TryIndex(tokenId, out var listing) || !CanSelfService(tokenId, playerUserId))
        {
            return (false, false);
        }

        return listing.SelfServiceData switch
        {
            AntagTokenUseData => (_antagTokens.SelfService(playerUserId, tokenId), true),
            _ => (false, false),
        };
    }
}
