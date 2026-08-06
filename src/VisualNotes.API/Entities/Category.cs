using VisualNotes.API.Entities;
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ColorHex { get; set; } = "#6366F1";

    // Vínculo com o usuário logado
    public string UserId { get; set; } = string.Empty;

    // Relacionamento 1:N (Uma categoria tem várias notas)
    public ICollection<Note> Notes { get; set; } = new List<Note>();
}