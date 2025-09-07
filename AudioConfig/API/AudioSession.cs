using MartinGC94.AudioConfig.API.Enums;
using MartinGC94.AudioConfig.COM;
using MartinGC94.AudioConfig.COM.Enums;
using MartinGC94.AudioConfig.COM.Interfaces;
using System;
using System.Runtime.InteropServices;
using System.Text;

namespace MartinGC94.AudioConfig.API
{
    public sealed class AudioSession
    {
        public string DisplayName
        {
            get => GetDisplayName();
            set => SetDisplayName(value);
        }
        public uint ProcessId => GetProcessId();
        public AudioSessionState State => GetSessionState();
        public float VolumeLevel
        {
            get => GetVolumeLevel();
            set => SetVolumeLevel(value);
        }
        public bool Muted
        {
            get => GetMuteState();
            set => SetMuteState(value);
        }
        public string InputDeviceId
        {
            get => GetInputOutputDeviceId(DeviceKind.Recording);
            set => SetInputOrOutputDeviceId(value, DeviceKind.Recording);
        }
        public string OutputDeviceId
        {
            get => GetInputOutputDeviceId(DeviceKind.Playback);
            set => SetInputOrOutputDeviceId(value, DeviceKind.Playback);
        }
        private IAudioPolicyConfigFactory AudioPolicyConfig
        {
            get
            {
                if (_audioPolicyConfig is null)
                {
                    _audioPolicyConfig = ComUtils.GetAudioPolicyConfig();
                }

                return _audioPolicyConfig;
            }
        }
        private IAudioPolicyConfigFactory _audioPolicyConfig;
        private readonly IAudioSessionControl2 sessionControl;
        private readonly ISimpleAudioVolume volumeControl;

        internal AudioSession(IAudioSessionControl2 sessionControl, ISimpleAudioVolume volumeControl)
        {
            this.sessionControl = sessionControl;
            this.volumeControl = volumeControl;
        }

        private string GetDisplayName()
        {
            string result;
            try
            {
                sessionControl.GetDisplayName(out result);
            }
            catch
            {
                return string.Empty;
            }

            if (result.StartsWith("@"))
            {
                var outBuffer = new StringBuilder(512);
                if (SHLoadIndirectString(result, outBuffer, (uint)outBuffer.Capacity, IntPtr.Zero) == 0)
                {
                    result = outBuffer.ToString();
                }
            }

            return result;
        }

        private void SetDisplayName(string name)
        {
            try
            {
                sessionControl.SetDisplayName(name, ComUtils.AudioConfigContextGuid);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to set the displayName.", error);
            }
        }

        private uint GetProcessId()
        {
            try
            {
                sessionControl.GetProcessId(out uint result);
                return result;
            }
            catch { }

            return uint.MinValue;
        }

        private AudioSessionState GetSessionState()
        {
            try
            {
                sessionControl.GetState(out AudioSessionState result);
                return result;
            }
            catch { }

            return AudioSessionState.Expired;
        }

        private float GetVolumeLevel()
        {
            try
            {
                volumeControl.GetMasterVolume(out float level);
                return level * 100;
            }
            catch { }

            return 0;
        }

        private void SetVolumeLevel(float level)
        {
            try
            {
                volumeControl.SetMasterVolume(level / 100, ref ComUtils.AudioConfigContextGuid);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to set volume level.", error);
            }
        }

        private bool GetMuteState()
        {
            try
            {
                volumeControl.GetMute(out bool result);
                return result;
            }
            catch { }

            return true;
        }

        private void SetMuteState(bool muted)
        {
            try
            {
                volumeControl.SetMute(muted, ref ComUtils.AudioConfigContextGuid);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to set mute state.", error);
            }
        }

        private string GetInputOutputDeviceId(DeviceKind deviceType)
        {
            if (State == AudioSessionState.Expired)
            {
                return "Unknown";
            }

            uint processId = ProcessId;
            if (processId == 0)
            {
                return "Default";
            }

            string rawId;
            try
            {
                AudioPolicyConfig.GetPersistedDefaultAudioEndpoint(processId, (EDataFlow)deviceType, ERole.eConsole, out rawId);
            }
            catch
            {
                return "Unknown";
            }
            
            if (string.IsNullOrEmpty(rawId))
            {
                return "Default";
            }

            // IDs look something like this: \\?\SWD#MMDEVAPI#{0.0.0.00000000}.{3dec2c4f-ea08-470d-861e-ac8c17e1c571}#{e6327cad-dcec-4949-ae8a-991e976a79d2}
            // The device ID is between "\\?\SWD#MMDEVAPI#" and "#{e6327cad-dcec-4949-ae8a-991e976a79d2}"
            // So we just find the last 2 "#" and output the string between those 2.
            int idEndIndex = rawId.LastIndexOf('#');
            int idStartIndex = rawId.LastIndexOf('#', idEndIndex - 1);
            return rawId.Substring(idStartIndex + 1, rawId.Length - (idEndIndex - idStartIndex));
        }

        private void SetInputOrOutputDeviceId(string deviceId, DeviceKind deviceType)
        {
            uint processId = ProcessId;
            if (processId == 0)
            {
                throw new ArgumentException("Cannot modify the input/output device for the system session.", nameof(ProcessId));
            }

            string deviceIdToSet;
            if (string.IsNullOrEmpty(deviceId) || "Default".Equals(deviceId, StringComparison.OrdinalIgnoreCase))
            {
                deviceIdToSet = null;
            }
            else
            {
                string suffix = deviceType == DeviceKind.Playback
                    ? "#{e6327cad-dcec-4949-ae8a-991e976a79d2}"
                    : "#{2eef81be-33fa-4800-9670-1cd474972c3f}";
                deviceIdToSet = @"\\?\SWD#MMDEVAPI#" + deviceId + suffix;
            }
            try
            {
                AudioPolicyConfig.SetPersistedDefaultAudioEndpoint(processId, (EDataFlow)deviceType, ERole.eConsole, deviceIdToSet);
                AudioPolicyConfig.SetPersistedDefaultAudioEndpoint(processId, (EDataFlow)deviceType, ERole.eMultimedia, deviceIdToSet);
            }
            catch (ArgumentException argError)
            {
                throw new ArgumentException("Invalid device ID.", "deviceId", argError);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to update the default endpoint.", error);
            }
        }

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
        private static extern int SHLoadIndirectString(string pszSource, StringBuilder pszOutBuf, uint cchOutBuf, IntPtr ppvReserved);
    }
}