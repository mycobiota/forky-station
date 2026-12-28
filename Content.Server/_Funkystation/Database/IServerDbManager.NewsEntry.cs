using System.Threading.Tasks;
using Content.Server._Funkystation.ServerNews;

namespace Content.Server.Database;

public partial interface IServerDbManager
{
    Task<int> AddNewsEntry(string title, string summary, string body, Guid createdBy, DateTime createdAt);
    Task EditNewsEntry(int newsId, string title, string summary, string body, Guid editedBy, DateTime editedAt);
    Task DeleteNewsEntry(int newsId, Guid deletedBy, DateTime deletedAt);
    Task<List<ServerNewsRecord>> GetServerNews();
}
