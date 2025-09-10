using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "BFDGameData", menuName = "Barbie Fashion Designer/Game Data")]
    public class BFDGameDataSO : ScriptableObject
    {
        public static bool isTestingMode = false;

        [System.Serializable]
        public class CharacterClass
        {
            public BFDConstants.Ethnicity ethnicity;
            public SerializedDictionary<BFDConstants.BodyType, BFDBarbieProfileSO> barbieSO;

        }
        [Header("Character Profiles")]
        public List<CharacterClass> barbieProfiles = new List<CharacterClass>();

        [Header("Character Prefab")]
        public GameObject barbie_Original;
        public GameObject barbie_Curvy;



        /// <summary>
        /// Get perticular character SO based on ethnicity and body type
        /// </summary>
        public BFDBarbieProfileSO GetCharacter(BFDConstants.Ethnicity ethnicity, BFDConstants.BodyType bodyType)
        {
            foreach (CharacterClass bProfile in barbieProfiles)
            {
                if (bProfile.ethnicity == ethnicity)
                {
                    if (bProfile.barbieSO.ContainsKey(bodyType))
                    {
                        return bProfile.barbieSO[bodyType];
                    }
                }
            }
            return null;
        }
    }
}
