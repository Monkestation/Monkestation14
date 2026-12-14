using Content.Shared.Access.Systems;
using Content.Shared._Starlight.Radio.Components;
using Robust.Shared.Prototypes;
using System.Diagnostics.CodeAnalysis;

namespace Content.Shared._Monke.Radio.Systems;

public sealed partial class RadioChimeSystem : EntitySystem
{
    [Dependency] private AccessReaderSystem _accessReader = default!;
    [Dependency] private SharedIdCardSystem _idCardSystem = default!;

    public bool TryGetJobChime(EntityUid ent, [NotNullWhen(true)] out RadioChimeComponent? chime)
    {
        chime = null;
        // Ideally this would only use `SharedIdCardSystem.TryFindIdCard()` rather than needing accessReader, but currently that doesn't check the offhand.
        if (!_accessReader.FindAccessItemsInventory(ent, out var items))
        {
            return false;
        }

        foreach (var item in items)
        {
            // Check if each item is an ID card, or if it's a PDA with an ID inside it.
            if (_idCardSystem.TryGetIdCard(item, out var idCard) && TryComp<RadioChimeComponent>(idCard, out var chimeComp))
            {
                chime = chimeComp;
                return true;
            }
        }

        // Couldn't find an ID card
        return false;
    }
}
