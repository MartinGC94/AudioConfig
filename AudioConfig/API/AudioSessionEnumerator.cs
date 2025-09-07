using MartinGC94.AudioConfig.COM.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;

namespace MartinGC94.AudioConfig.API
{
    internal class AudioSessionEnumerator : IEnumerable<EnumerationResult<AudioSession>>
    {
        private readonly uint sessionCount;
        private readonly IAudioSessionEnumerator enumerator;

        public AudioSessionEnumerator(IMMDevice mmDevice)
        {
            Guid id = typeof(IAudioSessionManager2).GUID;
            try
            {
                mmDevice.Activate(ref id, COM.Enums.CLSCTX.CLSCTX_INPROC_SERVER, IntPtr.Zero, out object manager);
                var audioSessionManager = (IAudioSessionManager2)manager;
                audioSessionManager.GetSessionEnumerator(out enumerator);
                enumerator.GetCount(out sessionCount);
            }
            catch (Exception error)
            {
                throw new ApiException("Failed to create session enumerator.", error);
            }
        }

        public IEnumerator<EnumerationResult<AudioSession>> GetEnumerator()
        {
            for (uint i = 0; i < sessionCount; i++)
            {
                IAudioSessionControl2 session = null;
                Exception error = null;
                try
                {
                    enumerator.GetSession(i, out session);
                }
                catch (Exception errorCatch)
                {
                    error = new ApiException("Failed getting the session info.", errorCatch);
                }

                yield return error is null
                    ? new EnumerationResult<AudioSession>(new AudioSession(session, (ISimpleAudioVolume)session))
                    : new EnumerationResult<AudioSession>(i, error);
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}