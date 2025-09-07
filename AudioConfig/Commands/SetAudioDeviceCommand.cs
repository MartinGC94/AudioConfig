using MartinGC94.AudioConfig.API;
using MartinGC94.AudioConfig.API.Enums;
using MartinGC94.AudioConfig.API.ParamAttributes;
using System.Collections.Generic;
using System.Management.Automation;

namespace MartinGC94.AudioConfig.Commands
{
    [Cmdlet(VerbsCommon.Set, "AudioDevice")]
    public sealed class SetAudioDeviceCommand : PSCmdlet
    {
        [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
        [AudioDeviceTransformer()]
        [ArgumentCompleter(typeof(AudioDeviceIdCompleter))]
        public AudioDevice[] Device { get; set; }

        [Parameter()]
        [ValidateRange(0, 100)]
        public float VolumeLevel { get; set; }

        [Parameter()]
        [ChannelVolumeLevelTransformer()]
        public Dictionary<uint, float> ChannelVolumeLevel { get; set; }

        [Parameter()]
        public DeviceRole[] Role { get; set; }

        [Parameter()]
        public SwitchParameter Muted { get; set; }

        [Parameter()]
        public SwitchParameter Disabled { get; set; }

        [Parameter()]
        [ValidateLength(0, 259)]
        public string Name { get; set; }

        protected override void ProcessRecord()
        {
            foreach (AudioDevice device in Device)
            {
                if (MyInvocation.BoundParameters.ContainsKey(nameof(VolumeLevel)))
                {
                    SetVolumeLevel(device);
                }
                if (MyInvocation.BoundParameters.ContainsKey(nameof(ChannelVolumeLevel)))
                {
                    SetChannelVolumeLevel(device);
                }
                if (MyInvocation.BoundParameters.ContainsKey(nameof(Role)))
                {
                    SetRole(device);
                }
                if (MyInvocation.BoundParameters.ContainsKey(nameof(Muted)))
                {
                    SetMuteState(device);
                }
                if (MyInvocation.BoundParameters.ContainsKey(nameof(Disabled)))
                {
                    SetDeviceState(device);
                }
                if (MyInvocation.BoundParameters.ContainsKey(nameof(Name)))
                {
                    SetName(device);
                }
            }
        }

        private void SetVolumeLevel(AudioDevice device)
        {
            try
            {
                device.VolumeLevel = VolumeLevel;
            }
            catch (ApiException apiException)
            {
                WriteError(new ErrorRecord(apiException, "SetVolumeApiError", Utils.GetErrorCategory(apiException), device));
            }
        }
        
        private void SetChannelVolumeLevel(AudioDevice device)
        {
            foreach (uint channel in ChannelVolumeLevel.Keys)
            {
                try
                {
                    device.SetChannelVolumeLevel(channel, ChannelVolumeLevel[channel]);
                }
                catch (ApiException apiException)
                {
                    WriteError(new ErrorRecord(apiException, "SetChannelVolumeApiError", Utils.GetErrorCategory(apiException), device));
                    break;
                }
            }
        }

        private void SetRole(AudioDevice device)
        {
            foreach (DeviceRole role in Role)
            {
                try
                {
                    device.SetRole(role);
                }
                catch (ApiException apiException)
                {
                    WriteError(new ErrorRecord(apiException, "SetRoleError", Utils.GetErrorCategory(apiException), device));
                }
            }
        }

        private void SetMuteState(AudioDevice device)
        {
            try
            {
                device.Muted = Muted;
            }
            catch (ApiException apiException)
            {
                WriteError(new ErrorRecord(apiException, "SetMuteApiError", Utils.GetErrorCategory(apiException), device));
            }
        }

        private void SetDeviceState(AudioDevice device)
        {
            try
            {
                device.SetDeviceState(enabled: !Disabled);
            }
            catch (ApiException apiException)
            {
                WriteError(new ErrorRecord(apiException, "SetDeviceStateError", Utils.GetErrorCategory(apiException), device));
            }
        }

        private void SetName(AudioDevice device)
        {
            try
            {
                device.Name = Name;
            }
            catch (ApiException apiException)
            {
                WriteError(new ErrorRecord(apiException, "SetDeviceNameError", Utils.GetErrorCategory(apiException), device));
            }
        }
    }
}