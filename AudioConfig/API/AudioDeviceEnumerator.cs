using MartinGC94.AudioConfig.API.Enums;
using MartinGC94.AudioConfig.COM;
using MartinGC94.AudioConfig.COM.Enums;
using MartinGC94.AudioConfig.COM.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;

namespace MartinGC94.AudioConfig.API
{
    internal class AudioDeviceEnumerator : IEnumerable<EnumerationResult<AudioDevice>>
    {
        private readonly uint deviceCount;
        private readonly IMMDeviceCollection deviceCollection;

        public AudioDeviceEnumerator(DeviceKind kind, DeviceState state)
        {
            try
            {
                IMMDeviceEnumerator deviceEnumerator = ComUtils.GetMMDeviceEnumerator();
                deviceEnumerator.EnumAudioEndpoints((EDataFlow)kind, (StateMask)state, out deviceCollection);
                deviceCollection.GetCount(out deviceCount);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to create device enumerator.", error);
            }
        }

        public IEnumerator<EnumerationResult<AudioDevice>> GetEnumerator()
        {
            for (uint i = 0; i < deviceCount; i++)
            {
                IMMDevice device = null;
                Exception error = null;
                try
                {
                    deviceCollection.Item(i, out device);
                }
                catch (Exception errorCatch)
                {
                    error = new ApiException("Failed getting device.", errorCatch);
                }

                if (error != null)
                {
                    yield return new EnumerationResult<AudioDevice>(i, error);
                    continue;
                }

                IPropertyStore propStore = null;
                try
                {
                    device.OpenPropertyStore(PropertyStoreAccess.STGM_READWRITE, out propStore);
                }
                catch
                {
                    try
                    {
                        device.OpenPropertyStore(PropertyStoreAccess.STGM_READ, out propStore);
                    }
                    catch (Exception errorCatch)
                    {
                        error = new ApiException("Failed opening the property store.", errorCatch);
                    }
                }

                yield return error is null
                    ? new EnumerationResult<AudioDevice>(new AudioDevice(device, propStore))
                    : new EnumerationResult<AudioDevice>(i, error);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}