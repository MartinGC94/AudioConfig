using System;
using System.Runtime.InteropServices;
using MartinGC94.AudioConfig.COM.Enums;
using MartinGC94.AudioConfig.COM.Structs;

namespace MartinGC94.AudioConfig.COM.Interfaces
{
    [ComImport]
    [Guid("f8679f50-850a-41cf-9c72-430f290290c8")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IPolicyConfig
    {
        void GetMixFormatNotImpl();
        void GetDeviceFormatNotImpl();
        void ResetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName);
        void SetDeviceFormatNotImpl();
        void GetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, bool bDefault, out long pmftDefaultPeriod, out long pmftMinimumPeriod);
        void SetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, long pmftPeriod);
        void GetShareMode([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, out DeviceShareMode pMode);
        void SetShareMode([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, DeviceShareMode mode);
        void GetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, bool bFxStore, ref PROPERTYKEY pKey, out PROPVARIANT pv);
        void SetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, bool bFxStore, ref PROPERTYKEY pKey, ref PROPVARIANT pv);
        void SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, ERole role);
        void SetEndpointVisibility([MarshalAs(UnmanagedType.LPWStr)] string pszDeviceName, bool bVisible);
    }
}