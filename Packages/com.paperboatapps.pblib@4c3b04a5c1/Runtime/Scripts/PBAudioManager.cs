using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace pblib {
	public class PBAudioManager : MonoBehaviour {
		[SerializeField]
		protected AudioSource bgSource;
		[SerializeField]
		protected AudioSource playOneShotSource;

		[Space(10)]
		/// <summary>
		/// Default Button click
		/// </summary>
		public AudioClip defaultButtonClick;
		public AudioClip defaultButtonClickSoft;

		/// <summary>
        /// Default UI_Click
        /// </summary>
		public AudioClip default_UIClick;

		protected string audioClipBasePath = "Assets/KiddopiaResources/theme";

		public static readonly string kSettingMusicIsOn = "PBSetting.MusicOn";

		private static PBAudioManager _sharedInstance;

		private void Awake() {
			if (_sharedInstance == null) {
				_sharedInstance = this;
			}
		}

		public static PBAudioManager Instance {
			get {
				return _sharedInstance;
			}
		}

		/// <summary>
		/// Plays the BG music, if no parameter is passed then the default/themed kiddopoa BG music is played
		/// </summary>
		/// <param name="clip">Pass the audio clip to be played. Note this is optional if no parameter is passed then default/themed kiddopia BG music is played</param>
		public virtual void PlayBGMusic(AudioClip clip = null) {
			if (!PBPlayerPrefs.GetBool(kSettingMusicIsOn, true))
				return;
			bgSource.clip = clip;
			bgSource.Play();
		}

		/// <summary>
		/// Pause the current BGMusic.
		/// </summary>
		public virtual void PauseBGMusic() {
			bgSource.Pause();
		}

		/// <summary>
		/// Pause the current BGMusic.
		/// </summary>
		public virtual void ResumeBGMusic() {
			bgSource.UnPause();
		}

		/// <summary>
		/// Stops the current BGMusic.
		/// </summary>
		public virtual void StopBGMusic() {
			bgSource.Stop();
		}

		/// <summary>
		/// Play Button Click sfx
		/// </summary>
		/// <param name="clip">Button click audio clip if parameter is null then default defaultButtonClick clip is used</param>
		public virtual void PlayButtonClickSFX(AudioClip clip = null) {
			PlayOneShot(clip != null ? clip : defaultButtonClick);
		}

		public virtual void PlayOneShot(AudioClip clip) {
			playOneShotSource.PlayOneShot(clip);
		}

		public virtual void SetBackgroundVolume(float volume)
        {
			bgSource.volume = volume;
        }

		/// <summary>
		/// Play UI Click sfx
		/// </summary>
		/// <param name="clip">Button click audio clip if parameter is null then default defaultButtonClick clip is used</param>
		public virtual void PlayUIClickSFX(AudioClip clip = null)
		{
			PlayOneShot(clip != null ? clip : default_UIClick);
		}

		public virtual void OnApplicationFocus(bool hasFocus)
		{
			PBLogger.log($"[PBAudioManager::OnApplicationFocus] {hasFocus}");
			if(hasFocus) {
				AudioProxy.disableHardwareButton();
			}
		}

		public bool IsSettingsMusicOn() {
			return PBPlayerPrefs.GetBool(kSettingMusicIsOn, true);
		}

	}
}
