namespace VisualNotes.Shared;
public class UpdateNotePositionDto
{
    public double PositionX { get; set; }
    public double PositionY { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public int ZIndex { get; set; }
}