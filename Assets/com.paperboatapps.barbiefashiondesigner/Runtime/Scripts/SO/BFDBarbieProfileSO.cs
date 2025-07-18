using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "BFDCharacterProfile", menuName = "Barbie Fashion Desinger/Character Profile")]
    public class BFDBarbieProfileSO : ScriptableObject
    {
        public BFDConstants.Ethnicity ethnicity;
        public BFDConstants.BodyType bodyType;

        [Header("Sprite Libarary")]
        public SpriteLibraryAsset m_spriteLibraryAsset;


        [Header("Body")]
        public Texture arm_l;
        public Texture arm_r;
        public Texture forearm_l;
        public Texture forearm_r;
        public Texture legs;
        public Texture torso;

        [Header("Feet")]
        public Sprite feet;

        [Header("Face")]
        public GameObject facePrefab;






    }
}
