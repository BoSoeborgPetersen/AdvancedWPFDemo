namespace AdvancedWPFDemo.UndoRedo;

public record AddShapesCommand(ObservableCollection<ShapeViewModel> Shapes, ObservableCollection<LineViewModel> Lines, List<ShapeViewModel> ShapesToAdd, List<LineViewModel> LinesToAdd) : IUndoRedoCommand
{
    public void Do() { ShapesToAdd.ForEach(Shapes.Add); LinesToAdd.ForEach(Lines.Add); }
    public void Undo() { LinesToAdd.ForEach(l => Lines.Remove(l)); ShapesToAdd.ForEach(s => Shapes.Remove(s)); }
}
