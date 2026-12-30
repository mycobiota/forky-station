using System.Linq;
using Content.Server.EUI;
using Content.Shared._Funkystation.ServerNews;
using Content.Shared.Eui;

namespace Content.Server._Funkystation.ServerNews.Eui;

public sealed partial class ServerNewsViewerEui(IServerNewsManager serverNewsManager) : BaseEui
{
    public override async void HandleMessage(EuiMessageBase msg)
    {
        base.HandleMessage(msg);

        if (msg is not ServerNewsViewerGetNewsMessage)
            return;
        var news = await serverNewsManager.GetServerNews();
        SendMessage(new ServerNewsViewerReturnNewsMessage(
            news.Select(n => new NewsSummary(n.Id, n.Title, n.Summary, n.CreatedAt)).ToList()));
    }
}
