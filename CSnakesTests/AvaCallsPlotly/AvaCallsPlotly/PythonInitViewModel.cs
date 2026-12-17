using System.ComponentModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CSnakes.Runtime;

namespace AvaCallsPlotly;

[INotifyPropertyChanged]
public partial class PythonInitViewModel
{
    public bool IsPythonEnvironmentReady => PythonEnvironment != null;

    public async Task InitializePythonEnvironment()
    {
        if (IsPythonEnvironmentReady)
        {
            return;
        }

        PythonEnvironment = await CSnakesStarter.StartPythonEnvironmentAsync();
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPythonEnvironmentReady))]
    public IPythonEnvironment? _pythonEnvironment;



}
