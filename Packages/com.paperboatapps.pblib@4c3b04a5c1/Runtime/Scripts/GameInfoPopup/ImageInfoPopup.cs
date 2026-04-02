using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

namespace pblib {
    public class ImageInfoPopup : GameInfoPopup
    {
		public Image popupImg;

        // Start is called before the first frame update
	#if KIDDOPIA
		public override void Start() {
            base.Start();
			//popupImg.sprite = (Sprite)PBAssetBundleManager._Instance.LoadAsset(KConstants.kBaseAppName, KConstants.kBaseBundleName, "Assets/KiddopiaResources/HomeScreen/popups/" + gameName + "_popup.png");
            popupNode.transform.localScale = Vector3.zero;

			string[] gameWithGenericPopups = new string[] { "arcadia", "jrchef", "littlecoders", "tangrams_loadingscene", "stylecity", "zacnzoey", "funnycammy", "littlereaders", "coloringpad", "musictime", "mycaptainkid", "communityhelpers", "buzzle", "fta", "ckseries", "kiddopiatv", "allstars", "alex_handyman", "alex_fishdoctor", "alex_astronaut" };

			string path = "";
			bool showLocalizedPopup = true;
			foreach (string gname in gameWithGenericPopups) {
				if (gameName == gname) {
					showLocalizedPopup = false;
					break;
				}
			}
			if (!showLocalizedPopup) {
				path = "Assets/KiddopiaResources/HomeScreen/" + "popups/" + gameName + "_popup.png";
			} else {
				path = "Assets/KiddopiaResources/HomeScreen/" + PBLocalizationManager.Instance.GetCurrentLanguageCODE() + "/popups/" + gameName + "_popup.png";
			}
			Debug.Log($"[GameInfoPopup::Start] path : {path}");

			popupImg.sprite = PBAssetBundleManager._Instance.GetBundleFromLoadedList(KConstants.kBaseAppName, KConstants.kBaseBundleName).LoadAsset<Sprite>(path);

			if(popupImg.sprite == null) {
				OpenStorePage(onPopupClosedCallback);
				return;
			}

			closeButton.gameObject.SetActive(false);

			popupNode.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBounce).OnComplete(() => {
				closeButton.gameObject.SetActive(true);
			});

			PlayVO();
		}
#endif
    }
}