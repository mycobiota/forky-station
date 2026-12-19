using System.Threading.Tasks;
using Content.Server._Funkystation.ServerNews;
using Content.Server.Database._Funkystation;

namespace Content.Server.Database;

public sealed partial class ServerDbManager
{
    public Task<int> AddNewsEntry(string bodyText, string summary, Guid createdBy, DateTimeOffset createdAt)
    {
        DbWriteOpsMetric.Inc();
        var news = new NewsEntry
        {
            BodyText = bodyText,
            Summary = summary,
            CreatedById = createdBy,
            CreatedAt = createdAt.UtcDateTime,
        };

        return RunDbCommand(() => _db.AddNewsEntry(news));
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
