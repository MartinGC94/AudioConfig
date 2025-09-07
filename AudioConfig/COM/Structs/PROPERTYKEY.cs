using System;
using System.Runtime.InteropServices;

namespace MartinGC94.AudioConfig.COM.Structs
{
    [StructLayout(LayoutKind.Sequential)]
    internal struct PROPERTYKEY
    {
        public Guid fmtid;
        public uint pid;

        public PROPERTYKEY(Guid InputId, uint InputPid)
        {
            fmtid = InputId;
            pid = InputPid;
        }

        public static PROPERTYKEY GetInterfaceFriendlyNameKey()
        {
            return new PROPERTYKEY(new Guid("026e516e-b814-414b-83cd-856d6fef4822"), 2);
        }

        public static PROPERTYKEY GetDeviceDescriptionKey()
        {
            return new PROPERTYKEY(new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), 2);
        }

        public static PROPERTYKEY GetDeviceFriendlyNameKey()
        {
            return new PROPERTYKEY(new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"), 14);
        }

        public static PROPERTYKEY GetFormfactorKey()
        {
            return new PROPERTYKEY(new Guid("1da5d803-d492-4edd-8c23-e0c0ffee7f0e"), 0);
        }
    }
}