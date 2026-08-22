using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisualNotes.API.Data;
using VisualNotes.API.Entities;
using VisualNotes.Shared;

namespace VisualNotes.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BoardsController : ControllerBase
{
    private readonly AppDbContext _context;

    public BoardsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<BoardDto>>> GetBoards()
    {
        var boards = await _context.Boards
        .Select(b => new BoardDto
        {
            Id = b.Id,
            Name = b.Name,
            Description = b.Description,
            // Filtra para contar apenas os vínculos cujas notas existem no banco
            NotesCount = b.BoardNotes.Count(bn => bn.Note != null)
        })
        .ToListAsync();

    return Ok(boards);
    }

    [HttpPost]
    public async Task<ActionResult<BoardDto>> CreateBoard(CreateBoardDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name)) return BadRequest("Nome obrigatório");

        var board = new Board
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _context.Boards.Add(board);
        await _context.SaveChangesAsync();

        return Ok(new BoardDto { Id = board.Id, Name = board.Name, Description = board.Description, NotesCount = 0 });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBoard(int id)
    {
        var board = await _context.Boards.FindAsync(id);
        if (board == null) return NotFound();

        _context.Boards.Remove(board);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("{boardId}/notes")]
public async Task<ActionResult<List<CanvasNoteDto>>> GetBoardNotes(int boardId)
{
    var notes = await _context.BoardNotes
        .Where(bn => bn.BoardId == boardId && bn.Note != null)
        .Select(bn => new CanvasNoteDto
        {
            NoteId = bn.NoteId,
            Title = bn.Note.Title,
            Content = bn.Note.Content,
            CategoryId = bn.Note.CategoryId,
            // Verificação explícita de nulo para evitar INNER JOIN indevido no SQL
            Category = bn.Note.Category != null ? bn.Note.Category.Name : null,
            Color = bn.Note.Color,
            PositionX = bn.PositionX > 0 ? bn.PositionX : 30,
            PositionY = bn.PositionY > 0 ? bn.PositionY : 30,
            Width = bn.Width > 0 ? bn.Width : 260,
            Height = bn.Height > 0 ? bn.Height : 160,
            ZIndex = bn.ZIndex > 0 ? bn.ZIndex : 1
        })
        .ToListAsync();

    return Ok(notes);
}

    [HttpPost("{boardId}/notes/{noteId}")]
public async Task<IActionResult> AddNoteToBoard(int boardId, int noteId)
{
    var exists = await _context.BoardNotes
        .AnyAsync(bn => bn.BoardId == boardId && bn.NoteId == noteId);

    if (!exists)
    {
        var boardNote = new BoardNote
        {
            BoardId = boardId,
            NoteId = noteId,
            PositionX = 30,
            PositionY = 30,
            Width = 260,
            Height = 160,
            ZIndex = 1
        };

        _context.BoardNotes.Add(boardNote);
        await _context.SaveChangesAsync();
    }

    return Ok();
}

    [HttpDelete("{boardId}/notes/{noteId}")]
    public async Task<IActionResult> RemoveNoteFromBoard(int boardId, int noteId)
    {
        var boardNote = await _context.BoardNotes.FirstOrDefaultAsync(bn => bn.BoardId == boardId && bn.NoteId == noteId);
        if (boardNote != null)
        {
            _context.BoardNotes.Remove(boardNote);
            await _context.SaveChangesAsync();
        }
        return Ok();
    }

    [HttpPut("{boardId}/notes/{noteId}/position")]
    public async Task<IActionResult> UpdateNotePosition(int boardId, int noteId, UpdateCanvasNotePositionDto dto)
    {
        var boardNote = await _context.BoardNotes.FirstOrDefaultAsync(bn => bn.BoardId == boardId && bn.NoteId == noteId);
        if (boardNote == null) return NotFound();

        boardNote.PositionX = dto.PositionX;
        boardNote.PositionY = dto.PositionY;
        boardNote.Width = dto.Width;
        boardNote.Height = dto.Height;
        boardNote.ZIndex = dto.ZIndex;

        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("{boardId}/connections")]
    public async Task<ActionResult<List<BoardNoteConnectionDto>>> GetConnections(int boardId)
    {
        var connections = await _context.BoardNoteConnections
            .Where(c => c.BoardId == boardId)
            .Select(c => new BoardNoteConnectionDto
            {
                Id = c.Id,
                BoardId = c.BoardId,
                SourceNoteId = c.SourceNoteId,
                TargetNoteId = c.TargetNoteId,
                Label = c.Label
            })
            .ToListAsync();

        return Ok(connections);
    }

// Conexões entre notas no quadro

[HttpPost("{boardId}/connections")]
public async Task<ActionResult<BoardNoteConnectionDto>> CreateConnection(int boardId, [FromBody] BoardNoteConnectionDto dto)
{
    // Evita conexões duplicadas ou auto-conexão da nota com ela mesma
    if (dto.SourceNoteId == dto.TargetNoteId)
        return BadRequest("A nota origem e destino não podem ser a mesma.");

    var exists = await _context.BoardNoteConnections
        .AnyAsync(c => c.BoardId == boardId && 
                      ((c.SourceNoteId == dto.SourceNoteId && c.TargetNoteId == dto.TargetNoteId) ||
                       (c.SourceNoteId == dto.TargetNoteId && c.TargetNoteId == dto.SourceNoteId)));

    if (exists)
        return BadRequest("Essa conexão já existe.");

    var connection = new BoardNoteConnection
    {
        BoardId = boardId,
        SourceNoteId = dto.SourceNoteId,
        TargetNoteId = dto.TargetNoteId,
        Label = dto.Label
    };

    _context.BoardNoteConnections.Add(connection);
    await _context.SaveChangesAsync();

    dto.Id = connection.Id;
    dto.BoardId = boardId;

    return CreatedAtAction(nameof(GetConnections), new { boardId }, dto);
}

[HttpDelete("{boardId}/connections/{connectionId}")]
public async Task<IActionResult> DeleteConnection(int boardId, int connectionId)
{
    var connection = await _context.BoardNoteConnections
        .FirstOrDefaultAsync(c => c.BoardId == boardId && c.Id == connectionId);

    if (connection == null)
        return NotFound();

    _context.BoardNoteConnections.Remove(connection);
    await _context.SaveChangesAsync();

    return NoContent();
}
}