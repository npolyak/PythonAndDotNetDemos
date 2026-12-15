using CSnakes.Runtime;
using CSnakes.Runtime.Python;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;

string currentDir = Directory.GetCurrentDirectory();

Console.WriteLine(currentDir);

var builder = Host.CreateApplicationBuilder(args);
//var home = Path.Join(Environment.CurrentDirectory, ".");
//builder.Services
//    .WithPython()
//    .WithHome(home)
//    .FromRedistributable(); // Downloads Python automatically


var home = Path.Join(Environment.CurrentDirectory, "..", "..", "..");

var venv = Path.Join(home, ".venv");
builder.Services
  .WithPython()
  .WithHome(home)
  .WithVirtualEnvironment(venv)
  .FromNuGet("3.13.15")
  .FromMacOSInstallerLocator("3.13")
  .FromEnvironmentVariable("Python3_ROOT_DIR", "3.13")
  .WithPipInstaller();

var app = builder.Build();
var env = app.Services.GetRequiredService<IPythonEnvironment>();

// Get the Python module
var module = env.Demo();

// Call Python functions
var greeting = module.HelloWorld("Alice");
Console.WriteLine(greeting); // Output: Hello, Alice!

var sum = module.AddNumbers(PyObject.From(3), PyObject.From(5));

Console.WriteLine(sum);

string first1 = 
    module.FirstFromList( [ PyObject.From("str1"), PyObject.From("str2"), PyObject.From("str3") ] ).As<string>();
Console.WriteLine(first1);

string first2 =
    module.CallFirstFromList([PyObject.From("str1"), PyObject.From("str2"), PyObject.From("str3")]).As<string>();

Console.WriteLine(first2);

long first3 =
    module.FirstFromIntList([100, 102, 103, 104]);

Console.WriteLine(first3);

var myTestGenericsClass = module.CreateMyTestGenericsClass("Hello from C#");

var result = module.GetValueFromMyTestGenericsClass(myTestGenericsClass);
Console.WriteLine(result);