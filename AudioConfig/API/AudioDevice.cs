using MartinGC94.AudioConfig.API.Enums;
using MartinGC94.AudioConfig.COM;
using MartinGC94.AudioConfig.COM.Enums;
using MartinGC94.AudioConfig.COM.Interfaces;
using MartinGC94.AudioConfig.COM.Structs;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MartinGC94.AudioConfig.API
{
    public sealed class AudioDevice
    {
        public string Name
        {
            get => GetPropertyValue(PROPERTYKEY.GetDeviceDescriptionKey());
            set => SetDeviceDescription(value);
        }
        public string DeviceName { get; }
        public string ID { get; }
        public DeviceKind DeviceType { get; }
        public FormFactor FormFactor { get; }
        public DeviceState State => GetState();
        public bool Muted
        {
            get => GetMuteState();
            set => SetMuteState(value);
        }
        public float VolumeLevel
        {
            get => GetVolumeLevel();
            set => SetVolumeLevel(value);
        }
        public Dictionary<uint, float> ChannelVolumeLevel => GetChannelVolumeLevel();
        internal IMMDevice MmDevice;
        private IAudioEndpointVolume MasterVolumeControl
        {
            get
            {
                if (_masterVolumeControl is null)
                {
                    _masterVolumeControl = ActivateVolumeControl();
                }

                return _masterVolumeControl;
            }
        }
        private IAudioEndpointVolume _masterVolumeControl = null;
        private readonly IPropertyStore propertyStore;

        private AudioDevice(IMMDevice device) : this(device, GetPropertyStore(device)) { }

        internal AudioDevice(IMMDevice device, IPropertyStore propStore) : this(device, propStore, GetId(device)) { }

        private AudioDevice(IMMDevice device, IPropertyStore propStore, string id)
        {
            MmDevice = device;
            propertyStore = propStore;
            DeviceName = GetPropertyValue(PROPERTYKEY.GetInterfaceFriendlyNameKey());
            ID = id;
            DeviceType = GetDeviceKind();
            FormFactor = GetFormFactor();
        }

        internal static AudioDevice GetDefaultAudioDevice(DeviceKind kind, DeviceRole role)
        {
            IMMDeviceEnumerator enumerator = ComUtils.GetMMDeviceEnumerator();
            IMMDevice device;
            try
            {
                enumerator.GetDefaultAudioEndpoint((EDataFlow)kind, (ERole)role, out device);
            }
            catch (Exception error)
            {
                throw new ApiException($"Failed to find default {role} device of type: {kind}.", error);
            }
            
            return new AudioDevice(device);
        }

        internal static IEnumerable<EnumerationResult<AudioDevice>> GetDevicesById(IEnumerable<string> ids)
        {
            IMMDeviceEnumerator enumerator = ComUtils.GetMMDeviceEnumerator();
            foreach (string id in ids)
            {
                EnumerationResult<AudioDevice> itemResult = null;
                IMMDevice device = null;
                try
                {
                    enumerator.GetDevice(id, out device);
                }
                catch (ArgumentException error)
                {
                    itemResult = new EnumerationResult<AudioDevice>(id, new ArgumentException("Invalid device ID.", error));
                }
                catch (Exception error)
                {
                    itemResult = new EnumerationResult<AudioDevice>(id, new ApiException("Failed getting device by ID.", error));
                }

                if (device != null)
                {
                    var foundDevice = new AudioDevice(device);
                    itemResult = new EnumerationResult<AudioDevice>(foundDevice);
                }

                yield return itemResult;
            }
        }

        private static IPropertyStore GetPropertyStore(IMMDevice device)
        {
            IPropertyStore propStore;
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
                catch (Exception error)
                {
                    throw new ApiException("Failed opening the property store.", error);
                }
            }

            return propStore;
        }

        private string GetPropertyValue(PROPERTYKEY key)
        {
            string result;
            try
            {
                propertyStore.GetValue(ref key, out PROPVARIANT data);
                result = data.StringValue;
                data.Clear();
            }
            catch
            {
                result = string.Empty;
            }

            return result;
        }

        private IAudioEndpointVolume ActivateVolumeControl()
        {
            Guid id = typeof(IAudioEndpointVolume).GUID;
            object newControl;
            try
            {
                MmDevice.Activate(ref id, CLSCTX.CLSCTX_INPROC_SERVER, IntPtr.Zero, out newControl);
            }
            catch (COMException comError)
            {
                if (comError.ErrorCode == -2004287484)
                {
                    throw new ApiException("VolumeControl could not be created because the audio device is not connected.", comError);
                }

                throw new ApiException("VolumeControl could not be created.", comError);
            }
            catch (Exception error)
            {
                throw new ApiException("VolumeControl could not be created.", error);
            }

            return (IAudioEndpointVolume)newControl;
        }

        private void SetDeviceDescription(string description)
        {
            if (description is null)
            {
                description = string.Empty;
            }

            var propertyKey = PROPERTYKEY.GetDeviceDescriptionKey();
            var property = new PROPVARIANT
            {
                StringValue = description
            };

            try
            {
                propertyStore.SetValue(ref propertyKey, ref property);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to update the device name.", error);
            }
            finally
            {
                property.Clear();
            }
        }

        private static string GetId(IMMDevice deviceObject)
        {
            try
            {
                deviceObject.GetId(out string output);
                return output;
            }
            catch { }

            return string.Empty;
        }

        private DeviceKind GetDeviceKind()
        {
            if (MmDevice is IMMEndpoint endpoint)
            {
                try
                {
                    endpoint.GetDataFlow(out EDataFlow flow);
                    return (DeviceKind)flow;
                }
                catch { }
            }

            return DeviceKind.Any;
        }

        private FormFactor GetFormFactor()
        {
            var key = PROPERTYKEY.GetFormfactorKey();
            FormFactor result;
            try
            {
                propertyStore.GetValue(ref key, out PROPVARIANT data);
                result = (FormFactor)data.UintValue;
                data.Clear();
            }
            catch
            {
                result = FormFactor.Unknown;
            }
            return result;
        }

        private DeviceState GetState()
        {
            try
            {
                MmDevice.GetState(out StateMask stateOutput);
                return (DeviceState)stateOutput;
            }
            catch { }

            return DeviceState.Any;
        }

        private bool GetMuteState()
        {
            if (State == DeviceState.NotPresent)
            {
                return true;
            }

            var control = MasterVolumeControl;
            bool muted;
            try
            {
                control.GetMute(out muted);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to get mute state.", error);
            }

            return muted;
        }

        private void SetMuteState(bool muted)
        {
            var control = MasterVolumeControl;
            try
            {
                control.SetMute(muted, ref ComUtils.AudioConfigContextGuid);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to set mute state.", error);
            }
        }

        private float GetVolumeLevel()
        {
            if (State == DeviceState.NotPresent)
            {
                return 0;
            }

            var control = MasterVolumeControl;
            float level;
            try
            {
                control.GetMasterVolumeLevelScalar(out level);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to get volume level.", error);
            }

            return level * 100;
        }

        private void SetVolumeLevel(float level)
        {
            var control = MasterVolumeControl;
            try
            {
                control.SetMasterVolumeLevelScalar(level / 100, ref ComUtils.AudioConfigContextGuid);
            }
            catch (Exception error)
            {
                new ApiException("Failed to set volume level.", error);
            }
        }

        private Dictionary<uint, float> GetChannelVolumeLevel()
        {
            if (State == DeviceState.NotPresent)
            {
                return null;
            }

            var control = MasterVolumeControl;
            uint channelTotal;
            try
            {
                control.GetChannelCount(out channelTotal);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to get the number of channels", error);
            }
            
            var result = new Dictionary<uint, float>((int)channelTotal);
            for (uint i = 0; i < channelTotal; i++)
            {
                float channelLevel;
                try
                {
                    control.GetChannelVolumeLevelScalar(i, out channelLevel);
                }
                catch (Exception error)
                {
                    throw new ApiException($"Failed to get the volume info for channel {i}.", error);
                }

                result.Add(i, channelLevel * 100);
            }

            return result;
        }

        internal void SetChannelVolumeLevel(uint channel, float level)
        {
            var control = MasterVolumeControl;
            try
            {
                control.SetChannelVolumeLevelScalar(channel, level / 100, ref ComUtils.AudioConfigContextGuid);
            }
            catch (Exception error)
            {
                throw new ApiException($"Failed to set volume for channel {channel}", error);
            }
        }

        internal void SetRole(DeviceRole role)
        {
            IPolicyConfig policy = ComUtils.GetDevicePolicyConfig();
            try
            {
                policy.SetDefaultEndpoint(ID, (ERole)role);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to update device role.", error);
            }
        }

        internal void SetDeviceState(bool enabled)
        {
            IPolicyConfig policy = ComUtils.GetDevicePolicyConfig();
            try
            {
                policy.SetEndpointVisibility(ID, enabled);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to update device state.", error);
            }
        }
    }
}