using System;
using System.Runtime.InteropServices;
using MartinGC94.AudioConfig.COM.Enums;

namespace MartinGC94.AudioConfig.COM.Interfaces
{
    [ComImport]
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMDeviceEnumerator
    {
        void EnumAudioEndpoints(EDataFlow dataFlow, StateMask dwStateMask, out IMMDeviceCollection ppDevices);
        void GetDefaultAudioEndpoint(EDataFlow dataFlow, ERole role, out IMMDevice ppEndpoint);
        void GetDevice(string pwstrId, out IMMDevice ppDevice);
        void RegisterEndpointNotificationCallback(IMMNotificationClient pClient);
        void UnregisterEndpointNotificationCallback(IMMNotificationClient pClient);
    }
}