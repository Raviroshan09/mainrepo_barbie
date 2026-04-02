using System.Collections;
using UnityEngine;

namespace pblib {
	public class TransitionScene : MonoBehaviour {
		[Header("Scene Info")]
		public SceneInfoWrapper sceneInfoWrapper;

		// Start is called before the first frame update
		void Start () {
			StartCoroutine(LaunchScene());
		}

		IEnumerator LaunchScene () {
			if(sceneInfoWrapper.IsPortrait) {
				if(Screen.orientation != ScreenOrientation.Portrait) {
					Screen.autorotateToPortrait = true;
					Screen.autorotateToPortraitUpsideDown = true;
					Screen.autorotateToLandscapeLeft = false;
					Screen.autorotateToLandscapeRight = false;

					yield return new WaitForSeconds(0.25f);
				}
			}
			else {
				if(Screen.orientation != ScreenOrientation.LandscapeLeft && Screen.orientation != ScreenOrientation.LandscapeRight) {
					Screen.autorotateToPortrait = false;
					Screen.autorotateToPortraitUpsideDown = false;
					Screen.autorotateToLandscapeLeft = true;
					Screen.autorotateToLandscapeRight = true;

					yield return new WaitForSeconds(0.25f);
				}
			}

		}

		private void OnDestroy () {
			TransitionHandler.Instance.FadeOutBegin();
		}
	}
}

