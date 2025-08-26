using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using AYellowpaper.SerializedCollections;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Top", menuName = "Barbie Fashion Desinger/Clothing/Top")]
    public class BFDTop_SO : BFDWearableBaseSO
    {
        public SerializedDictionary<BFDConstants.BodyType, List<ClothLayerData>> clothData_Dict = new SerializedDictionary<BFDConstants.BodyType, List<ClothLayerData>>();

        [Space]
        /// <summary>
        /// Does this top require a mask for the Arm Pits to hide the skin beneath during animation
        /// Only open dress will not need it, like top 13
        /// </summary>
        [SerializeField] private bool isBodyMaskRequired = true;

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

        public bool IsBodyMaskRequired()
        {
            return isBodyMaskRequired;
        }
    }
}
