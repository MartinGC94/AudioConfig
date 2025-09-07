using System;
using System.Runtime.InteropServices;

namespace MartinGC94.AudioConfig.COM.Interfaces
{
    [ComImport]
    [Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioSessionEnumerator
    {
        void GetCount(out uint SessionCount);
        void GetSession(uint SessionCount, out IAudioSessionControl2 Session);
    }
}