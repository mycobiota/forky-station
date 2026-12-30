using Content.Shared.Eui;
using Robust.Shared.Serialization;

namespace Content.Shared._Funkystation.ServerNews;

[Serializable, NetSerializable]
public record struct NewsSummary(
    int Id,
    string Title,
    string Summary,
    DateTime DatePublished);

[Serializable, NetSerializable]
public sealed class ServerNewsViewerGetNewsMessage : EuiMessageBase;

[Serializable, NetSerializable]
public sealed class ServerNewsViewerReturnNewsMessage(List<NewsSummary> summaries) : EuiMessageBase
{
    public List<NewsSummary> Summaries = summaries;
}
