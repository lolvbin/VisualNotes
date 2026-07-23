using Microsoft.EntityFrameworkCore;
using VisualNotes.API.Entities;

namespace VisualNotes.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Note> Notes => Set<Note>();
}