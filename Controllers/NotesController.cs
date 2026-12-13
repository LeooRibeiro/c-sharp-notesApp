using c__notesApp.Data;
using c__notesApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace c__notesApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly NotesDbContext _context;

    public NotesController(NotesDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Note>>> GetAll()
    {
        var notes = await _context.Notes.AsNoTracking().ToListAsync();
        return Ok(notes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Note>> GetById(Guid id)
    {
        var note = await _context.Notes.FindAsync(id);
        return note is null ? NotFound() : Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<Note>> Create(NoteInput input)
    {
        var note = new Note
        {
            Id = Guid.NewGuid(),
            Title = input.Title,
            Description = input.Description
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Note>> Update(Guid id, NoteInput input)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note is null)
        {
            return NotFound();
        }

        note.Title = input.Title;
        note.Description = input.Description;

        await _context.SaveChangesAsync();
        return Ok(note);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note is null)
        {
            return NotFound();
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
