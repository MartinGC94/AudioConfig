using System;
using System.Runtime.InteropServices;
using MartinGC94.AudioConfig.COM.Enums;
using MartinGC94.AudioConfig.COM.Structs;

namespace MartinGC94.AudioConfig.COM.Interfaces
{
    [ComImport]
    [Guid("7991EEC9-7E89-4D85-8390-6C703CEC60C0")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMNotificationClient
    {
        void OnDeviceStateChanged(string pwstrDeviceId, uint dwNewState);
        void OnDeviceAdded(string pwstrDeviceId);
        void OnDeviceRemoved(string pwstrDeviceId);
        void OnDefaultDeviceChanged(EDataFlow flow, ERole role, string pwstrDefaultDeviceId);
        void OnPropertyValueChanged(string pwstrDeviceId, ref PROPERTYKEY key);
    }
}