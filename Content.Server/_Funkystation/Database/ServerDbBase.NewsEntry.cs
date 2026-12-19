using System.Linq;
using System.Threading.Tasks;
using Content.Server._Funkystation.ServerNews;
using Content.Server.Database._Funkystation;
using Microsoft.EntityFrameworkCore;

namespace Content.Server.Database;

public abstract partial class ServerDbBase
{
    public virtual async Task<int> AddNewsEntry(string title, string summary, string body, Guid createdBy, DateTimeOffset createdAt)
    {
        await using var db = await GetDb();
        var news = new NewsEntry
        {
            Title = title,
            Summary = summary,
            BodyText = body,
            CreatedById = createdBy,
            CreatedAt = createdAt.UtcDateTime,
        };

        db.DbContext.ServerNews.Add(news);
        await db.DbContext.SaveChangesAsync();
        return news.Id;
    }

    public virtual async Task EditNewsEntry(int newsId,
        string title,
        string summary,
        string body,
        Guid editedBy,
        DateTimeOffset editedAt)
    {
        await using var db = await GetDb();
        var entry = await db.DbContext.ServerNews.SingleAsync(n => n.Id == newsId);

        entry.Title = title;
        entry.Summary = summary;
        entry.BodyText = body;
        entry.HasBeenEdited = true;
        entry.LastEditedById = editedBy;
        entry.LastEditedAt = editedAt.UtcDateTime;

        await db.DbContext.SaveChangesAsync();
    }

    public virtual async Task DeleteNewsEntry(int newsId, Guid deletedBy, DateTimeOffset deletedAt)
    {
        await using var db = await GetDb();
        var entry = await db.DbContext.ServerNews.SingleAsync(n => n.Id == newsId);

        entry.Deleted = true;
        entry.DeletedById = deletedBy;
        entry.DeletedAt = deletedAt.UtcDateTime;

        await db.DbContext.SaveChangesAsync();
    }

    public virtual async Task<List<ServerNewsRecord>> GetServerNews()
    {
        await using var db = await GetDb();
        return db.DbContext.ServerNews.Where(n => !n.Deleted)
            .Include(n => n.CreatedBy)
            .Select(MakeServerNewsRecord)
            .ToList();
    }

    private ServerNewsRecord MakeServerNewsRecord(NewsEntry newsEntry)
    {
        return new ServerNewsRecord(
            Id: newsEntry.Id,
            AuthorUsername: newsEntry.CreatedBy?.LastSeenUserName ?? "Unknown author",
            Title: newsEntry.Title,
            BodyText: newsEntry.BodyText,
            Summary: newsEntry.Summary,
            CreatedAt: newsEntry.CreatedAt,
            HasBeenEdited: newsEntry.HasBeenEdited,
            LastEditedBy: newsEntry.LastEditedBy?.LastSeenUserName,
            LastEditedAt: newsEntry.LastEditedAt
        );
    }
}
