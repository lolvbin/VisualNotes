namespace VisualNotes.API.Entities;

public class BoardNoteConnection
{
    public int Id { get; set; }
    
    public int BoardId { get; set; }
    public Board Board { get; set; } = null!;

    public int SourceNoteId { get; set; }
    public Note SourceNote { get; set; } = null!;

    public int TargetNoteId { get; set; }
    public Note TargetNote { get; set; } = null!;

    public string? Label { get; set; }
}