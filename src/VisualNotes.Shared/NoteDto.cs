namespace VisualNotes.Shared;

public class NoteDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int? CategoryId { get; set; }
    public string? Category { get; set; }
    public string Color { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public bool IsPinned { get; set; } = false;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    public bool IsFavorite { get; set; }

    // Modo canvas
    public double PositionX { get; set; } = 100;
    public double PositionY { get; set; } = 100;
    public double Width { get; set; } = 260;
    public double Height { get; set; } = 200;
    public int ZIndex { get; set; } = 1;
}
