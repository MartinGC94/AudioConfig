using System.Collections;
using System.Collections.Generic;
using System.Management.Automation;

namespace MartinGC94.AudioConfig.API.ParamAttributes
{
    public sealed class AudioDeviceTransformer : ArgumentTransformationAttribute
    {
        public override object Transform(EngineIntrinsics engineIntrinsics, object inputData)
        {
            object unwrappedInput = inputData is PSObject psObj ? psObj.BaseObject : inputData;

            if (unwrappedInput is AudioDevice || unwrappedInput is IEnumerable<AudioDevice>)
            {
                // It matches the desired type. Let PowerShell handle the PSObject.
                return inputData;
            }

            if (unwrappedInput is string inputAsString)
            {
                foreach (EnumerationResult<AudioDevice> enumResult in AudioDevice.GetDevicesById(new string[] { inputAsString }))
                {
                    if (enumResult.item is null)
                    {
                        throw enumResult.exception;
                    }

                    return enumResult.item;
                }
            }

            if (unwrappedInput is IList enumerable)
            {
                var result = new List<AudioDevice>();
                var idsToEnumerate = new List<string>();
                foreach (object item in enumerable)
                {
                    if (LanguagePrimitives.TryConvertTo(item, out AudioDevice device))
                    {
                        result.Add(device);
                        continue;
                    }

                    string id = LanguagePrimitives.ConvertTo<string>(item);
                    idsToEnumerate.Add(id);
                }

                if (idsToEnumerate.Count > 0)
                {
                    foreach (EnumerationResult<AudioDevice> enumResult in AudioDevice.GetDevicesById(idsToEnumerate))
                    {
                        if (enumResult.item is null)
                        {
                            throw enumResult.exception;
                        }

                        result.Add(enumResult.item);
                    }
                }

                return result.ToArray();
            }

            return inputData;
        }
    }
}
