namespace VisualNotes.Shared;

public class BoardNoteConnectionDto
{
    public int Id { get; set; }
    public int BoardId { get; set; }
    public int SourceNoteId { get; set; }
    public int TargetNoteId { get; set; }
    public string? Label { get; set; }
}