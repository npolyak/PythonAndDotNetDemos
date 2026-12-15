using Avalonia;
using Avalonia.Controls;
using ZstdSharp.Unsafe;

namespace AvaCallsPython;

public partial class MainWindow : Window
{
    public PythonInitViewModel PythonInitializationViewModel { get; set; }

    [GeneratedStyledProperty]
    public partial PythonCallsViewModel PythonCallingViewModel { get; set; }

    public MainWindow()
    {
        PythonInitializationViewModel = new PythonInitViewModel();

        InitializeComponent();

        DataContext = PythonInitializationViewModel;

        this.Loaded += MainWindow_Initialized;
    }

    private async void MainWindow_Initialized(object? sender, System.EventArgs e)
    {
        await PythonInitializationViewModel.InitializePythonEnvironment();

        if (PythonInitializationViewModel.IsPythonEnvironmentReady)
        {
            PythonCallingViewModel = new PythonCallsViewModel
            {
                PythonEnvironment = PythonInitializationViewModel.PythonEnvironment
            };
        }
    }
}