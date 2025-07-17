using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "BFDGameData", menuName = "Barbie Fashion Desinger/Game Data")]
    public class BFDGameDataSO : ScriptableObject
    {

        [System.Serializable]
        public class CharacterClass
        {
            public BFDConstants.Ethnicity ethnicity;
            public SerializedDictionary<BFDConstants.BodyType, BFDCharacterSO> barbieSO;

        }
        [Header("Characters")]
        public List<CharacterClass> allCharacters = new List<CharacterClass>();



        /// <summary>
        /// Get perticular character SO based on ethnicity and body type
        /// </summary>
        public BFDCharacterSO GetCharacter(BFDConstants.Ethnicity ethnicity, BFDConstants.BodyType bodyType)
        {
            foreach (CharacterClass character in allCharacters)
            {
                if (character.ethnicity == ethnicity)
                {
                    if (character.barbieSO.ContainsKey(bodyType))
                    {
                        return character.barbieSO[bodyType];
                    }
                }
            }
            return null;
        }



    }
}
