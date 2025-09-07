using System;

namespace MartinGC94.AudioConfig.COM.Enums
{
    [Flags()]
    internal enum StateMask : uint
    {
        DEVICE_STATE_ACTIVE = 0x1,
        DEVICE_STATE_DISABLED = 0x2,
        DEVICE_STATE_NOTPRESENT = 0x4,
        DEVICE_STATE_UNPLUGGED = 0x8,
        DEVICE_STATEMASK_ALL = 0xF
    }
}