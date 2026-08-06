namespace VisualNotes.API.Entities;

public class Note
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public Category? Category { get; set; }
    public int? CategoryId { get; set; }
    public string Color { get; set; } = "Yellow";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool IsPinned { get; set; } = false;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    public bool IsFavorite { get; set; }

    // 🔒 RELACIONAMENTO COM O USUÁRIO
    public string UserId { get; set; } = string.Empty;
}