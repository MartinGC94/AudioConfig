using MartinGC94.AudioConfig.API;
using MartinGC94.AudioConfig.COM.Interfaces;
using System;
using System.Runtime.InteropServices;

namespace MartinGC94.AudioConfig.COM
{
    internal class ComUtils
    {
        public static Guid AudioConfigContextGuid = new Guid("f7bd7bf7-373a-49ca-abbf-0fa97460467b");

        private static object CreateObjectInstance(Guid comTypeGuid)
        {
            var type = Type.GetTypeFromCLSID(comTypeGuid);
            return Activator.CreateInstance(type);
        }

        public static IMMDeviceEnumerator GetMMDeviceEnumerator()
        {
            object result;
            try
            {
                result = CreateObjectInstance(new Guid("{BCDE0395-E52F-467C-8E3D-C4579291692E}"));
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to create device enumerator", error);
            }

            return (IMMDeviceEnumerator)result;
        }

        public static IPolicyConfig GetDevicePolicyConfig()
        {
            object result;
            try
            {
                result = CreateObjectInstance(new Guid("{870AF99C-171D-4F9E-AF0D-E63DF40C2BC9}"));
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to create device policy config object", error);
            }
            
            return (IPolicyConfig)result;
        }

        public static IAudioPolicyConfigFactory GetAudioPolicyConfig()
        {
            var iid = typeof(IAudioPolicyConfigFactory).GUID;
            object factory;
            try
            {
                RoGetActivationFactory("Windows.Media.Internal.AudioPolicyConfig", ref iid, out factory);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to create audio policy config object", error);
            }
            
            return (IAudioPolicyConfigFactory)factory;
        }

        [DllImport("combase.dll", PreserveSig = false)]
        private static extern void RoGetActivationFactory(
            [MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof(HStringMarshaler))] string activatableClassId,
            [In] ref Guid iid,
            [Out, MarshalAs(UnmanagedType.IUnknown)] out object factory);
    }
}