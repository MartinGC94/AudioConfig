using System;
using System.Runtime.InteropServices;

namespace MartinGC94.AudioConfig.COM.Structs
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct PROPVARIANT
    {
        private ushort vt;
        private ushort wReserved1;
        private ushort wReserved2;
        private ushort wReserved3;
        private IntPtr p;
        private int p2;

        public string StringValue
        {
            get => vt == 31 ? Marshal.PtrToStringUni(p) : string.Empty;
            set
            {
                Clear();
                vt = 31;
                p = Marshal.StringToHGlobalUni(value);
            }
        }

        public uint UintValue
        {
            get => (vt == 19 || vt == 23) ? BitConverter.ToUInt32(GetDataBytes(), 0) : 0;
        }

        public void Clear()
        {
            PropVariantClear(ref this);
        }

        [DllImport("ole32.dll")]
        private static extern int PropVariantClear(ref PROPVARIANT pvar);

        private byte[] GetDataBytes()
        {
            byte[] result = new byte[IntPtr.Size + sizeof(int)];
            if (IntPtr.Size == 4)
            {
                BitConverter.GetBytes(p.ToInt32()).CopyTo(result, 0);
            }
            else if (IntPtr.Size == 8)
            {
                BitConverter.GetBytes(p.ToInt64()).CopyTo(result, 0);
            }

            BitConverter.GetBytes(p2).CopyTo(result, IntPtr.Size);
            return result;
        }
    }
}