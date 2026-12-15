using CommunityToolkit.Mvvm.ComponentModel;
using CSnakes.Runtime;
using System.ComponentModel;

namespace AvaCallsPython;

[INotifyPropertyChanged]
public partial class PythonCallsViewModel
{
    [ObservableProperty]
    private IPythonEnvironment? _pythonEnvironment;


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNameNotEmpty))]
    private string? _name;


    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ResultGreeting))]
    private IGreeting? _greetingCaller;


    [ObservableProperty]
    private string? _resultGreeting;   

    public bool IsGreetingCallerReady => GreetingCaller != null;

    public bool IsNameNotEmpty => !string.IsNullOrWhiteSpace(Name);

    public void GetGreeting()
    {
        ResultGreeting = GreetingCaller?.Greet(Name ?? string.Empty);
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
            GreetingCaller = PythonEnvironment?.Greeting();
            OnPropertyChanged(nameof(IsGreetingCallerReady));
        }
    }
}
