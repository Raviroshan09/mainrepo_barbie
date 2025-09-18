using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace BarbieFashionDesigner
{
    public class BFDBarbieAppearance : MonoBehaviour
    {
        public bool switchEthnicity_Global = true;
        public bool switchEthnicity_Local = false;

        public BFDGameDataSO gameDataSO;

        [Space]
        public BFDConstants.Ethnicity ethnicity;
        public BFDConstants.BodyType bodyType;


        [Header("Body")]
        public SpriteRenderer forearm_r_sr;
        public SpriteRenderer arm_r_sr;
        public SpriteRenderer forearm_l_sr;
        public SpriteRenderer arm_l_sr;
        public SpriteRenderer torso_sr;
        public SpriteRenderer legs_sr;

        [Space]
        public SpriteRenderer feet_l_sr;
        public SpriteRenderer feet_r_sr;

        [Space]
        public GameObject mFace;

        [Header("Sprite Library")]
        public SpriteLibrary[] spriteLibraries;


        [Header("Default Dress")]
        [SerializeField] private GameObject defaultTop;
        [SerializeField] private GameObject defaultBottom;
        [SerializeField] private GameObject defaultShoeL, defaultShoeR;
        [SerializeField] private GameObject shadow;

        void Awake()
        {
            if (switchEthnicity_Global)
            {
                SwitchEthnicity(BFDConstants.CURRENT_ETHNICITY);//Need to do in awake or else glasses and hats will not work, as they will move inside of it and then it will be deleted
            }
            else if (switchEthnicity_Local)
            {
                SwitchEthnicity(ethnicity);
            }
        }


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
            else if (Input.GetKeyDown(KeyCode.E))
            {
                SwitchEthnicity(BFDConstants.Ethnicity.Asian);
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                SwitchEthnicity(BFDConstants.Ethnicity.Indian);
            }
        }



        public void SwitchEthnicity(BFDConstants.Ethnicity ethnicity)
        {
            BFDBarbieProfileSO barbieSprites = gameDataSO.GetCharacter(ethnicity, bodyType);

            for (int i = 0; i < spriteLibraries.Length; i++)
            {
                AssignSpriteLibrary(barbieSprites.m_spriteLibraryAsset, spriteLibraries[i]);

                //force update
                // SpriteResolver resolver = spriteLibraries[i].GetComponent<SpriteResolver>();
                // resolver.SetCategoryAndLabel(resolver.GetCategory(), resolver.GetLabel());
            }

            AssignTexture(barbieSprites.forearm_r, forearm_r_sr);
            AssignTexture(barbieSprites.arm_r, arm_r_sr);
            AssignTexture(barbieSprites.forearm_l, forearm_l_sr);
            AssignTexture(barbieSprites.arm_l, arm_l_sr);
            AssignTexture(barbieSprites.torso, torso_sr);
            AssignTexture(barbieSprites.legs, legs_sr);

            AssignSprite(barbieSprites.feet, feet_l_sr);
            AssignSprite(barbieSprites.feet, feet_r_sr);

            AssignFace(barbieSprites.facePrefab);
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

        public void AssignTexture(Texture texture, SpriteRenderer spriteRenderer)
        {
            if (texture == null)
            {
                Material mat = spriteRenderer.material;

                mat.SetTexture("_OverlayTex", null);
                mat.SetFloat("_BaseOpacity", 1);
            }
            else
            {
                // Assuming the texture is used as a sprite
                Material mat = spriteRenderer.material;

                mat.SetTexture("_OverlayTex", texture);
                mat.SetFloat("_BaseOpacity", 0);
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

        public void AssignFace(GameObject facePrefab)
        {
            if (facePrefab == null)
            {
                Debug.LogError("Face prefab is null. Please assign a valid face prefab.");
            }
            else
            {
                GameObject newFace = Instantiate(facePrefab, mFace.transform.parent);
                newFace.transform.localRotation = Quaternion.Euler(0, 0, -90);
                newFace.name = "FaceHolder";


                Destroy(mFace);
                mFace = newFace;
                Invoke(nameof(RebindAnimator), 0.001f);

            }
        }
        void RebindAnimator()
        {
            Animator anim = transform.GetChild(0).GetComponent<Animator>();
            anim.Rebind();       // Forces re-evaluation of binding
            //anim.Update(0f);
        }

        public void Alter_AfricanHairBun(bool isActive)
        {
            BFDBarbieFace barbieFace = mFace.GetComponent<BFDBarbieFace>();
            barbieFace.Alter_AfricanHairBun(isActive);
        }

        public void Set_FeetsVisibility(bool isActive)
        {
            feet_l_sr.gameObject.SetActive(isActive);
            feet_r_sr.gameObject.SetActive(isActive);
        }

        public void AlterDefaultTop(bool status)
        {
            defaultTop.SetActive(status);
        }
        public void AlterDefaultBottom(bool status)
        {
            defaultBottom.SetActive(status);
        }
        public void AlterDefaultShoe(bool status)
        {
            defaultShoeL.SetActive(status);
            defaultShoeR.SetActive(status);
        }
        public void SetShadowOpcity(float opacity)
        {
            SpriteRenderer sr = shadow.GetComponent<SpriteRenderer>();
            Color color = sr.color;
            color.a = opacity;
            sr.color = color;
        }
    }

}

