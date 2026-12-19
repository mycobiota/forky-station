using System.Threading.Tasks;
using Content.Server.Database;
using Robust.Shared.Player;

namespace Content.Server._Funkystation.ServerNews;

// very much copying the homework of IAdminNotesManager
// and speculating about what sort of things you should be able to do
// specifically "ServerNews" to distinguish from the news published by reporters in-game
public interface IServerNewsManager
{
    event Action<int>? NewsPublished;
    event Action? NewsEdited;
    event Action? NewsDeleted;

    bool CanPublish(ICommonSession? admin);

    Task OpenViewerEui(ICommonSession player);
    Task OpenEditorEui(ICommonSession admin);
    Task<int?> PublishServerNews(ICommonSession author, string title, string? summary, string body);
    Task DeleteServerNews(int newsId, ICommonSession deletedBy);
    Task EditServerNews(int newsId, ICommonSession editedBy, string title, string? summary, string body);

    Task<List<ServerNewsRecord>> GetServerNews();
}
// todo: we need a lot more information about the server news entry (author, deletion, editors, etc)
public record ServerNewsRecord(
    int Id,
    string AuthorUsername,
    string Title,
    string BodyText,
    string Summary,
    DateTime CreatedAt,
    bool HasBeenEdited,
    string? LastEditedBy,
    DateTime? LastEditedAt);
