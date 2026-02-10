using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDSoundManager : MonoBehaviour, IBFDSoundService
    {
        // Note: Instance is intentionally NOT [Obsolete] — 23+ consumer files access AudioClip fields
        // (e.g., BFDSoundManager.Instance.buttonClick) for BFDGameEvents.RaiseSFX(). Use IBFDSoundService
        // via DI for playback methods (PlaySFX, PlayLoop, Stop, Pause, Resume).
        public static BFDSoundManager Instance;

        private AudioSource audioSource;

        // public BFDSFXLibrary sfxLibrary;

        [Header("Sound Effects")]
        public AudioClip buttonClick;
        public AudioClip bodyTypeSelected;
        public AudioClip barbieTileClick;
        public AudioClip selectionScreenSlideIn;
        public AudioClip bottomSwitch;
        public AudioClip cameraShutter;
        public AudioClip colorSwitch;
        public AudioClip curtainClose;
        public AudioClip curtainOpen;
        public AudioClip hatSwitch;
        public AudioClip jacketSwitch;
        public AudioClip particleAnimation;
        public AudioClip puffAnimation;
        public AudioClip randomButton;
        public AudioClip shoesSwitch;
        public AudioClip stickerClick;
        public AudioClip sunglassesSwitch;
        public AudioClip topSwitch;
        public AudioClip zoomOut;
        public AudioClip bgSwitch;
        public AudioClip stickerDelete;
        public AudioClip photoDelete;



        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                BFDGameEvents.OnSFXRequested += PlaySFX;
            }
            else
            {
                Destroy(gameObject);
            }
            audioSource = GetComponent<AudioSource>();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                BFDGameEvents.OnSFXRequested -= PlaySFX;
        }

        public void PlaySFX(AudioClip clip)
        {
            if (clip != null)
                audioSource.PlayOneShot(clip);
        }

        public void PlayLoop(AudioClip clip)
        {
            audioSource.clip = clip;
            audioSource.loop = true;
            audioSource.Play();
        }

        public void Stop()
        {
            audioSource.Stop();
        }

        public void Pause()
        {
            audioSource.Pause();
        }

        public void Resume()
        {
            audioSource.UnPause();
        }
    }
}