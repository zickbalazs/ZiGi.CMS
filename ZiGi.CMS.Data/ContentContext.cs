using Microsoft.EntityFrameworkCore;
using ZiGi.CMS.Models;
using ZiGi.CMS.Models.Content;
using ZiGi.CMS.Models.PostObjects;

namespace ZiGi.CMS.Data;

public class ContentContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Language> Languages { get; set; }
    public DbSet<Translation> Translations { get; set; }
    public DbSet<Tag> Tags { get; set; }
    public DbSet<Media> Media { get; set; }
    public DbSet<BlockContent> BlockContents { get; set; }
    public DbSet<Block> Blocks { get; set; }
    public DbSet<Summary> PostSummaries { get; set; }
    public DbSet<Thumbnail> PostThumbnails { get; set; }
    public DbSet<Title> PostTitles { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<CalendarEvent> Events { get; set; }
    public DbSet<SystemVariables> Vars { get; set; }  
}