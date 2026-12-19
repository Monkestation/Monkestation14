using Content.Goobstation.Common._MACRO.Announcements;
using Content.Server._MACRO.Announcements;
using Content.Shared.Audio;
using Robust.Shared.Audio;
using Robust.Shared.Player;
using Robust.Shared.Prototypes;

namespace Content.Server.Audio;

public sealed partial class ServerGlobalSoundSystem
{
    [Dependency] private AnnouncerManager _announcer = default!;

    public void DispatchEventMusic(Filter filter, SoundSpecifier sound, StationEventMusicType type, AudioParams? audioParams = null)
    {
        var msg = new StationEventMusicEvent(_audio.ResolveSound(sound), type, audioParams ?? sound.Params);
        RaiseNetworkEvent(msg, filter);
    }

    // Monkestation edit start - accept announcement sound
    public void DispatchEventMusic(Filter filter, ProtoId<AnnouncementSoundPrototype> announcement, StationEventMusicType type, AudioParams? audioParams = null)
    {
        if (!_announcer.TryGetAnnouncerSound(announcement, out var sound))
            return;
        var msg = new StationEventMusicEvent(_audio.ResolveSound(sound), type, audioParams ?? sound.Params);
        RaiseNetworkEvent(msg, filter);
    }
    // Monkestation edit end
}
