using System;
using System.Runtime.InteropServices;

namespace MartinGC94.AudioConfig.COM.Interfaces
{
    [ComImport]
    [Guid("641DD20B-4D41-49CC-ABA3-174B9477BB08")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioSessionNotification
    {
        void OnSessionCreated(IAudioSessionControl2 NewSession);
    }
}