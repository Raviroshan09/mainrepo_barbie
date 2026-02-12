using UnityEngine;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Read-only data access interface for clothing ScriptableObject data.
    /// Breaks the circular dependency between BFDCharacter and BFDClothingHandler:
    ///   BFDCharacter depends on IBFDClothingData (read-only data from clothingDataSO)
    ///   BFDClothingHandler depends on BFDCharacterProvider (character operations)
    ///
    /// Implemented by BFDClothingHandler which wraps its clothingDataSO field.
    /// Registered in BFDGamePlayScope alongside IBFDClothingHandler.
    /// </summary>
    public interface IBFDClothingData
    {
        Vector2 GetLayerOffset(BFDConstants.BodyLayerType layerType, BFDConstants.CustomizableItemsEnum itemType, BFDConstants.BodyType bodyType);
        Vector2 GetLayerOffsetRuntimePattern(BFDConstants.BodyLayerType layerType);
        Vector2 GetReferenceDimension(BFDConstants.BodyType bodyType);
        (Texture mask, Vector2 offset) GetTopMaskAndOffset();
        BFDWearableBaseSO[] GetItems(int themeIndex, BFDConstants.CustomizableItemsEnum itemType);
    }
}
