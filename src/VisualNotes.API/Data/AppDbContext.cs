using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VisualNotes.API.Entities;

namespace VisualNotes.API.Data;


public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Note> Notes { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Board> Boards { get; set; }
    public DbSet<BoardNote> BoardNotes { get; set; }
    public DbSet<BoardNoteConnection> BoardNoteConnections { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<BoardNote>()
            .HasOne(bn => bn.Board)
            .WithMany(b => b.BoardNotes)
            .HasForeignKey(bn => bn.BoardId);

        builder.Entity<BoardNote>()
            .HasOne(bn => bn.Note)
            .WithMany(n => n.BoardNotes)
            .HasForeignKey(bn => bn.NoteId);
        
        builder.Entity<BoardNoteConnection>(entity =>
        {
        entity.HasOne(c => c.Board)
              .WithMany()
              .HasForeignKey(c => c.BoardId)
              .OnDelete(DeleteBehavior.Cascade);

        entity.HasOne(c => c.SourceNote)
              .WithMany()
              .HasForeignKey(c => c.SourceNoteId)
              .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(c => c.TargetNote)
              .WithMany()
              .HasForeignKey(c => c.TargetNoteId)
              .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
