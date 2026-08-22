namespace VisualNotes.API.Entities;

public class Note
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Color { get; set; } = "fef08a";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public bool IsPinned { get; set; } = false;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
    public bool IsFavorite { get; set; }

    //Categoria
    public Category? Category { get; set; }
    public int? CategoryId { get; set; }

    // 🔒 RELACIONAMENTO COM O USUÁRIO
    public string UserId { get; set; } = string.Empty;

    // 🎨 Propriedades para o Modo Canvas / Quadro
    public double PositionX { get; set; } = 100;
    public double PositionY { get; set; } = 100;
    public double Width { get; set; } = 260;
    public double Height { get; set; } = 200;
    public int ZIndex { get; set; } = 1;


    public int? BoardId { get; set; }
    public Board? Board { get; set; }

    public List<BoardNote> BoardNotes { get; set; } = new();
}