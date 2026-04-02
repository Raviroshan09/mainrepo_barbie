using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

namespace pblib {
    public class VideoInfoPopup : GameInfoPopup
    {
        [SerializeField] GameObject overlay;
        [SerializeField] VideoPlayer videoPlayer;

        const string baseVideoPath = "Assets/KiddopiaResources/HomeScreen/video_popups/";

        void OnEnable() {
			videoPlayer.prepareCompleted += OnVideoReady;
		}
#if KIDDOPIA
        public override void Start() {
            base.Start();

            overlay.SetActive(false);
            string path = baseVideoPath + gameName + ".mp4";
            videoPlayer.clip =  PBAssetBundleManager._Instance.LoadAsset<VideoClip>(KConstants.kBaseAppName, "video_ads", path);
            if(videoPlayer.clip == null) {
                OpenStorePage(onPopupClosedCallback);
                return;
            }
            videoPlayer.Prepare();
        }
#endif
        protected override IEnumerator ResumeBGMusic(double seconds) {
			yield return new WaitForSeconds((float)seconds);
            videoPlayer.SetDirectAudioVolume(0, 1.0f);
		}
        private void OnVideoReady(VideoPlayer source) {
            PBAudioManager.Instance.SetBackgroundVolume(0.1f);
            videoPlayer.SetDirectAudioVolume(0, 0.1f);
			source.Play();
            overlay.SetActive(true);
			PlayVO();
		}

        protected override void OnDestroy() {
            base.OnDestroy();
            videoPlayer.targetTexture.Release();
        }
    }
}
