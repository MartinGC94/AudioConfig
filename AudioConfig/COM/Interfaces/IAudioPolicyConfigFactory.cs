using MartinGC94.AudioConfig.COM.Enums;
using System;
using System.Runtime.InteropServices;

namespace MartinGC94.AudioConfig.COM.Interfaces
{
    [ComImport]
    [Guid("ab3d4648-e242-459f-b02f-541c70306324")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface IAudioPolicyConfigFactory
    {
        void GetIids(out int iidCount, out IntPtr iids);
        void GetRuntimeClassName(out IntPtr className);
        void GetTrustLevel(out uint trustLevel);
        void __incomplete__add_CtxVolumeChange();
        void __incomplete__remove_CtxVolumeChanged();
        void __incomplete__add_RingerVibrateStateChanged();
        void __incomplete__remove_RingerVibrateStateChange();
        void __incomplete__SetVolumeGroupGainForId();
        void __incomplete__GetVolumeGroupGainForId();
        void __incomplete__GetActiveVolumeGroupForEndpointId();
        void __incomplete__GetVolumeGroupsForEndpoint();
        void __incomplete__GetCurrentVolumeContext();
        void __incomplete__SetVolumeGroupMuteForId();
        void __incomplete__GetVolumeGroupMuteForId();
        void __incomplete__SetRingerVibrateState();
        void __incomplete__GetRingerVibrateState();
        void __incomplete__SetPreferredChatApplication();
        void __incomplete__ResetPreferredChatApplication();
        void __incomplete__GetPreferredChatApplication();
        void __incomplete__GetCurrentChatApplications();
        void __incomplete__add_ChatContextChanged();
        void __incomplete__remove_ChatContextChanged();
        void SetPersistedDefaultAudioEndpoint(uint processId, EDataFlow flow, ERole role, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(HStringMarshaler))] string deviceId);
        void GetPersistedDefaultAudioEndpoint(uint processId, EDataFlow flow, ERole role, [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(HStringMarshaler))]  out string deviceId);
        void ClearAllPersistedApplicationDefaultEndpoints();
    }
}