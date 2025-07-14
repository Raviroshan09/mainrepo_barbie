using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace BarbieFashionDesinger
{
    [CreateAssetMenu(fileName = "BFDBarbieSprites", menuName = "Barbie Fashion Desinger/Barbie Sprites Collection")]
    public class BFDBarbieSpritesSO : ScriptableObject
    {
        public BFDConstants.Ethnicity ethnicity;
        public BFDConstants.BodyType bodyType;

        [Header("Sprite Libarary")]
        public SpriteLibraryAsset m_spriteLibraryAsset;

        [Header("Front Hair")]
        public Sprite frontHair;
        public Sprite hairShadow;

        [Header("Face")]
        public Sprite Nose;
        public Sprite eyebrow_l;
        public Sprite eyebrow_r;
        public Sprite face;
        public Sprite eyeball_r;
        public Sprite eyeball_l;
        public Sprite eyepatch;

        [Header("Body")]
        public Sprite forearm_r;
        public Sprite arm_r;
        public Sprite forearm_l;
        public Sprite arm_l;
        public Sprite torso;
        public Sprite legs;

        [Header("Back Hair")]
        public Sprite backOfHead;
        public Sprite hariStraight;


        [Header("Feet")]
        public Sprite feet;



    }
}
