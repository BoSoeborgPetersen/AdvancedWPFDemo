namespace AdvancedWPFDemo.Service;

public class ClipboardService(UndoRedoController undoRedo)
{
    public void Cut(ObservableCollection<ShapeViewModel> shapes, ObservableCollection<LineViewModel> lines)
    {
        Copy(shapes, lines);

        var selectedShapes = shapes.Where(x => x.IsMoveSelected).ToList();
        var selectedLines = lines.Where(x => x.From.IsMoveSelected || x.To.IsMoveSelected).ToList();

        undoRedo.AddAndExecute(new RemoveShapesCommand(shapes, lines, selectedShapes, lines.Where(l => selectedShapes.Any(s => s.Number == l.From.Number || s.Number == l.To.Number)).ToList()));
    }

    public void Copy(ObservableCollection<ShapeViewModel> shapes, ObservableCollection<LineViewModel> lines)
    {
        var selectedShapes = shapes.Where(x => x.IsMoveSelected).ToList();
        var selectedLines = lines.Where(x => x.From.IsMoveSelected && x.To.IsMoveSelected).ToList();

        Diagram diagram = MappingService.Map(selectedShapes, selectedLines);

        Clipboard.SetText(JsonSerializer.Serialize(diagram));
    }

    public void Paste(ObservableCollection<ShapeViewModel> Shapes, ObservableCollection<LineViewModel> Lines)
    {
        var diagram = ParseDiagram(Clipboard.GetText());
        if (diagram == null) return;

        var (loadedShapes, loadedLines) = MappingService.Unmap(diagram, keepNumbers: false);

        // Move the pasted shapes until they do not cover existing shapes.
        while (loadedShapes.Any(l => Shapes.Any(s => (s.Position - l.Position).Length < 10)))
            foreach (var shape in loadedShapes) shape.Position += new Vector(50, 50);

        // Select the pasted shapes instead of the existing shapes, so they can be moved together.
        foreach (var s in Shapes) s.IsMoveSelected = false;
        foreach (var s in loadedShapes) s.IsMoveSelected = true;

        undoRedo.AddAndExecute(new AddShapesCommand(Shapes, Lines, loadedShapes.ToList(), loadedLines.ToList()));
    }

    // Returns null if the text is not a diagram, since the clipboard can contain anything.
    static Diagram ParseDiagram(string text)
    {
        try
        {
            var diagram = JsonSerializer.Deserialize<Diagram>(text);
            return diagram?.Shapes != null && diagram.Lines != null ? diagram : null;
        }
        catch (Exception e) when (e is JsonException or NotSupportedException)
        {
            return null;
        }
    }
}
