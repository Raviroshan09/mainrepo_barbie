using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "CharacterSO", menuName = "Barbie Fashion Desinger/New Character")]
    public class CharacterSO : ScriptableObject
    {
        /// <summary>
        ///  1. Name of the character
        ///  2. Name should be unique
        ///  3. Same name will be used to load the character from Resources folder
        /// </summary>
        [SerializeField] private string characterName;

    }
}
