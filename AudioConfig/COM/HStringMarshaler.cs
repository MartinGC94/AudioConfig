using System;
using System.Runtime.InteropServices;

namespace MartinGC94.AudioConfig.COM
{
    internal sealed class HStringMarshaler : ICustomMarshaler
    {
        public static readonly HStringMarshaler Instance = new HStringMarshaler();

        public static ICustomMarshaler GetInstance(string _) => Instance;

        public void CleanUpManagedData(object ManagedObj) { }

        public void CleanUpNativeData(IntPtr pNativeData)
        {
            if (pNativeData != IntPtr.Zero)
            {
                Marshal.ThrowExceptionForHR(WindowsDeleteString(pNativeData));
            }
        }

        public int GetNativeDataSize() => -1;

        public IntPtr MarshalManagedToNative(object ManagedObj)
        {
            if (ManagedObj is null)
                return IntPtr.Zero;

            var str = (string)ManagedObj;
            Marshal.ThrowExceptionForHR(WindowsCreateString(str, str.Length, out var ptr));
            return ptr;
        }

        public object MarshalNativeToManaged(IntPtr pNativeData)
        {
            if (pNativeData == IntPtr.Zero)
                return null;

            var ptr = WindowsGetStringRawBuffer(pNativeData, out var length);
            if (ptr == IntPtr.Zero)
                return null;

            if (length == 0)
                return string.Empty;

            return Marshal.PtrToStringUni(ptr, length);
        }

        [DllImport("api-ms-win-core-winrt-string-l1-1-0.dll")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        private static extern int WindowsCreateString([MarshalAs(UnmanagedType.LPWStr)] string sourceString, int length, out IntPtr hstring);

        [DllImport("api-ms-win-core-winrt-string-l1-1-0.dll")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        private static extern int WindowsDeleteString(IntPtr hstring);

        [DllImport("api-ms-win-core-winrt-string-l1-1-0.dll")]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        private static extern IntPtr WindowsGetStringRawBuffer(IntPtr hstring, out int length);
    }
}