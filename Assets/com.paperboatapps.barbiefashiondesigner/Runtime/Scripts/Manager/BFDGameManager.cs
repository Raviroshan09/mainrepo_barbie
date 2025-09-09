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
        public BFDConstants.Ethnicity testEthnicity;// Turn on testing in BFDGameDataSO to use this
        public BFDConstants.BodyType testBodyType; // Turn on testing in BFDGameDataSO to use this



        void Awake()
        {
#if UNITY_EDITOR

            if (BFDGameDataSO.isTestingMode)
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


            if (BFDConstants.CURRENT_BODY_TYPE == BFDConstants.BodyType.Curvy)
            {
                print("Spawning Curvy Barbie");
                GameObject player = Instantiate(gameDataSO.barbie_Curvy, playerHolder);
                player.transform.localPosition = Vector3.zero;
                player.transform.localScale = Vector3.one;
            }
            else
            {
                print("Spawning Original Barbie");
                GameObject player = Instantiate(gameDataSO.barbie_Original, playerHolder);
                player.transform.localPosition = Vector3.zero;
                player.transform.localScale = Vector3.one;
            }
        }

        void PopupBarbie_IntroDialogue()
        {
            BFDPopupBarbie.Instance.PlayPopupAnimation_WithAudio(VO_Enum.WowSoManyCuteOptionsTakeYourPick, false);
        }



    }
}
