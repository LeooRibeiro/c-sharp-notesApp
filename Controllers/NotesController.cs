using System.Collections.Concurrent;
using c__notesApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace c__notesApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    // Armazenamento temporário: as notas somem quando a API é reiniciada.
    private static readonly ConcurrentDictionary<Guid, Note> Notes = new();

    [HttpGet]
    public ActionResult<IEnumerable<Note>> GetAll()
    {
        return Ok(Notes.Values);
    }

    [HttpGet("{id:guid}")]
    public ActionResult<Note> GetById(Guid id)
    {
        return Notes.TryGetValue(id, out var note) ? Ok(note) : NotFound();
    }

    [HttpPost]
    public ActionResult<Note> Create(NoteInput input)
    {
        var note = new Note(Guid.NewGuid(), input.Title, input.Description);
        Notes[note.Id] = note;

        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    [HttpPut("{id:guid}")]
    public ActionResult<Note> Update(Guid id, NoteInput input)
    {
        if (!Notes.ContainsKey(id))
        {
            return NotFound();
        }

        var updatedNote = new Note(id, input.Title, input.Description);
        Notes[id] = updatedNote;

        return Ok(updatedNote);
    }

    [HttpDelete("{id:guid}")]
    public IActionResult Delete(Guid id)
    {
        return Notes.TryRemove(id, out _) ? NoContent() : NotFound();
    }
}
