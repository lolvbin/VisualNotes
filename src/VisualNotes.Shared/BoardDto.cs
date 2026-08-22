namespace VisualNotes.Shared;

public class BoardDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int NotesCount { get; set; }
}

public class CreateBoardDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}