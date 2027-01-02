using System.Linq;
using Content.Server.Administration;
using Content.Server.EUI;
using Content.Shared.Administration;
using Robust.Server.Player;
using Robust.Shared.Console;

namespace Content.Goobstation.Server._Monkestation.Tokens;

[AdminCommand(AdminFlags.Admin)]
public sealed partial class TokensCommand : LocalizedCommands
{
    [Dependency] private IPlayerLocator _locator = default!;
    [Dependency] private EuiManager _euis = default!;
    [Dependency] private IPlayerManager _playerManager = default!;

    public override string Command => "tokens";

    public override async void Execute(IConsoleShell shell, string argStr, string[] args)
    {
        if (shell.Player is not { } player)
        {
            shell.WriteError(Loc.GetString("shell-cannot-run-command-from-server"));
            return;
        }

        switch (args.Length)
        {
            case 1:
                var located = await _locator.LookupIdByNameOrIdAsync(args[0]);
                if (located is null)
                {
                    shell.WriteError(Loc.GetString($"shell-target-player-does-not-exist"));
                    return;
                }
                var ui = new TokensPanelEui();
                _euis.OpenEui(ui, player);
                ui.ChangePlayer(located.UserId, located.Username);
                break;
            default:
                shell.WriteLine(Loc.GetString($"shell-need-exactly-one-argument"));
                shell.WriteLine(Help);
                return;
        }
    }

    public override CompletionResult GetCompletion(IConsoleShell shell, string[] args)
    {
        if (args.Length != 1)
            return CompletionResult.Empty;

        var options = _playerManager.Sessions.Select(c => c.Name).OrderBy(c => c).ToArray();
        return CompletionResult.FromHintOptions(options, LocalizationManager.GetString("ms-cmd-tokens-hint"));
    }
}
