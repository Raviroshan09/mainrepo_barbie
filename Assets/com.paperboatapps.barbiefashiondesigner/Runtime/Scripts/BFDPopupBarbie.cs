using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using Spine.Unity;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public class BFDPopupBarbie : MonoBehaviour
    {
        public static BFDPopupBarbie Instance { get; private set; }

        public SkeletonGraphic skeleton;

        [Space]
        [SerializedDictionary("Enum", "Anim Name")]
        public SerializedDictionary<VO_Enum, string> animEnumDict;


        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        #region Main functions 

        public void PlayAnimation_VO_Enum(VO_Enum voEnum, bool loop)
        {
            if (skeleton != null)
            {
                if (animEnumDict.ContainsKey(voEnum))
                {
                    string animClipName = animEnumDict[voEnum];
                    skeleton.AnimationState.SetAnimation(0, animClipName, loop);
                }
            }
        }


        public void PlayAnimation_String(string animName, bool loop)
        {
            if (skeleton != null)
            {
                skeleton.AnimationState.SetAnimation(0, animName, loop);
            }
        }

        #endregion


        #region  Game calls 

        VO_Enum[] voEnums = { VO_Enum.SoPretty, VO_Enum.Nice, VO_Enum.Amazing };
        int lastVoEnum = -1;

        public void PopupBarbie_CustomizationScreenClosed(BFDConstants.CustomizableItemsEnum itemsEnum)//item not needed but still, for future use...
        {
            List<int> possibleIndexes = new List<int>();
            possibleIndexes.Clear();
            for (int i = 0; i < voEnums.Length; i++)
            {
                if (i != lastVoEnum)
                {
                    possibleIndexes.Add(i);
                }
            }

            int randomIndex = Random.Range(0, possibleIndexes.Count);
            lastVoEnum = possibleIndexes[randomIndex];

            PlayAnimation_VO_Enum(voEnums[lastVoEnum], false);
            BFDVOManager.instance.Play_VoiceOver(voEnums[lastVoEnum]);
        }

        #endregion
    }
}
