using c__notesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace c__notesApp.Data;

public sealed class NotesDbContext(DbContextOptions<NotesDbContext> options) : DbContext(options)
{
    public DbSet<Note> Notes => Set<Note>();
}
