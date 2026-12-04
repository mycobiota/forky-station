using Robust.Shared.GameStates;

namespace Content.Shared._Funkystation.SISTR.Components;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class AutomaTalkReceiverComponent : Component
{
    [AutoNetworkedField, ViewVariables(VVAccess.ReadOnly)]
    public Queue<string> RadioMessages = new (SharedAutomaTalkReceiverSystem.AutomaTalkHistoryLength);
}
