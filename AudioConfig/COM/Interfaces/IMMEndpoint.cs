using System;
using System.Runtime.InteropServices;
using MartinGC94.AudioConfig.COM.Enums;

namespace MartinGC94.AudioConfig.COM.Interfaces
{
    [ComImport]
    [Guid("1BE09788-6894-4089-8586-9A2A6C265AC5")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IMMEndpoint
    {
        void GetDataFlow(out EDataFlow pDataFlow);
    }
}