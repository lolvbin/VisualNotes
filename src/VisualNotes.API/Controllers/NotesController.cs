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

    // ENDPOINT PARA NOTAS RECENTES (Paginadas e Filtradas - Sempre 5 por página)
[HttpGet]
public async Task<ActionResult<IEnumerable<NoteDto>>> GetNotes(
    [FromQuery] string? search = null,
    [FromQuery] string? category = null,
    [FromQuery] string? color = null,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 5)
{
    // Traz apenas notas NÃO FIXADAS e NÃO DELETADAS
    var query = _context.Notes.Where(n => !n.IsPinned && !n.IsDeleted);

    // Filtro por Categoria
    if (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
    {
        query = query.Where(n => n.Category.ToLower() == category.ToLower());
    }

    // Filtro por Cor
    if (!string.IsNullOrWhiteSpace(color) && !color.Equals("All", StringComparison.OrdinalIgnoreCase))
    {
        query = query.Where(n => n.Color.ToLower() == color.ToLower());
    }

    // Busca por Texto
    if (!string.IsNullOrWhiteSpace(search))
    {
        var searchLower = search.ToLower();
        query = query.Where(n => 
            n.Title.ToLower().Contains(searchLower) || 
            n.Content.ToLower().Contains(searchLower) || 
            n.Category.ToLower().Contains(searchLower));
    }

    var notes = await query
        .OrderByDescending(n => n.CreatedAt)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(n => new NoteDto
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            Category = n.Category,
            Color = n.Color,
            CreatedAt = n.CreatedAt,
            DeletedAt = n.DeletedAt,
            IsPinned = n.IsPinned,
            IsDeleted = n.IsDeleted
        })
        .ToListAsync();

    return Ok(notes);
}

    // ENDPOINT PARA NOTAS FIXADAS (Não paginadas - Ficam sempre no topo)
[HttpGet("pinned")]
public async Task<ActionResult<IEnumerable<NoteDto>>> GetPinnedNotes()
{
    var notes = await _context.Notes
        .Where(n => n.IsPinned && !n.IsDeleted)
        .OrderByDescending(n => n.CreatedAt)
        .Select(n => new NoteDto
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            Category = n.Category,
            Color = n.Color,
            CreatedAt = n.CreatedAt,
            DeletedAt = n.DeletedAt,
            IsPinned = n.IsPinned,
            IsDeleted = n.IsDeleted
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
            CreatedAt = DateTime.Now,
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

        //_context.Notes.Remove(note);
        note.IsDeleted = true; // Marca como deletada, mas não remove do banco
        note.DeletedAt = DateTime.Now; // Marca a data de deleção    
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // ENDPOINT PARA FIXAR / DESFIXAR NOTA
    [HttpPut("{id}/pin")]
    public async Task<IActionResult> TogglePin(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();

        note.IsPinned = !note.IsPinned;
        await _context.SaveChangesAsync();

        return NoContent();
    }


// Marco 2 colocando novos endpoints para testar

// 1. LISTAR APENAS AS NOTAS DA LIXEIRA (GET api/notes/trash)
[HttpGet("trash")]
public async Task<ActionResult<IEnumerable<NoteDto>>> GetTrashNotes(
    [FromQuery] string? search = null,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10) // Trazendo mais notas por padrão
{
    var query = _context.Notes.AsQueryable();

    // Filtra APENAS as que foram marcadas como deletadas
    query = query.Where(n => n.IsDeleted);

    // Se houver busca, filtra por termo dentro da lixeira
    if (!string.IsNullOrWhiteSpace(search))
    {
        var searchLower = search.ToLower();
        query = query.Where(n => 
            n.Title.ToLower().Contains(searchLower) || 
            n.Content.ToLower().Contains(searchLower) || 
            n.Category.ToLower().Contains(searchLower));
    }

    var notes = await query
        .OrderByDescending(n => n.CreatedAt)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(n => new NoteDto
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            Category = n.Category,
            Color = n.Color,
            CreatedAt = n.CreatedAt,
            IsPinned = n.IsPinned,
            IsDeleted = n.IsDeleted,
            DeletedAt = n.DeletedAt
        })
        .ToListAsync();

    return Ok(notes);
}

    // 2. RESTAURAR NOTA DA LIXEIRA (PUT api/notes/{id}/restore)
    [HttpPut("{id}/restore")]
    public async Task<IActionResult> RestoreNote(int id)
    {
        var note = await _context.Notes.FindAsync(id);
    
        if (note == null || !note.IsDeleted)
        {
            return BadRequest("Nota não encontrada na lixeira para restauração.");
        }

        note.IsDeleted = false; // Tira da lixeira
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // 3. DELETAR PERMANENTEMENTE DO BANCO (DELETE api/notes/{id}/permanent)
    [HttpDelete("{id}/permanent")]
    public async Task<IActionResult> PermanentDeleteNote(int id)
    {
    var note = await _context.Notes.FindAsync(id);

        // Validação defensiva: Só apaga do banco se ELA ESTIVER NA LIXEIRA
        if (note == null || !note.IsDeleted)
        {
            return BadRequest("Ação negada: A nota precisa estar na lixeira antes de ser excluída permanentemente.");
        }

        _context.Notes.Remove(note); // Remove do SQLite de verdade
        await _context.SaveChangesAsync();

        return NoContent();
    }
}