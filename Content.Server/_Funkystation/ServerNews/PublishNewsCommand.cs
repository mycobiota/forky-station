using System.Linq;
using Content.Server._Funkystation.ServerNews.Eui;
using Content.Server.Administration;
using Content.Server.EUI;
using Content.Shared.Administration;
using Robust.Shared.Toolshed;

namespace Content.Server._Funkystation.ServerNews;

[ToolshedCommand(Name = "publish_news"), AdminCommand(AdminFlags.ServerNews)]
public sealed partial class PublishNewsCommand : ToolshedCommand
{
    [Dependency] private IServerNewsManager _serverNewsManager = null!;

    // placeholder until ui is implemented
    [CommandImplementation("publish")]
    public void PublishNews(IInvocationContext ctx, string title, string? summary, string body)
    {
        var author = ctx.Session;
        if (!_serverNewsManager.CanPublish(author))
            return;

        _serverNewsManager.PublishServerNews(author!, title, summary, body);
    }

    [CommandImplementation("edit")]
    public void EditNews(IInvocationContext ctx, int id, string title, string? summary, string body)
    {
        var author = ctx.Session;
        if (!_serverNewsManager.CanPublish(author))
            return;

        _serverNewsManager.EditServerNews(id, author!, title, summary, body);
    }

    [CommandImplementation("test")]
    public void PublishNewsTest(IInvocationContext ctx)
    {
        var author = ctx.Session;
        if (!_serverNewsManager.CanPublish(author))
            return;

        _serverNewsManager.PublishServerNews(author!, "Test news", "This is a test of the server news system.", LoremIpsum2Paragraphs);
    }

    [CommandImplementation("test_no_summary")]
    public void PublishNewsTestNoSummary(IInvocationContext ctx)
    {
        var author = ctx.Session;
        if (!_serverNewsManager.CanPublish(author))
            return;

        _serverNewsManager.PublishServerNews(author!, "Test news without summary", null, LoremIpsum2Paragraphs);
    }

    private const string LoremIpsum2Paragraphs = """
        Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Nam tempora ullamco alias error dicta maiores. Vero tempora dolor odit quae laborum voluptatem. Repellendus commodo laudantium repellendus possimus, veritatis natus est dolor quo ea illo non cupidatat vitae. Occaecat consectetur duis hic consectetur consequuntur cum laudantium, est sunt animi quidem adipisci elit. Ratione quidem cum asperiores eius alias nostrud tempora repudiandae molestias quas ad. Praesentium magnam tenetur aspernatur officiis unde laboris at optio ex anim repellat temporibus sed.
        Elit praesentium dolore excepturi dicta in eius magni error. Eligendi et earum cillum temporibus animi dolore cupidatat odit adipiscing fugit exercitation quas rerum. Duis facilis vero eiusmod error reprehenderit do illo est. Unde error maxime soluta quidem aut veniam occaecat eos et, aut at nulla tempora eiusmod. Odio amet libero adipisci deleniti culpa harum numquam iusto, id necessitatibus dolorem cillum neque.
        """;
}

[ToolshedCommand(Name = "delete_news"), AdminCommand(AdminFlags.ServerNews)]
public sealed partial class DeleteNewsCommand : ToolshedCommand
{
    [Dependency] private IServerNewsManager _serverNewsManager = null!;

    [CommandImplementation]
    public async void DeleteNews(IInvocationContext ctx, int id)
    {
        var author = ctx.Session;
        if (!_serverNewsManager.CanPublish(author))
            return;

        var news = await _serverNewsManager.GetServerNews();
        if (news.Exists(n => n.Id == id))
            await _serverNewsManager.DeleteServerNews(id, ctx.Session!);
    }
}

[ToolshedCommand(Name = "get_news"), AnyCommand]
public sealed partial class GetNewsCommand : ToolshedCommand
{
    [Dependency] private IServerNewsManager _serverNewsManager = null!;

    [CommandImplementation]
    public async void GetNews(IInvocationContext ctx)
    {
        var news = await _serverNewsManager.GetServerNews();

        foreach (var entry in news)
        {
            ctx.WriteLine($"{entry}");
        }
    }
}

[ToolshedCommand(Name = "view_news"), AnyCommand]
public sealed partial class ViewNewsCommand : ToolshedCommand
{
    [Dependency] private IServerNewsManager _serverNewsManager = null!;

    [CommandImplementation]
    public void ViewNews(IInvocationContext ctx)
    {
        if (ctx.Session is null)
            return;

        _serverNewsManager.OpenViewerEui(ctx.Session);
    }
}
