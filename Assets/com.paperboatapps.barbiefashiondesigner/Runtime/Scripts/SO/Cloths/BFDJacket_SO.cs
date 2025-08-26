using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Jackets", menuName = "Barbie Fashion Desinger/Clothing/Jackets")]
    public class BFDJacket_SO : BFDWearableBaseSO
    {
        public SerializedDictionary<BFDConstants.BodyType, List<ClothLayerData>> clothData_Dict = new SerializedDictionary<BFDConstants.BodyType, List<ClothLayerData>>();

        [SerializeField] private bool isTopMaskRequired = true;


        public List<ClothLayerData> GetClothData(BFDConstants.BodyType bodyType)
        {
            if (clothData_Dict.TryGetValue(bodyType, out List<ClothLayerData> specificClothData))
            {
                return specificClothData;
            }
            return clothData_Dict[BFDConstants.BodyType.Original]; // Return default data if specific body type not found

        }

        public void AddClothsData(ClothLayerData layerData, BFDConstants.BodyType bodyType)
        {
            if (!clothData_Dict.ContainsKey(bodyType))
            {
                clothData_Dict[bodyType] = new List<ClothLayerData>();
            }
            clothData_Dict[bodyType].Add(layerData);
        }

        public void ClearClothsData(BFDConstants.BodyType bodyType)
        {
            if (clothData_Dict.ContainsKey(bodyType))
            {
                clothData_Dict[bodyType].Clear();
            }
        }

        public bool IsTopMaskRequired()
        {
            return isTopMaskRequired;
        }

    }
}
