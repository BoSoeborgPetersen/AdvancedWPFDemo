namespace AdvancedWPFDemo.UndoRedo;

public record MoveShapesCommand(List<ShapeViewModel> Shapes, Vector Offset) : IUndoRedoCommand
{
    public void Do() => Shapes.ForEach(s => s.Position += Offset);
    public void Undo() => Shapes.ForEach(s => s.Position -= Offset);
}
