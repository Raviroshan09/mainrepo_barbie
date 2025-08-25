using System.Collections;
using pblib;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDAssetBundleLoader : MonoBehaviour
    {
        IEnumerator Start()
        {
            PBSceneManager.Instance.Push(new SceneInfoWrapper(BFDConstants.Scene_Ethnicity, true));

            if (!PBAssetBundleManager._Instance.IsAssetBundleLoaded(BFDConstants.BaseAppName, BFDConstants.BaseAppName.ToLower()))
                yield return PBAssetBundleManager._Instance.LoadBundleFromStreamingAsset(BFDConstants.BaseAppName, BFDConstants.BaseAppName.ToLower(), (status) =>
                {
                    PBLogger.log($"Barbie Fashion Designer bundle status : {status}");
                });
        }

        public void GotoNextScene()
        {
            PBLogger.log("[StandaloneSetupScene::GoToNextScene]");
            PBSceneManager.Instance.ReplaceScene(new SceneInfoWrapper("Home"));
        }
    }
}
