using Content.Client.Eui;
using Content.Shared._Funkystation.ServerNews;
using Content.Shared.Eui;

namespace Content.Client._Funkystation.ServerNews.Eui;

public sealed partial class ServerNewsViewerEui : BaseEui
{
    private ServerNewsViewerWindow? _viewerWindow;

    public override void Opened()
    {
        base.Opened();

        _viewerWindow = new ServerNewsViewerWindow();
        _viewerWindow.OnClose += () => SendMessage(new CloseEuiMessage());
        SendMessage(new ServerNewsViewerGetNewsMessage());
        _viewerWindow.OpenCentered();
    }

    public override void HandleMessage(EuiMessageBase msg)
    {
        base.HandleMessage(msg);

        if (msg is not ServerNewsViewerReturnNewsMessage news)
            return;

        _viewerWindow?.PopulateListItems(news.Summaries);
    }
}
