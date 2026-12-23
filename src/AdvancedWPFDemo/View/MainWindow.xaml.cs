namespace AdvancedWPFDemo.View;

public partial class MainWindow : RibbonWindow
{
    MainViewModel VM;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = VM = Ioc.Default.GetService<MainViewModel>();
        VM.Init();
    }
}
