using System.Threading.Tasks;
using Content.Server._Funkystation.ServerNews;
using Content.Server.Database._Funkystation;

namespace Content.Server.Database;

public sealed partial class ServerDbManager
{
    public Task<int> AddNewsEntry(string title, string summary, string body, Guid createdBy, DateTimeOffset createdAt)
    {
        DbWriteOpsMetric.Inc();

        return RunDbCommand(() => _db.AddNewsEntry(title, summary, body, createdBy, createdAt));
    }

    public Task EditNewsEntry(int newsId,
        string title,
        string summary,
        string body,
        Guid editedBy,
        DateTimeOffset editedAt)
    {
        DbWriteOpsMetric.Inc();

        return RunDbCommand(() => _db.EditNewsEntry(newsId, title, summary, body, editedBy, editedAt));
    }

    public Task DeleteNewsEntry(int newsId, Guid deletedBy, DateTimeOffset deletedAt)
    {
        DbWriteOpsMetric.Inc();
        return RunDbCommand(() => _db.DeleteNewsEntry(newsId, deletedBy, deletedAt));
    }

    public Task<List<ServerNewsRecord>> GetServerNews()
    {
        DbReadOpsMetric.Inc();
        return RunDbCommand(() => _db.GetServerNews());
    }
}
