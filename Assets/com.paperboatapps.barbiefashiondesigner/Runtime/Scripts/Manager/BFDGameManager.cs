using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDGameManager : MonoBehaviour
    {
        public static BFDGameManager Instance { get; private set; }

        public BFDSortingOrderConfig sortingOrderConfig;
        public BFDGameDataSO gameDataSO;

        public Transform playerHolder;
        [Header("Testing Variables")]
        public bool isTestingOn = false;
        public BFDConstants.Ethnicity testEthnicity;
        public BFDConstants.BodyType testBodyType; // For testing purposes

        void Awake()
        {
#if UNITY_EDITOR

            if (isTestingOn)
            {
                BFDConstants.CURRENT_ETHNICITY = testEthnicity;
                BFDConstants.CURRENT_BODY_TYPE = testBodyType;
            }

#endif
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
            Application.targetFrameRate = 60;
        }

        IEnumerator Start()
        {
            Invoke(nameof(PopupBarbie_IntroDialogue), 0.5f);

            //delete all child of player holder
            print("Deleting all child objects of player holder");
            foreach (Transform child in playerHolder)
            {
                Destroy(child.gameObject);
            }
            yield return null;

            if (BFDConstants.CURRENT_BODY_TYPE == BFDConstants.BodyType.Original)
            {
                print("Spawning Original Barbie");
                GameObject player = Instantiate(gameDataSO.barbie_Original, playerHolder);
                player.transform.localPosition = Vector3.zero;
                player.transform.localScale = Vector3.one;
            }
            else if (BFDConstants.CURRENT_BODY_TYPE == BFDConstants.BodyType.Curvy)
            {
                print("Spawning Curvy Barbie");
                GameObject player = Instantiate(gameDataSO.barbie_Curvy, playerHolder);
                player.transform.localPosition = Vector3.zero;
                player.transform.localScale = Vector3.one;
            }
        }

        void PopupBarbie_IntroDialogue()
        {
            BFDPopupBarbie.Instance.PlayAnimation_VO_Enum(VO_Enum.WowSoManyCuteOptionsTakeYourPick, false);
            BFDVOManager.instance.Play_VoiceOver(VO_Enum.WowSoManyCuteOptionsTakeYourPick);
        }

    }
}
