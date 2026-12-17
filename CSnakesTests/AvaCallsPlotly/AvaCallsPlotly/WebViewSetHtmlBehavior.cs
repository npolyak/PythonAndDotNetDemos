using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform;
using System;

namespace AvaCallsPlotly;

public static partial class WebViewSetHtmlBehavior
{
    [GeneratedAttachedProperty(DefaultValue = null)]
    public static partial string GetHtmlString(NativeWebView webView);


    static WebViewSetHtmlBehavior()
    {
        HtmlStringProperty.Changed.Subscribe(OnHtmlStringChanged);
    }

    static void OnHtmlStringChanged(AvaloniaPropertyChangedEventArgs<string?> e)
    {

        if (e.Sender is NativeWebView webView)
        {
            var htmlString = e.NewValue.GetValueOrDefault();
            if (!string.IsNullOrEmpty(htmlString))
            {
               webView.Navigate(new Uri("file:///" + AppContext.BaseDirectory + "\\Plot.html"));
               webView.NavigateToString(htmlString, new Uri("file:///" + AppContext.BaseDirectory));
            }
        }
    }
}
