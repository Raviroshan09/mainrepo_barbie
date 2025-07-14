using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace BarbieFashionDesinger
{
    public class BFDBarbieSwitcher : MonoBehaviour
    {
        [SerializedDictionary("Ethnicity", "Barbie SO")]
        [SerializeField] SerializedDictionary<BFDConstants.Ethnicity, BFDBarbieSpritesSO> barbieSO;

        [Header("Sprite Library")]
        public SpriteLibrary[] spriteLibraries;

        [Header("Front Hair")]
        public SpriteRenderer frontHair_sr;
        public SpriteRenderer hairShadow_sr;

        [Header("Face")]
        public SpriteRenderer Nose_sr;
        public SpriteRenderer eyebrow_l_sr;
        public SpriteRenderer eyebrow_r_sr;
        public SpriteRenderer face_sr;
        public SpriteRenderer eyeball_r_sr;
        public SpriteRenderer eyeball_l_sr;
        public SpriteRenderer eyepatch_sr;

        [Header("Body")]
        public SpriteRenderer forearm_r_sr;
        public SpriteRenderer arm_r_sr;
        public SpriteRenderer forearm_l_sr;
        public SpriteRenderer arm_l_sr;
        public SpriteRenderer torso_sr;
        public SpriteRenderer legs_sr;

        [Header("Back Hair")]
        public SpriteRenderer backOfHead_sr;
        public SpriteRenderer hariStraight_sr;



        [Header("Feet")]
        public SpriteRenderer feet_l_sr;
        public SpriteRenderer feet_r_sr;

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                SwitchEthnicity(BFDConstants.Ethnicity.African);
            }
            else if (Input.GetKeyDown(KeyCode.W))
            {
                SwitchEthnicity(BFDConstants.Ethnicity.American);

            }
        }

        void SwitchEthnicity(BFDConstants.Ethnicity ethnicity)
        {
            if (barbieSO.ContainsKey(ethnicity))
            {
                BFDBarbieSpritesSO barbieSprites = barbieSO[ethnicity];

                for (int i = 0; i < spriteLibraries.Length; i++)
                {
                    AssignSpriteLibrary(barbieSprites.m_spriteLibraryAsset, spriteLibraries[i]);

                    //force update
                    // SpriteResolver resolver = spriteLibraries[i].GetComponent<SpriteResolver>();
                    // resolver.SetCategoryAndLabel(resolver.GetCategory(), resolver.GetLabel());
                }

                AssignSprite(barbieSprites.frontHair, frontHair_sr);
                AssignSprite(barbieSprites.hairShadow, hairShadow_sr);

                AssignSprite(barbieSprites.Nose, Nose_sr);
                AssignSprite(barbieSprites.eyebrow_l, eyebrow_l_sr);
                AssignSprite(barbieSprites.eyebrow_r, eyebrow_r_sr);
                AssignSprite(barbieSprites.face, face_sr);
                AssignSprite(barbieSprites.eyeball_r, eyeball_r_sr);
                AssignSprite(barbieSprites.eyeball_l, eyeball_l_sr);
                AssignSprite(barbieSprites.eyepatch, eyepatch_sr);

                AssignSprite(barbieSprites.forearm_r, forearm_r_sr);
                AssignSprite(barbieSprites.arm_r, arm_r_sr);
                AssignSprite(barbieSprites.forearm_l, forearm_l_sr);
                AssignSprite(barbieSprites.arm_l, arm_l_sr);
                AssignSprite(barbieSprites.torso, torso_sr);
                AssignSprite(barbieSprites.legs, legs_sr);

                AssignSprite(barbieSprites.backOfHead, backOfHead_sr);
                AssignSprite(barbieSprites.hariStraight, hariStraight_sr);



                AssignSprite(barbieSprites.feet, feet_l_sr);
                AssignSprite(barbieSprites.feet, feet_r_sr);
            }
        }


        public void AssignSprite(Sprite sprite, SpriteRenderer spriteRenderer)
        {
            if (sprite == null)
            {
                spriteRenderer.gameObject.SetActive(false);
            }
            else
            {
                spriteRenderer.gameObject.SetActive(true);
                spriteRenderer.sprite = sprite;
            }
        }

        public void AssignSpriteLibrary(SpriteLibraryAsset spriteLibraryAsset, SpriteLibrary spriteLibrary)
        {
            if (spriteLibraryAsset == null)
            {
                spriteLibrary.gameObject.SetActive(false);
            }
            else
            {
                spriteLibrary.gameObject.SetActive(true);
                spriteLibrary.spriteLibraryAsset = spriteLibraryAsset;
            }
        }

    }
}
