namespace BarbieFashionDesigner
{
    /// <summary>
    /// Abstraction for the clothing/customization system.
    /// Implemented by BFDClothingHandler (keeps singleton Instance pattern).
    ///
    /// This is the primary interface for AI agents adding new clothing types
    /// or customization modules. Consumers should depend on this interface
    /// rather than BFDClothingHandler.Instance directly.
    ///
    /// NOTE: BFDClothingHandler.clothingDataSO access is NOT on this interface
    /// because it's a deeply coupled ScriptableObject reference used for
    /// sprite lookups, offset dictionaries, and theme data. Consumers needing
    /// clothingDataSO should access it via BFDClothingHandler.Instance until
    /// a proper data access layer is created (see FW-1 in plan).
    /// </summary>
    public interface IBFDClothingHandler
    {
        bool IsCustomizing { get; }
        BFDConstants.CustomizableItemsEnum CurrentItemEnum { get; }

        void Customize_ItemFn(BFDConstants.CustomizableItemsEnum itemsEnum);
        void BackToCategory();
        void Customize_NextItem();
        void SelectPattern(int index);
        void RemovePattern();
        void SelectCloth(int index);
        void RemoveCloth();
        void WearRandomCloths();
        void WearRandomCloth_Individual();
        void CustomizationScreenOpened();
        void CustomizationScreenClosed(BFDConstants.CustomizableItemsEnum itemsEnum);
    }
}
