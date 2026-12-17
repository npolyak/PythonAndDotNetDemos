using AvaCallsPlotly;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;
using Avalonia.Controls.Win.WebView2.Interop;

namespace AvaCallsPlotly;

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

        TheWebView.AdapterCreated += TheWebView_AdapterCreated;
        TheWebView.NavigationCompleted += TheWebView_NavigationCompleted;

        GeneratePlotFromFileStringButton.Click += GeneratePlotFromFileStringButton_Click;
    }

    private void GeneratePlotFromFileStringButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        using StreamReader reader = new StreamReader("Plot.html");
        string htmlContent = reader.ReadToEnd();
        TheWebView.NavigateToString(htmlContent);
    }

    private void TheWebView_NavigationCompleted(object? sender, WebViewNavigationCompletedEventArgs e)
    {
        
    }

    private void TheWebView_AdapterCreated(object? sender, WebViewAdapterEventArgs e)
    {
        if (!OperatingSystem.IsWindows())
            return;

        // Obtain the underlying platform handle from NativeWebView
        IPlatformHandle? handle = TheWebView.TryGetPlatformHandle();

        if (handle is IWindowsWebView2PlatformHandle webView2Handle)
        {
            IntPtr coreWebView2Ptr = webView2Handle.CoreWebView2;

            // Wrap the raw COM pointer (or use [GeneratedComInterface] for NativeAOT)
            var coreWebView2 = (ICoreWebView2_3)Marshal.GetObjectForIUnknown(coreWebView2Ptr);

            string folderPath = Path.Combine(AppContext.BaseDirectory, "wwwroot");
            coreWebView2.SetVirtualHostNameToFolderMapping(
                "appassets.example",
                AppContext.BaseDirectory,
                CoreWebView2HostResourceAccessKind.Allow);
        }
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