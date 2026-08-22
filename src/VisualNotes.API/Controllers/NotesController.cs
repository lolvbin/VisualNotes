using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisualNotes.API.Data;
using VisualNotes.API.Entities;
using VisualNotes.Shared;

namespace VisualNotes.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ENDPOINT PARA NOTAS RECENTES
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoteDto>>> GetNotes(
        [FromQuery] string? search = null,
        [FromQuery] string? category = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? color = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 5)
    {
        
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrEmpty(userId))
        return Unauthorized();

    // 🛡️ Filtramos estritamente pelas notas do usuário logado!
    var userNotes = _context.Notes.Where(n => n.UserId == userId && !n.IsPinned && !n.IsDeleted);

 if (categoryId.HasValue)
    {
        userNotes = userNotes.Where(n => n.CategoryId == categoryId.Value);
    }
    else if (!string.IsNullOrWhiteSpace(category) && !category.Equals("All", StringComparison.OrdinalIgnoreCase))
    {
        userNotes = userNotes.Where(n => n.Category != null && n.Category.Name.ToLower() == category.ToLower());
    }

    // Busca por Texto (Acessando Name)
    if (!string.IsNullOrWhiteSpace(search))
    {
        var searchLower = search.ToLower();
        userNotes = userNotes.Where(n => 
            n.Title.ToLower().Contains(searchLower) || 
            n.Content.ToLower().Contains(searchLower) || 
            (n.Category != null && n.Category.Name.ToLower().Contains(searchLower)));
    }

    var notes = await userNotes
        .OrderByDescending(n => n.CreatedAt)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(n => new NoteDto
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            Category = n.Category != null ? n.Category.Name : null,
            CategoryId = n.CategoryId,
            Color = n.Color,
            CreatedAt = n.CreatedAt,
            DeletedAt = n.DeletedAt,
            IsPinned = n.IsPinned,
            IsDeleted = n.IsDeleted,
            IsFavorite = n.IsFavorite,
            PositionX = n.PositionX,
            PositionY = n.PositionY,
            Width = n.Width,
            Height = n.Height,
            ZIndex = n.ZIndex,
        })
        .ToListAsync();

    return Ok(notes);
}

    // ENDPOINT PARA NOTAS FIXADAS (Não paginadas - Ficam sempre no topo)
[HttpGet("pinned")]
public async Task<ActionResult<IEnumerable<NoteDto>>> GetPinnedNotes()
{
    var userId = GetUserId();

    var notes = await _context.Notes
        .Where(n => n.UserId == userId && n.IsPinned && !n.IsDeleted)
        .OrderByDescending(n => n.CreatedAt)
        .Select(n => new NoteDto
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            Category = n.Category != null ? n.Category.Name : null,
            CategoryId = n.CategoryId,
            Color = n.Color,
            CreatedAt = n.CreatedAt,
            DeletedAt = n.DeletedAt,
            IsPinned = n.IsPinned,
            IsDeleted = n.IsDeleted,
            IsFavorite = n.IsFavorite,
            PositionX = n.PositionX,
PositionY = n.PositionY,
Width = n.Width,
Height = n.Height,
ZIndex = n.ZIndex,
        })
        .ToListAsync();

    return Ok(notes);
}

    // POST: api/notes (Criar uma nova nota)
    [HttpPost]
    public async Task<ActionResult<NoteDto>> CreateNote([FromBody] NoteDto dto)
    {
        var userId = GetUserId();

        var entity = new Note
        {
            Title = dto.Title,
            Content = dto.Content,
            CategoryId = dto.CategoryId,
            Color = dto.Color,
            CreatedAt = DateTime.Now,
            UserId = userId,
            PositionX = dto.PositionX,
            PositionY = dto.PositionY,
            Width = dto.Width,
            Height = dto.Height,
            ZIndex = dto.ZIndex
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

        var userId = GetUserId();

        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();

        note.IsDeleted = true; 
        note.DeletedAt = DateTime.Now; 
        note.UserId = userId; 
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // ENDPOINT PARA FIXAR / DESFIXAR NOTA
    [HttpPut("{id}/pin")]
    public async Task<IActionResult> TogglePin(int id)
    {
        var userId = GetUserId();

        var note = await _context.Notes.FindAsync(id);
        if (note == null) return NotFound();

        note.IsPinned = !note.IsPinned;
        note.UserId = userId;
        await _context.SaveChangesAsync();

        return NoContent();
    }

// 1. LISTAR APENAS AS NOTAS DA LIXEIRA (GET api/notes/trash)
[HttpGet("trash")]
public async Task<ActionResult<IEnumerable<NoteDto>>> GetTrashNotes(
    [FromQuery] string? search = null,
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
{
    var userId = GetUserId();
    var query = _context.Notes.AsQueryable();

    // Filtra APENAS as que foram marcadas como deletadas
    query = query.Where(n => n.IsDeleted && n.UserId == userId);

    // Se houver busca, filtra por termo dentro da lixeira
    if (!string.IsNullOrWhiteSpace(search))
    {
    var searchLower = search.ToLower();
    query = query.Where(n => 
        n.Title.ToLower().Contains(searchLower) || 
        n.Content.ToLower().Contains(searchLower) || 
        (n.Category != null && n.Category.Name.ToLower().Contains(searchLower)));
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
            Category = n.Category != null ? n.Category.Name : null,
            CategoryId = n.CategoryId,
            Color = n.Color,
            CreatedAt = n.CreatedAt,
            IsPinned = n.IsPinned,
            IsDeleted = n.IsDeleted,
            DeletedAt = n.DeletedAt,
            IsFavorite = n.IsFavorite,
            PositionX = n.PositionX,
PositionY = n.PositionY,
Width = n.Width,
Height = n.Height,
ZIndex = n.ZIndex,
        })
        .ToListAsync();

    return Ok(notes);
}

    // 2. RESTAURAR NOTA DA LIXEIRA (PUT api/notes/{id}/restore)
    [HttpPut("{id}/restore")]
    public async Task<IActionResult> RestoreNote(int id)
    {
        var userId = GetUserId();
        var note = await _context.Notes.FindAsync(id);
    
        if (note == null || !note.IsDeleted || note.UserId != userId)
        {
            return BadRequest("Nota não encontrada na lixeira para restauração.");
        }

        note.IsDeleted = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // 3. DELETAR PERMANENTEMENTE DO BANCO (DELETE api/notes/{id}/permanent)
    [HttpDelete("{id}/permanent")]
    public async Task<IActionResult> PermanentDeleteNote(int id)
    {
    var userId = GetUserId();
    var note = await _context.Notes.FindAsync(id);

        // Validação defensiva: Só apaga do banco se ELA ESTIVER NA LIXEIRA
        if (note == null || !note.IsDeleted || note.UserId != userId)
        {
            return BadRequest("Ação negada: A nota precisa estar na lixeira antes de ser excluída permanentemente.");
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // 1. PUT: api/notes/5 (Editar Nota)
[HttpPut("{id}")]
    public async Task<IActionResult> UpdateNote(int id, NoteDto dto)
    {
        var userId = GetUserId();
        var note = await _context.Notes.FindAsync(id);
        if (note == null || note.IsDeleted || note.UserId != userId) return NotFound();

    note.Title = dto.Title;
    note.Content = dto.Content;
    note.CategoryId = dto.CategoryId;
    note.Color = dto.Color;

    await _context.SaveChangesAsync();
    return NoContent();
}

// 2. PUT: api/notes/5/favorites (Favoritar / Desfavoritar)
[HttpPut("{id}/favorites")]
public async Task<IActionResult> ToggleFavorite(int id)
{
    var userId = GetUserId();
    var note = await _context.Notes.FindAsync(id);
    if (note == null || note.IsDeleted || note.UserId != userId) return NotFound();

    note.IsFavorite = !note.IsFavorite;
    await _context.SaveChangesAsync();
    return NoContent();
}

// 3. GET: api/notes/favorites (Listar Notas Favoritas)
[HttpGet("favorites")]
public async Task<ActionResult<IEnumerable<NoteDto>>> GetFavoriteNotes()
{
    var userId = GetUserId();

    var notes = await _context.Notes
        .Where(n => n.IsFavorite && !n.IsDeleted && n.UserId == userId)
        .OrderByDescending(n => n.CreatedAt)
        .Select(n => new NoteDto
        {
            Id = n.Id,
            Title = n.Title,
            Content = n.Content,
            Category = n.Category != null ? n.Category.Name : null,
            CategoryId = n.CategoryId,
            Color = n.Color,
            CreatedAt = n.CreatedAt,
            IsPinned = n.IsPinned,
            IsFavorite = n.IsFavorite,
            IsDeleted = n.IsDeleted,
            PositionX = n.PositionX,
PositionY = n.PositionY,
Width = n.Width,
Height = n.Height,
ZIndex = n.ZIndex,
        })
        .ToListAsync();

    return Ok(notes);
}

//MEtodo do modo canvas para atualizar a posição da nota
[HttpPut("{id}/position")]
public async Task<IActionResult> UpdatePosition(int id, [FromBody] UpdateNotePositionDto dto)
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    var note = await _context.Notes.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

    if (note == null) return NotFound();

    note.PositionX = dto.PositionX;
    note.PositionY = dto.PositionY;
    note.Width = dto.Width;
    note.Height = dto.Height;
    note.ZIndex = dto.ZIndex;

    await _context.SaveChangesAsync();
    return NoContent();
}
}