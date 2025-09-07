using MartinGC94.AudioConfig.API;
using MartinGC94.AudioConfig.API.ParamAttributes;
using System.Management.Automation;

namespace MartinGC94.AudioConfig.Commands
{
    [OutputType(typeof(AudioSession))]
    [Cmdlet(VerbsCommon.Get, "AudioSession")]
    public sealed class GetAudioSessionCommand : PSCmdlet
    {
        [Parameter(Mandatory = true, Position = 0, ValueFromPipeline = true)]
        [AudioDeviceTransformer()]
        [ArgumentCompleter(typeof(AudioDeviceIdCompleter))]
        public AudioDevice[] Device { get; set; }

        protected override void ProcessRecord()
        {
            foreach (AudioDevice device in Device)
            {
                AudioSessionEnumerator enumerator;
                try
                {
                    enumerator = new AudioSessionEnumerator(device.MmDevice);
                }
                catch (ApiException error)
                {
                    WriteError(new ErrorRecord(error, "SessionEnumeratorCreationError", Utils.GetErrorCategory(error), device));
                    continue;
                }

                foreach (EnumerationResult<AudioSession> result in enumerator)
                {
                    if (result.item is null)
                    {
                        WriteError(new ErrorRecord(result.exception, "SessionEnumerationError", ErrorCategory.NotSpecified, result.itemIdentifier));
                        continue;
                    }

                    WriteObject(result.item);
                }
            }
        }
    }
}