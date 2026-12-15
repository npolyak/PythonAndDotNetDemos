using CSnakes.Runtime;
using CSnakes.Runtime.Python;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.IO;
using System.Text.Json;

var currentdir = Environment.CurrentDirectory;

Console.WriteLine(currentdir);

var builder = Host.CreateApplicationBuilder(args);
var home = Path.Join(Environment.CurrentDirectory, "..", "..", "..", "..", "PythonCode");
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

Console.WriteLine($"END OF PROGRAM");

var quickDemo = env.QuickDemo();

foreach(string str in quickDemo.ScreamNames(["Hello ", "Hi "], 3))
{
    Console.WriteLine(str);
}


