using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AYellowpaper.SerializedCollections;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BarbieFashionDesinger
{
    public class SO_Filler : MonoBehaviour
    {
        public BFDTop_SO topSO;
        public BFDBottom_SO bottomSO;
        public BFDJacket_SO jacketSO;

        [Space]
        [SerializedDictionary("BodyLayerEnum", "Gameobject")]
        public SerializedDictionary<BFDConstants.BodyLayerType, GameObject> bodyLayerGameObjects;


#if UNITY_EDITOR

        [ContextMenu("Setup SO")]
        public void SetupSO()
        {
            int childCount = transform.childCount;

            ClearSO();

            for (int i = 0; i < childCount; i++)
            {
                GameObject child = transform.GetChild(i).gameObject;
                if (!child.activeInHierarchy) continue;

                Material childMaterial = child.GetComponent<SpriteRenderer>().sharedMaterial;

                string childName = child.name;
                int sortingLayerValue = child.GetComponent<SpriteRenderer>().sortingOrder;

                BFDBodyPartInfo bodyPartInfo = child.GetComponent<BFDBodyPartInfo>();
                BFDConstants.BodyLayerType layerType = bodyPartInfo.bodyLayerType;

                //Highlight
                Texture highlightTex = childMaterial.GetTexture("_Highlight");
                Color highlightColor = childMaterial.GetColor("_HighlightColor");
                Vector4 highlightST = childMaterial.GetVector("_Highlight_ST");
                Vector2 highlightTiling = new Vector2(highlightST.x, highlightST.y);
                Vector2 highlightOffset = new Vector2(highlightST.z, highlightST.w);

                //Shadow
                Texture shadowTex = childMaterial.GetTexture("_ShadowTex");
                Color shadowColor = childMaterial.GetColor("_ShadowColor");
                Vector4 shadowST = childMaterial.GetVector("_ShadowTex_ST");
                Vector2 shadowTiling = new Vector2(shadowST.x, shadowST.y);
                Vector2 shadowOffset = new Vector2(shadowST.z, shadowST.w);

                //Base Pattern
                Texture basePatternTex = childMaterial.GetTexture("_BasePattern");
                Color basePatternColor = childMaterial.GetColor("_BasePatternColor");
                Vector4 basePatternST = childMaterial.GetVector("_BasePatternTex_ST");
                Vector2 basePatternTiling = new Vector2(basePatternST.x, basePatternST.y);
                Vector2 basePatternOffset = new Vector2(basePatternST.z, basePatternST.w);

                //Base Shape
                Texture baseShapeTex = childMaterial.GetTexture("_BaseTex");
                Color baseShapeColor = childMaterial.GetColor("_BaseColor");
                Vector4 baseShapeST = childMaterial.GetVector("_BaseTex_ST");
                Vector2 baseShapeTiling = new Vector2(baseShapeST.x, baseShapeST.y);
                Vector2 baseShapeOffset = new Vector2(baseShapeST.z, baseShapeST.w);




                //Add it in the topData. <<-----------
                ClothLayerData layerData = new ClothLayerData();
                layerData.layerName = childName;
                layerData.layerType = layerType;


                //Highlight
                if (highlightTex != null)
                {
                    layerData.highlightTexture = highlightTex;
                    layerData.highlightColor = highlightColor;
                    layerData.highlightTiling = highlightTiling;
                    layerData.highlightOffset = highlightOffset;
                }

                //Shadow
                if (shadowTex != null)
                {
                    layerData.shadowTexture = shadowTex;
                    layerData.shadowColor = shadowColor;
                    layerData.shadowTiling = shadowTiling;
                    layerData.shadowOffset = shadowOffset;
                }

                //Base Pattern
                if (basePatternTex != null)
                {
                    layerData.basePatternTexture = basePatternTex;
                    layerData.basePatternColor = basePatternColor;
                    layerData.basePatternTiling = basePatternTiling;
                    layerData.basePatternOffset = basePatternOffset;
                }

                //Base Shape
                if (baseShapeTex != null)
                {
                    layerData.baseShapeTexture = baseShapeTex;
                    layerData.baseShapeColor = baseShapeColor;
                    layerData.baseShapeTiling = baseShapeTiling;
                    layerData.baseShapeOffset = baseShapeOffset;
                }

                //Additional check: if bottom then check for Bottom
                if (layerType == BFDConstants.BodyLayerType.pants && bottomSO != null)
                {
                    bottomSO.isPants = true;
                    bottomSO.isFrock = false;

                }
                else if (layerType == BFDConstants.BodyLayerType.frock && bottomSO != null)
                {
                    bottomSO.isFrock = true;
                    bottomSO.isPants = false;
                }

                //Add the layerData to the respective SO
                if (topSO != null)
                {
                    topSO.clothData.Add(layerData);
                }
                else if (bottomSO != null)
                {
                    bottomSO.clothData.Add(layerData);
                }
                else if (jacketSO != null)
                {
                    jacketSO.clothData.Add(layerData);
                }
            }

            // if (jacketSO != null)//Additional setup for jacketSO
            // {
            //     //Arm R
            //     if (jacketSO.clothData[0].baseShapeTexture != null)
            //         jacketSO.haveArm_R = true;
            //     else
            //         jacketSO.haveArm_R = false;

            //     //Forearm R
            //     if (jacketSO.clothData[1].baseShapeTexture != null)
            //         jacketSO.haveForearm_R = true;
            //     else
            //         jacketSO.haveForearm_R = false;

            //     //Arm L
            //     if (jacketSO.clothData[2].baseShapeTexture != null)
            //         jacketSO.haveArm_L = true;
            //     else
            //         jacketSO.haveArm_L = false;

            //     //Forearm L
            //     if (jacketSO.clothData[3].baseShapeTexture != null)
            //         jacketSO.haveForearm_L = true;
            //     else
            //         jacketSO.haveForearm_L = false;

            //     //Torso
            //     if (jacketSO.clothData[4].baseShapeTexture != null)
            //         jacketSO.haveTorso = true;
            //     else
            //         jacketSO.haveTorso = false;

            // }


            //Final saving
            if (topSO != null) SaveScriptableObject(topSO);
            else if (bottomSO != null) SaveScriptableObject(bottomSO);
            else if (jacketSO != null) SaveScriptableObject(jacketSO);

        }

        [HideInInspector] public GameObject testCloth;
        [ContextMenu("Spawn Dress")]
        public void SpawnDress()
        {
            BFDCharacter bFDCharacter = transform.parent.GetComponent<BFDCharacter>();

            if (topSO != null)
            {
                // Spawn dress using topSO
                bFDCharacter.Setup_Cloth(ref testCloth, this.gameObject.transform, topSO.clothData);
            }
            else if (bottomSO != null)
            {
                // Spawn dress using bottomSO
                bFDCharacter.Setup_Cloth(ref testCloth, this.gameObject.transform, bottomSO.clothData);
            }
            else if (jacketSO != null)
            {
                // Spawn dress using jacketSO
                bFDCharacter.Setup_Cloth(ref testCloth, this.gameObject.transform, jacketSO.clothData);
            }
        }



        public void SaveScriptableObject(ScriptableObject so)
        {
#if UNITY_EDITOR
            EditorUtility.SetDirty(so); // Mark as changed
            AssetDatabase.SaveAssets(); // Write to disk
            AssetDatabase.Refresh();    // Refresh project
#endif
        }

        void ClearSO()
        {
            if (topSO != null)
            {
                topSO.clothData.Clear();
            }
            else if (bottomSO != null)
            {
                bottomSO.clothData.Clear();
            }
            else if (jacketSO != null)
            {
                jacketSO.clothData.Clear();
            }
        }
#endif



    }
}

