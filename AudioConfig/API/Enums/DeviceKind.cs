using MartinGC94.AudioConfig.COM.Enums;

namespace MartinGC94.AudioConfig.API.Enums
{
    public enum DeviceKind : uint
    {
        Playback = EDataFlow.eRender,
        Recording = EDataFlow.eCapture,
        Any = EDataFlow.eAll
    }
}