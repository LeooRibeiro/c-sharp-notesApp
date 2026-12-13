using System.ComponentModel.DataAnnotations;

namespace c__notesApp.Models;

public sealed record Note(Guid Id, string Title, string Description);

public sealed class NoteInput
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [Required]
    [StringLength(1000, MinimumLength = 1)]
    public string Description { get; init; } = string.Empty;
}
