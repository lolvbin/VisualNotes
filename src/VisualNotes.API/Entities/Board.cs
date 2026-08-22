namespace VisualNotes.API.Entities;

public class Board
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacionamento com as Notas
    public List<BoardNote> BoardNotes { get; set; } = new();
}