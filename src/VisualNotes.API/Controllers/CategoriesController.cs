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
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/categories
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        // TODO: Retornar categorias apenas do usuário logado
        return Ok(await _context.Categories.Where(c => c.UserId == userId).ToListAsync());
    }

    // GET: api/categories/{id}/usage
    [HttpGet("{id}/usage")]
    public async Task<IActionResult> GetCategoryUsage(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // Seu método helper de pegar o ID do JWT

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var activeNotesCount = await _context.Notes
            .CountAsync(n => n.CategoryId == id && n.UserId == userId && !n.IsDeleted);

        return Ok(new { ActiveNotesCount = activeNotesCount });
    }

    // DELETE: api/categories/{id}?reassignToCategoryId=5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, [FromQuery] int? reassignToCategoryId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (category == null) return NotFound();

        // Se o usuário pediu para reatribuir para outra categoria existente
        if (reassignToCategoryId.HasValue)
        {
            var targetExists = await _context.Categories
                .AnyAsync(c => c.Id == reassignToCategoryId.Value && c.UserId == userId);

            if (!targetExists) return BadRequest("Categoria de destino inválida.");

            // Atualiza todas as notas associadas de uma só vez
            await _context.Notes
                .Where(n => n.CategoryId == id && n.UserId == userId)
                .ExecuteUpdateAsync(s => s.SetProperty(n => n.CategoryId, reassignToCategoryId.Value));
        }

        // Remove a categoria (Se reassignToCategoryId for null, o SetNull do EF assume)
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST: api/categories (Criar Categoria)
[HttpPost]
public async Task<IActionResult> Create([FromBody] Category category)
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrEmpty(userId)) return Unauthorized();

    if (string.IsNullOrWhiteSpace(category.Name))
        return BadRequest("O nome da categoria é obrigatório.");

    category.UserId = userId;
    
    _context.Categories.Add(category);
    await _context.SaveChangesAsync();

    return CreatedAtAction(nameof(GetAll), new { id = category.Id }, category);
}

// PUT: api/categories/{id} (Editar Categoria)
[HttpPut("{id}")]
public async Task<IActionResult> Update(int id, [FromBody] Category dto)
{
    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
    if (string.IsNullOrEmpty(userId)) return Unauthorized();

    var category = await _context.Categories
        .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

    if (category == null) return NotFound();

    category.Name = dto.Name;
    category.ColorHex = dto.ColorHex;

    await _context.SaveChangesAsync();

    return NoContent();
}
}