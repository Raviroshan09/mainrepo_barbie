using UnityEngine;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Injectable interface for the character system.
    /// Replaces direct BFDCharacter.Instance access.
    ///
    /// Consumers inject BFDCharacterProvider which holds the current IBFDCharacter.
    /// The provider is registered in ProjectScope (survives scene transitions);
    /// the actual character is set after dynamic prefab instantiation in BFDGameManager.
    /// </summary>
    public interface IBFDCharacter
    {
        // Clothing operations
        void WearCloths(BFDConstants.CustomizableItemsEnum itemEnum, ScriptableObject itemSO);
        void RemoveCloths(BFDConstants.CustomizableItemsEnum itemEnum);
        void WearPattern(BFDConstants.CustomizableItemsEnum itemEnum, ScriptableObject itemSO);
        void RemovePattern(BFDConstants.CustomizableItemsEnum itemEnum);
        Vector2 GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum itemEnum);

        // Character component access
        BFDCharacterBody GetCharacterBody();
        BFDBarbieAnimation GetBFDBarbieAnimation();
        BFDBarbieAppearance GetBFDBarbieAppearance();
        void PauseCharacterAnimation(bool pause);

        // Item state
        void SetNewItemEquippedFalse();
        bool IsNewItemEquipped(BFDConstants.CustomizableItemsEnum itemEnum);
        bool IsLongFrock { get; }

        // Lifecycle
        void DestroyCharacter();
    }
}
