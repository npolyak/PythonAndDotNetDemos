using Microsoft.Web.WebView2.Core;
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace Avalonia.Controls.Win.WebView2.Interop;


[GeneratedComInterface(Options = ComInterfaceOptions.ComObjectWrapper)]
[Guid("A0D6DF20-3B92-416D-AA0C-437A9C727857")]
internal partial interface ICoreWebView2_3 
{
    void TrySuspend(IntPtr handler);
    void Resume();
        
    int get_IsSuspended();

    void SetVirtualHostNameToFolderMapping
        (
            [MarshalAs(UnmanagedType.LPWStr)] string hostName, 
            [MarshalAs(UnmanagedType.LPWStr)] string folderPath,
            CoreWebView2HostResourceAccessKind accessKind);
    void ClearVirtualHostNameToFolderMapping([MarshalAs(UnmanagedType.LPWStr)] string hostName);
}
