using System.Collections;
using System.Collections.Generic;
using ContentDelivery;
using UnityEngine;

namespace pblib
{
    public class SubGameInfo : GameInfo
    {
        public override void UpdateAllStickerLayout()
        {

        }

        protected override IEnumerator LaunchGame()
        {
            yield return ContentManager.Instance.LoadBundlesForContent(contentTag);
            PBAudioManager.Instance.StopBGMusic();
            NewTagSystem.IncrementPlayCount(NewStickerID);

            Debug.Log("SubGameName : " + transform.name);
            PBAnalytics.Instance.TrackScreen(transform.name);
            PBAnalytics.Instance.TrackContentSelection(transform.name, "InAppGame");
            InvokeSubGameSelectedAnalytics();
            PBSceneManager.Instance.PushSceneWithTransition(new SceneInfoWrapper(transform.name, orientation == ScreenOrientation.Portrait));
        }

        public virtual void InvokeSubGameSelectedAnalytics () {

        }
    }
}
