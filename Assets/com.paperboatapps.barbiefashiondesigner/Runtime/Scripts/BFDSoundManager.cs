using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDSoundManager : MonoBehaviour
    {
        public static BFDSoundManager Instance;

        private AudioSource audioSource;
        // public BFDSFXLibrary sfxLibrary;

        [Header("Sound Effects")]
        public AudioClip buttonClick;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
            audioSource = GetComponent<AudioSource>();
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