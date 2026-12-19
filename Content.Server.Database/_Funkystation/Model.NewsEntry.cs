using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Content.Server.Database._Funkystation;

internal static class ModelNewsEntry
{
    // arbitrary number for now but we will need to decide on a max length i think
    // todo: can we use CVars for this?? maybe a max in the DB that can be configured up to? idk
    internal const int MaxNewsEntryLength = 16384;
    internal const int EntryBriefLength = 100;
    internal const int MaxTitleLength = 60;

    public static void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NewsEntry>()
            .HasOne(n => n.CreatedBy)
            .WithMany(pl => pl.ServerNewsPublished)
            .HasForeignKey(n => n.CreatedById)
            .HasPrincipalKey(pl => pl.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<NewsEntry>()
            .HasOne(n => n.DeletedBy)
            .WithMany(pl => pl.ServerNewsDeleted)
            .HasForeignKey(n => n.DeletedById)
            .HasPrincipalKey(pl => pl.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<NewsEntry>()
            .HasOne(n => n.LastEditedBy)
            .WithMany(pl => pl.ServerNewsEdited)
            .HasForeignKey(n => n.LastEditedById)
            .HasPrincipalKey(pl => pl.UserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

[Table("server_news_entries")]
public class NewsEntry
{
    [Required, Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required, MaxLength(ModelNewsEntry.MaxTitleLength)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(ModelNewsEntry.MaxNewsEntryLength)]
    public string BodyText { get; set; } = string.Empty;

    [Required, MaxLength(ModelNewsEntry.EntryBriefLength)]
    public string Summary { get; set; } = string.Empty;

    public NewsFormattingType FormattingType { get; set; } = NewsFormattingType.RobustMarkup;

    [Required] public DateTime CreatedAt { get; set; }

    [ForeignKey("CreatedBy")]
    public Guid? CreatedById { get; set; }
    public Player? CreatedBy { get; set; }

    public bool HasBeenEdited { get; set; }

    [ForeignKey("LastEditedBy")]
    public Guid? LastEditedById { get; set; }
    public Player? LastEditedBy { get; set; }
    public DateTime? LastEditedAt { get; set; }

    public bool Deleted { get; set; }
    [ForeignKey("DeletedBy")] public Guid? DeletedById { get; set; }
    public Player? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

}

public enum NewsFormattingType
{
    RobustMarkup,
    //todo: Markdown
}
