using MartinGC94.AudioConfig.API;
using MartinGC94.AudioConfig.API.ParamAttributes;
using System;
using System.Management.Automation;
using System.Text.RegularExpressions;

namespace MartinGC94.AudioConfig.Commands
{
    [Cmdlet(VerbsCommon.Set, "AudioSession")]
    public sealed class SetAudioSessionCommand : PSCmdlet
    {
        [Parameter(Mandatory = true, ValueFromPipeline = true, Position = 0)]
        public AudioSession[] Session { get; set; }

        [Parameter()]
        public string DisplayName { get; set; }

        [Parameter()]
        [ValidateRange(0, 100)]
        public float VolumeLevel { get; set; }

        [Parameter()]
        public SwitchParameter Muted { get; set; }

        [Parameter()]
        [ArgumentCompleter(typeof(AudioDeviceIdCompleter))]
        [ValidatePattern(Utils.deviceIdPatternWithDefaultText, Options = RegexOptions.IgnoreCase)]
        public string InputDeviceId { get; set; }

        [Parameter()]
        [ArgumentCompleter(typeof(AudioDeviceIdCompleter))]
        [ValidatePattern(Utils.deviceIdPatternWithDefaultText, Options = RegexOptions.IgnoreCase)]
        public string OutputDeviceId { get; set; }

        protected override void ProcessRecord()
        {
            foreach (AudioSession session in Session)
            {
                if (MyInvocation.BoundParameters.ContainsKey(nameof(DisplayName)))
                {
                    SetDisplayName(session);
                }
                if (MyInvocation.BoundParameters.ContainsKey(nameof(VolumeLevel)))
                {
                    SetVolumeLevel(session);
                }
                if (MyInvocation.BoundParameters.ContainsKey(nameof(Muted)))
                {
                    SetMuteState(session);
                }
                if (MyInvocation.BoundParameters.ContainsKey(nameof(InputDeviceId)))
                {
                    SetInputOrOutputDevice(session, inputDevice: true);
                }
                if (MyInvocation.BoundParameters.ContainsKey(nameof(OutputDeviceId)))
                {
                    SetInputOrOutputDevice(session, inputDevice: false);
                }
            }
        }

        private void SetDisplayName(AudioSession session)
        {
            try
            {
                session.DisplayName = DisplayName;
            }
            catch (ApiException error)
            {
                WriteError(new ErrorRecord(error, "SetDisplayNameError", Utils.GetErrorCategory(error), session));
            }
        }

        private void SetVolumeLevel(AudioSession session)
        {
            try
            {
                session.VolumeLevel = VolumeLevel;
            }
            catch (ApiException error)
            {
                WriteError(new ErrorRecord(error, "SetVolumeLevelError", Utils.GetErrorCategory(error), session));
            }
        }

        private void SetMuteState(AudioSession session)
        {
            try
            {
                session.Muted = Muted;
            }
            catch (ApiException error)
            {
                WriteError(new ErrorRecord(error, "SetMuteStateError", Utils.GetErrorCategory(error), session));
            }
        }

        private void SetInputOrOutputDevice(AudioSession session, bool inputDevice)
        {
            try
            {
                if (inputDevice)
                {
                    session.InputDeviceId = InputDeviceId;
                }
                else
                {
                    session.OutputDeviceId = OutputDeviceId;
                }
            }
            catch (ArgumentException argError)
            {
                if (argError.ParamName == nameof(AudioSession.ProcessId))
                {
                    var record = new ErrorRecord(argError, "SetInputOrOutputOnSystemError", Utils.GetErrorCategory(argError), session)
                    {
                        ErrorDetails = new ErrorDetails(string.Empty)
                        {
                            RecommendedAction = "Use 'Set-AudioDevice -Role' to configure the default input/output device."
                        }
                    };
                    WriteError(record);
                }
                else
                {
                    string id = inputDevice
                        ? InputDeviceId
                        : OutputDeviceId;
                    WriteError(new ErrorRecord(argError, "InvalidDeviceIdError", Utils.GetErrorCategory(argError), id));
                }
            }
            catch (ApiException error)
            {
                WriteError(new ErrorRecord(error, "UnknownErrorForDefaultDeviceUpdate", Utils.GetErrorCategory(error), session));
            }
        }
    }
}