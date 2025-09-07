using MartinGC94.AudioConfig.API;
using MartinGC94.AudioConfig.API.Enums;
using MartinGC94.AudioConfig.API.ParamAttributes;
using System;
using System.Management.Automation;
using System.Text.RegularExpressions;

namespace MartinGC94.AudioConfig.Commands
{
    [OutputType(typeof(AudioDevice))]
    [Cmdlet(VerbsCommon.Get, "AudioDevice", DefaultParameterSetName = "GetAll")]
    public sealed class GetAudioDeviceCommand : PSCmdlet
    {
        [Parameter(Mandatory = true, Position = 0, ParameterSetName = "GetByID")]
        [ArgumentCompleter(typeof(AudioDeviceIdCompleter))]
        [ValidatePattern(Utils.deviceIdPatternText, Options = RegexOptions.IgnoreCase)]
        public string[] ID { get; set; }

        [Parameter(ParameterSetName = "GetAll")]
        [Parameter(ParameterSetName = "GetByRole")]
        public DeviceKind DeviceType { get; set; } = DeviceKind.Any;

        [Parameter(ParameterSetName = "GetAll")]
        public DeviceState State { get; set; } = DeviceState.Active | DeviceState.Disabled | DeviceState.Unplugged;

        [Parameter(Mandatory = true, ParameterSetName = "GetByRole")]
        public DeviceRole Role { get; set; }

        protected override void EndProcessing()
        {
            switch (ParameterSetName)
            {
                case "GetAll":
                    GetAll();
                    break;
                case "GetByID":
                    GetByID();
                    break;
                case "GetByRole":
                    GetByRole();
                    break;
                default:
                    break;
            }
        }

        void GetAll()
        {
            AudioDeviceEnumerator enumerator;
            try
            {
                enumerator = new AudioDeviceEnumerator(DeviceType, State);
            }
            catch (ApiException error)
            {
                ThrowTerminatingError(new ErrorRecord(error, "EnumeratorCreationFailed", Utils.GetErrorCategory(error), null));
                return;
            }

            foreach (EnumerationResult<AudioDevice> result in enumerator)
            {
                if (result.item is null)
                {
                    WriteError(new ErrorRecord(result.exception, "DeviceEnumerationError", Utils.GetErrorCategory(result.exception), result.itemIdentifier));
                    continue;
                }

                WriteObject(result.item);
            }
        }

        void GetByID()
        {
            try
            {
                foreach (EnumerationResult<AudioDevice> result in AudioDevice.GetDevicesById(ID))
                {
                    if (result.item is null)
                    {
                        WriteError(new ErrorRecord(result.exception, "GetDeviceByIdError", Utils.GetErrorCategory(result.exception), result.itemIdentifier));
                        continue;
                    }

                    WriteObject(result.item);
                }
            }
            catch (ApiException error)
            {
                ThrowTerminatingError(new ErrorRecord(error, "DeviceIDEnumeratorCreationFailed", Utils.GetErrorCategory(error), null));
            }
        }

        void GetByRole()
        {
            DeviceKind[] deviceKinds = DeviceType == DeviceKind.Any
                ? new DeviceKind[] { DeviceKind.Playback, DeviceKind.Recording }
                : new DeviceKind[] { DeviceType };

            foreach (DeviceKind kind in deviceKinds)
            {
                AudioDevice device;
                try
                {
                    device = AudioDevice.GetDefaultAudioDevice(kind, Role);
                }
                catch (Exception error)
                {
                    WriteError(new ErrorRecord(error, "GetByRoleError", Utils.GetErrorCategory(error), null));
                    continue;
                }

                WriteObject(device);
            }
        }
    }
}