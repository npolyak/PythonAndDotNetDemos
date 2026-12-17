using CommunityToolkit.Mvvm.ComponentModel;
using CSnakes.Runtime;
using System.ComponentModel;

namespace AvaCallsPlotly;

[INotifyPropertyChanged]
public partial class PythonCallsViewModel
{
    [ObservableProperty]
    private IPythonEnvironment? _pythonEnvironment;


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNameNotEmpty))]
    private string? _name;


    [ObservableProperty]
    private IPlotlyTest? _plotlyTestCaller;


    [ObservableProperty]
    private bool _isPlotlyTestCallerReady;

    [ObservableProperty]
    private string? _plotHtml;

    public bool IsNameNotEmpty => !string.IsNullOrWhiteSpace(Name);

    public void RunPlotlyTest()
    {
        PlotHtml = PlotlyTestCaller?.TestPlotly();
    }

    public PythonCallsViewModel()
    {
        this.PropertyChanged += PythonCallsViewModel_PropertyChanged;
    }

    private void PythonCallsViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PythonEnvironment))
        {
            // Handle the change in Python environment
            PlotlyTestCaller = PythonEnvironment?.PlotlyTest();
            OnPropertyChanged(nameof(IsPlotlyTestCallerReady));
        }
    }
}
