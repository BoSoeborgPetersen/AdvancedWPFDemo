namespace AdvancedWPFDemo.ViewModel;

public class DashLineViewModel : LineViewModel
{
    public override DoubleCollection DashLength => new() { 2 };
}
