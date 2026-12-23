namespace AdvancedWPFDemo.UndoRedo;

public interface IUndoRedoCommand
{
    void Do();
    void Undo();
}
