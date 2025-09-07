using MartinGC94.AudioConfig.COM.Enums;
using System;

namespace MartinGC94.AudioConfig.API.Enums
{
    [Flags()]
    public enum DeviceState : uint
    {
        Active = StateMask.DEVICE_STATE_ACTIVE,
        Disabled = StateMask.DEVICE_STATE_DISABLED,
        NotPresent = StateMask.DEVICE_STATE_NOTPRESENT,
        Unplugged = StateMask.DEVICE_STATE_UNPLUGGED,
        Any = StateMask.DEVICE_STATEMASK_ALL
    }
}