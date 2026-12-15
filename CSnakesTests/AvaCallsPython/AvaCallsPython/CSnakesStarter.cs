using CSnakes.Runtime;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics.Colors;
using System.Text;
using System.Threading.Tasks;

namespace AvaCallsPython;

public static class CSnakesStarter
{
    private static IPythonEnvironment StartPythonEnvironmentAsync()
    {
        var builder = Host.CreateApplicationBuilder();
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
        return env;
    }

    public static Task<IPythonEnvironment> StartPythonEnvironmentAsync(string[]? args = null)
    {
        Task<IPythonEnvironment> t = Task.Run(StartPythonEnvironmentAsync);

        return t;
    }
}
