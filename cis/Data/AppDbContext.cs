using cis.Models;
using Microsoft.EntityFrameworkCore;

namespace cis.Data;

public class AppDbContext : DbContext
{
    public DbSet<Topic> Topics { get; set; }
    public DbSet<Idea> Ideas { get; set; }
    public DbSet<Vote> Votes { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Topic>(entity =>
        {
            entity.Property(o => o.UserId).IsRequired();
            entity.HasIndex(o => o.UserId);

            entity.Property(e => e.CreatedAt).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasColumnType("TIMESTAMP").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // Configurar cascade delete para Ideas relacionadas
            entity.HasMany(t => t.Ideas)
                  .WithOne(i => i.Topic)
                  .HasForeignKey(i => i.TopicId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Idea>(entity =>
        {
            entity.Property(o => o.UserId).IsRequired();
            entity.HasIndex(o => o.UserId);

            entity.Property(e => e.CreatedAt).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasColumnType("TIMESTAMP").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("CURRENT_TIMESTAMP");
            
            // Configurar cascade delete para Votes relacionados
            entity.HasMany(i => i.Votes)
                  .WithOne(v => v.Idea)
                  .HasForeignKey(v => v.IdeaId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Vote>(entity =>
        {
            entity.Property(o => o.UserId).IsRequired();
            entity.HasIndex(o => o.UserId);

            entity.Property(e => e.VotedAt).HasColumnType("TIMESTAMP").HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}