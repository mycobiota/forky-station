using System.Linq;
using System.Threading.Tasks;
using Content.Server._Funkystation.ServerNews.Eui;
using Content.Server.Administration.Managers;
using Content.Server.Administration.Notes;
using Content.Server.Chat.Managers;
using Content.Server.Database;
using Content.Server.EUI;
using Content.Shared.Administration;
using Robust.Server.Player;
using Robust.Shared.Configuration;
using Robust.Shared.Network;
using Robust.Shared.Player;

namespace Content.Server._Funkystation.ServerNews;

public sealed partial class ServerNewsManager : IServerNewsManager, IPostInjectInit
{
    [Dependency] private IAdminManager _admins = null!;
    [Dependency] private IServerDbManager _db = null!;
    [Dependency] private ILogManager _logManager = null!;
    [Dependency] private EuiManager _euis = null!;
    [Dependency] private IEntitySystemManager _systems = null!;
    [Dependency] private IConfigurationManager _config = null!;
    [Dependency] private IPlayerManager _player = null!;
    [Dependency] private ILocalizationManager _loc = null!;
    [Dependency] private IChatManager _chat = null!;

    private ISawmill _sawmill = null!;
    private const string SawmillId = "server_news_manager";

    public event Action<int>? NewsPublished;
    public event Action? NewsEdited;
    public event Action? NewsDeleted;

    public bool CanPublish(ICommonSession? admin)
    {
        return admin != null && _admins.HasAdminFlag(admin, AdminFlags.ServerNews);
    }

    public void OpenViewerEui(ICommonSession player)
    {
        _euis.OpenEui(new ServerNewsViewerEui(this), player);
    }

    public void OpenEditorEui(ICommonSession admin)
    {
        throw new NotImplementedException();
    }

    public async Task<int?> PublishServerNews(ICommonSession author, string title, string? summary, string body)
    {
        if (!CanPublish(author))
        {
            _sawmill.Warning($"Author {author.Name} tried to publish server news without the required permission to.");
            return null;
        }

        summary ??= TrimTextToSummaryLength(body);

        var newsId = await _db.AddNewsEntry(title, summary, body, author.UserId, DateTime.UtcNow);
        NewsPublished?.Invoke(newsId);
        return newsId;
    }

    public async Task EditServerNews(int newsId, ICommonSession editedBy, string title, string? summary, string body)
    {
        if (!CanPublish(editedBy))
        {
            _sawmill.Warning($"Author {editedBy.Name} tried to edit server news without the required permission to.");
            return;
        }

        summary ??= TrimTextToSummaryLength(body);

        await _db.EditNewsEntry(newsId, title, summary, body, editedBy.UserId, DateTime.UtcNow);
        NewsEdited?.Invoke();
    }

    public async Task DeleteServerNews(int newsId, ICommonSession deletedBy)
    {
        if (!CanPublish(deletedBy))
        {
            _sawmill.Warning($"Author {deletedBy.Name} tried to delete server news without the required permission to.");
            return;
        }

        await _db.DeleteNewsEntry(newsId, deletedBy.UserId, DateTime.UtcNow);
        NewsDeleted?.Invoke();
    }

    // todo: get only the most recent no. of entries / a certain range of entries (pages and stuff)
    public async Task<List<ServerNewsRecord>> GetServerNews()
    {
        return await _db.GetServerNews();
    }

    public void PostInject()
    {
        _sawmill = _logManager.GetSawmill(SawmillId);
    }

    private string TrimTextToSummaryLength(string text)
    {
        return text.Length > 100 ? text[..97] + "..." : text;
    }
}
