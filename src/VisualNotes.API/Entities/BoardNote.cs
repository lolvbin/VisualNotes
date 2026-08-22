namespace VisualNotes.API.Entities;

public class BoardNote
{
    public int Id { get; set; }

    public int BoardId { get; set; }
    public Board Board { get; set; } = null!;

    public int NoteId { get; set; }
    public Note Note { get; set; } = null!;

    public double PositionX { get; set; }
    public double PositionY { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public int ZIndex { get; set; }
}