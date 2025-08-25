using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;


namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Pants", menuName = "Barbie Fashion Desinger/Clothing/Pants")]
    public class BFDBottom_SO : BFDWearableBaseSO
    {
        public SerializedDictionary<BFDConstants.BodyType, List<ClothLayerData>> clothData_Dict = new SerializedDictionary<BFDConstants.BodyType, List<ClothLayerData>>();


        public bool isPants = true;
        public bool isFrock = false;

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

    }
}
