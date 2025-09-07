using System;
using System.Runtime.InteropServices;

namespace MartinGC94.AudioConfig.COM.Interfaces
{
    [ComImport]
    [Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioSessionManager2
    {
        void GetAudioSessionControl(ref Guid AudioSessionGuid, uint StreamFlags, out IAudioSessionControl2 SessionControl);
        void GetSimpleAudioVolume(ref Guid AudioSessionGuid, uint StreamFlags, ISimpleAudioVolume AudioVolume);
        void GetSessionEnumerator(out IAudioSessionEnumerator SessionEnum);
        void RegisterSessionNotification(IAudioSessionNotification SessionNotification);
        void UnregisterSessionNotification(IAudioSessionNotification SessionNotification);
        void RegisterDuckNotificationNotImpl();
        void UnregisterDuckNotificationNotImpl();
    }
}