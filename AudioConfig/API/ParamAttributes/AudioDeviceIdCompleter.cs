using System.Collections;
using System.Collections.Generic;
using System.Management.Automation;
using System.Management.Automation.Language;
using MartinGC94.AudioConfig.API.Enums;
using MartinGC94.AudioConfig.Commands;

namespace MartinGC94.AudioConfig.API.ParamAttributes
{
    public sealed class AudioDeviceIdCompleter : IArgumentCompleter
    {
        IEnumerable<CompletionResult> IArgumentCompleter.CompleteArgument(string commandName, string parameterName, string wordToComplete, CommandAst commandAst, IDictionary fakeBoundParameters)
        {
            string cleanInput = wordToComplete is null
                ? "*"
                : wordToComplete.Trim('\'', '"') + "*";
            WildcardPattern inputPattern = WildcardPattern.Get(cleanInput, WildcardOptions.IgnoreCase);

            DeviceKind devKind;
            DeviceState devState;
            if (commandName.Equals("Set-AudioSession"))
            {
                if (inputPattern.IsMatch("Default"))
                {
                    yield return new CompletionResult("Default", "Default", CompletionResultType.ParameterValue, "Default");
                }

                devKind = parameterName.Equals(nameof(SetAudioSessionCommand.InputDeviceId))
                    ? DeviceKind.Recording
                    : DeviceKind.Playback;
                devState = DeviceState.Active;
            }
            else
            {
                devKind = DeviceKind.Any;
                devState = DeviceState.Any;
            }

            AudioDeviceEnumerator enumerator;
            try
            {
                enumerator = new AudioDeviceEnumerator(devKind, devState);
            }
            catch
            {
                yield break;
            }

            foreach (EnumerationResult<AudioDevice> result in enumerator)
            {
                if (result.item != null)
                {
                    string id = result.item.ID;
                    string name = result.item.Name;
                    string deviceName = result.item.DeviceName;
                    if (name == string.Empty)
                    {
                        name = deviceName;
                    }

                    if (inputPattern.IsMatch(id) || inputPattern.IsMatch(name))
                    {
                        yield return new CompletionResult(
                        $"'{id}'",
                        name,
                        CompletionResultType.ParameterValue,
                        $"{deviceName}\nState: {result.item.State}");
                    }
                }
            }
        }
    }
}