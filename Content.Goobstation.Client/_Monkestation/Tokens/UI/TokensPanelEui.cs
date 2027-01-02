// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Client.Eui;
using Content.Goobstation.Shared._Monkestation.Tokens;
using Content.Shared.Eui;
using JetBrains.Annotations;

namespace Content.Goobstation.Client._Monkestation.Tokens.UI;

[UsedImplicitly]
public sealed class TokensPanelEui : BaseEui
{
    private readonly TokensPanel _window;
    public TokensPanelEui()
    {
        _window = new TokensPanel();
        _window.OnClose += () => SendMessage(new CloseEuiMessage());
        _window.OnGrant += token => SendMessage(new TokensPanelEuiStateMsg.AddToken(token));
        _window.OnUse += token => SendMessage(new TokensPanelEuiStateMsg.UseToken(token));
    }

    public override void HandleState(EuiStateBase state)
    {
        if (state is not TokensPanelEuiState s)
        {
            return;
        }

        _window.UpdatePanelState(s);
    }

    public override void Opened()
    {
        _window.OpenCentered();
    }
    public override void Closed()
    {
        _window.Close();
    }
}
