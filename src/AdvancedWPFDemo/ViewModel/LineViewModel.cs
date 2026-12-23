using System.ComponentModel;

namespace AdvancedWPFDemo.ViewModel;

public partial class LineViewModel : ObservableObject
{
    [ObservableProperty]
    public partial ShapeViewModel From { get; set; }
    [ObservableProperty]
    public partial ShapeViewModel To { get; set; }
    [ObservableProperty]
    public partial string Label { get; set; }
    public virtual DoubleCollection DashLength => [1, 0];

    public Point Center => From.CanvasCenter + (To.CanvasCenter - From.CanvasCenter) / 2;

    // The center moves when one of the shapes moves.
    partial void OnFromChanged(ShapeViewModel oldValue, ShapeViewModel newValue) => FollowShape(oldValue, newValue);
    partial void OnToChanged(ShapeViewModel oldValue, ShapeViewModel newValue) => FollowShape(oldValue, newValue);

    void FollowShape(ShapeViewModel oldShape, ShapeViewModel newShape)
    {
        if (oldShape != null) PropertyChangedEventManager.RemoveHandler(oldShape, ShapeMoved, nameof(ShapeViewModel.CanvasCenter));
        if (newShape != null) PropertyChangedEventManager.AddHandler(newShape, ShapeMoved, nameof(ShapeViewModel.CanvasCenter));
        OnPropertyChanged(nameof(Center));
    }

    void ShapeMoved(object sender, PropertyChangedEventArgs e) => OnPropertyChanged(nameof(Center));
}
