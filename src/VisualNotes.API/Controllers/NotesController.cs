using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisualNotes.API.Data;
using VisualNotes.API.Entities;
using VisualNotes.Shared;

namespace VisualNotes.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/notes (Listar notas paginadas)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoteDto>>> GetNotes([FromQuery] int page = 1, [FromQuery] int limit = 5)
    {
        var notes = await _context.Notes
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(n => new NoteDto
            {
                Id = n.Id,
                Title = n.Title,
                Content = n.Content,
                Category = n.Category,
                Color = n.Color,
                CreatedAt = n.CreatedAt,
                IsPinned = n.IsPinned
            })
            .ToListAsync();

        return Ok(notes);
    }

    // POST: api/notes (Criar uma nova nota)
    [HttpPost]
    public async Task<ActionResult<NoteDto>> CreateNote([FromBody] NoteDto dto)
    {
        var entity = new Note
        {
            Title = dto.Title,
            Content = dto.Content,
            Category = dto.Category,
            Color = dto.Color,
            CreatedAt = DateTime.UtcNow,
            IsPinned = dto.IsPinned
        };

        _context.Notes.Add(entity);
        await _context.SaveChangesAsync();

        dto.Id = entity.Id;
        dto.CreatedAt = entity.CreatedAt;

        return CreatedAtAction(nameof(GetNotes), new { id = entity.Id }, dto);
    }

    // DELETE: api/notes/5 (Deletar uma nota)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}