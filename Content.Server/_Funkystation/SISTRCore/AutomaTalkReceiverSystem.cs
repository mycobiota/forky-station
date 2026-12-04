using System.Globalization;
using Content.Server.Chat.Systems;
using Content.Server.Radio.EntitySystems;
using Content.Shared._Funkystation.SISTR;
using Content.Shared._Funkystation.SISTR.Components;

namespace Content.Server._Funkystation.SistrCore;

public sealed partial class AutomaTalkReceiverSystem : EntitySystem
{
    [Dependency] private RadioSystem _radio = null!;
    [Dependency] private ChatSystem _chat = null!;

    [SubscribeLocalEvent]
    public void OnAutomaTalkChatMessage(Entity<AutomaTalkReceiverComponent> ent, ref AutomaTalkChatMessage args)
    {
        bool shouldCapitalizeTheWordI = (!CultureInfo.CurrentCulture.IsNeutralCulture && CultureInfo.CurrentCulture.Parent.Name == "en")
                                        || (CultureInfo.CurrentCulture.IsNeutralCulture && CultureInfo.CurrentCulture.Name == "en");

        var sanitizedMessage = _chat.SanitizeMessageCapital(
            _chat.SanitizeMessageReplaceWords(args.Message.Trim()));

        if (shouldCapitalizeTheWordI)
            sanitizedMessage = _chat.SanitizeMessageCapitalizeTheWordI(sanitizedMessage, "i");

        _radio.SendRadioMessage(args.Actor, sanitizedMessage, args.Channel, ent);
    }
}
