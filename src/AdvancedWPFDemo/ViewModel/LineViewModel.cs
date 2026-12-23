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
}
