using System;
using System.Collections;
using System.Collections.Generic;
using System.Management.Automation;

namespace MartinGC94.AudioConfig.API.ParamAttributes
{
    public sealed class ChannelVolumeLevelTransformer : ArgumentTransformationAttribute
    {
        public override object Transform(EngineIntrinsics engineIntrinsics, object inputData)
        {
            object unwrappedInput = inputData is PSObject psObj ? psObj.BaseObject : inputData;

            if (unwrappedInput is Dictionary<uint, float> inputAsGenericDict)
            {
                foreach (var level in inputAsGenericDict.Values)
                {
                    if (level > 100 || level < 0)
                    {
                        throw new ArgumentException($"Volume levels must be between 0 and 100%");
                    }
                }

                return inputAsGenericDict;
            }

            if (unwrappedInput is IDictionary inputAsDict)
            {
                var result = new Dictionary<uint, float>(inputAsDict.Count);
                foreach (object key in inputAsDict.Keys)
                {
                    if (!LanguagePrimitives.TryConvertTo(key, out uint channelId))
                    {
                        throw new ArgumentException($"The key '{key}' could not be converted to a channel ID.");
                    }

                    object value = inputAsDict[key];
                    if (!LanguagePrimitives.TryConvertTo(value, out float level))
                    {
                        throw new ArgumentException($"The value '{value}' could not be converted to a valid number.");
                    }

                    if (level > 100 || level < 0)
                    {
                        throw new ArgumentException($"Volume levels must be between 0 and 100%");
                    }

                    result.Add(channelId, level);
                }

                return result;
            }

            return inputData;
        }
    }
}