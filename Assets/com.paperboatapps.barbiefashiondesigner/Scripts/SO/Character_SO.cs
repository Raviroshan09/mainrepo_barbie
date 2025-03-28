using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "CharacterSO", menuName = "Barbie Fashion Desinger/New Character")]
    public class Character_SO : ScriptableObject
    {

        [SerializeField] private string characterName;

    }
}
