using UnityEngine;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Abstraction for visual effects (particle systems).
    /// Implemented by BFDGameManager (which owns the particle references).
    /// Consumers will raise events or call this interface instead of
    /// BFDGameManager.Instance.Play_XXXEffect() directly.
    /// </summary>
    public interface IBFDVFXService
    {
        void PlayRandomOutfitChangeEffect();
        void PlayObjectPoofEffect(Vector3 position, BFDConstants.CustomizableItemsEnum item);
        void PlayCustomizationCompleteEffect(Vector3 position, BFDConstants.CustomizableItemsEnum item);
    }
}
