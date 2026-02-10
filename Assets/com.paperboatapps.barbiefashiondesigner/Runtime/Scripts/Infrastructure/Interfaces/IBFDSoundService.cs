using UnityEngine;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Abstraction for sound effect playback.
    /// Implemented by BFDSoundManager. Consumers will use this interface
    /// via DI injection instead of accessing BFDSoundManager.Instance directly.
    /// </summary>
    public interface IBFDSoundService
    {
        void PlaySFX(AudioClip clip);
        void PlayLoop(AudioClip clip);
        void Stop();
        void Pause();
        void Resume();
    }
}
