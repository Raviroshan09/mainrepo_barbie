using System;
using UnityEngine;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Central event hub for decoupled communication between systems.
    /// Uses C# events (not UnityEvents) for zero-allocation, type-safe pub/sub.
    ///
    /// Usage pattern:
    ///   Publisher:  BFDGameEvents.RaiseSFX(clip);
    ///   Subscriber: BFDGameEvents.OnSFXRequested += HandleSFX;  (in Awake/OnEnable)
    ///               BFDGameEvents.OnSFXRequested -= HandleSFX;  (in OnDestroy/OnDisable)
    /// </summary>
    public static class BFDGameEvents
    {
        // ──────────────────────────────────────────────
        // Audio Events (Phase 2)
        // ──────────────────────────────────────────────

        /// <summary>Fired when any system needs a one-shot SFX played.</summary>
        public static event Action<AudioClip> OnSFXRequested;
        public static void RaiseSFX(AudioClip clip) => OnSFXRequested?.Invoke(clip);

        /// <summary>Fired when any system needs a voice-over played.</summary>
        public static event Action<VO_Enum, int> OnVORequested;
        public static void RaiseVO(VO_Enum voType, int index = -1) => OnVORequested?.Invoke(voType, index);

        /// <summary>Fired when random encouragement VO should play (non-frequent).</summary>
        public static event Action OnEncouragementVORequested;
        public static void RaiseEncouragementVO() => OnEncouragementVORequested?.Invoke();

        /// <summary>Fired when random encouragement VO should play (always).</summary>
        public static event Action OnEncouragementVOAlwaysRequested;
        public static void RaiseEncouragementVOAlways() => OnEncouragementVOAlwaysRequested?.Invoke();

        // ──────────────────────────────────────────────
        // VFX Events (Phase 4)
        // ──────────────────────────────────────────────

        /// <summary>Fired when random outfit change effect should play.</summary>
        public static event Action OnRandomOutfitVFXRequested;
        public static void RaiseRandomOutfitVFX() => OnRandomOutfitVFXRequested?.Invoke();

        /// <summary>Fired when object poof/remove effect should play.</summary>
        public static event Action<Vector3, BFDConstants.CustomizableItemsEnum> OnObjectPoofVFXRequested;
        public static void RaiseObjectPoofVFX(Vector3 position, BFDConstants.CustomizableItemsEnum item)
            => OnObjectPoofVFXRequested?.Invoke(position, item);

        /// <summary>Fired when customization complete star effect should play.</summary>
        public static event Action<Vector3, BFDConstants.CustomizableItemsEnum> OnCustomizationCompleteVFXRequested;
        public static void RaiseCustomizationCompleteVFX(Vector3 position, BFDConstants.CustomizableItemsEnum item)
            => OnCustomizationCompleteVFXRequested?.Invoke(position, item);

        // ──────────────────────────────────────────────
        // Gameplay Events (Phase 4)
        // ──────────────────────────────────────────────

        /// <summary>Fired when a customization category panel is opened.</summary>
        public static event Action<BFDConstants.CustomizableItemsEnum> OnCustomizationOpened;
        public static void RaiseCustomizationOpened(BFDConstants.CustomizableItemsEnum item)
            => OnCustomizationOpened?.Invoke(item);

        /// <summary>Fired when a customization category panel is closed.</summary>
        public static event Action<BFDConstants.CustomizableItemsEnum> OnCustomizationClosed;
        public static void RaiseCustomizationClosed(BFDConstants.CustomizableItemsEnum item)
            => OnCustomizationClosed?.Invoke(item);

        /// <summary>Fired when the studio scene is entered.</summary>
        public static event Action OnStudioEntered;
        public static void RaiseStudioEntered() => OnStudioEntered?.Invoke();

        /// <summary>Fired when random outfit button is used.</summary>
        public static event Action OnRandomOutfitUsed;
        public static void RaiseRandomOutfitUsed() => OnRandomOutfitUsed?.Invoke();

        /// <summary>Fired when an item is equipped on the character.</summary>
        public static event Action<BFDConstants.CustomizableItemsEnum, ScriptableObject> OnItemEquipped;
        public static void RaiseItemEquipped(BFDConstants.CustomizableItemsEnum item, ScriptableObject so)
            => OnItemEquipped?.Invoke(item, so);

        /// <summary>Fired when an item is removed from the character.</summary>
        public static event Action<BFDConstants.CustomizableItemsEnum> OnItemRemoved;
        public static void RaiseItemRemoved(BFDConstants.CustomizableItemsEnum item)
            => OnItemRemoved?.Invoke(item);

        // ──────────────────────────────────────────────
        // Cleanup
        // ──────────────────────────────────────────────

        /// <summary>
        /// Resets all static events to null. Called automatically on domain reload
        /// via [RuntimeInitializeOnLoadMethod] to prevent stale subscriptions
        /// when "Enter Play Mode Settings" has domain reload disabled.
        /// </summary>
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetAll()
        {
            OnSFXRequested = null;
            OnVORequested = null;
            OnEncouragementVORequested = null;
            OnEncouragementVOAlwaysRequested = null;
            OnRandomOutfitVFXRequested = null;
            OnObjectPoofVFXRequested = null;
            OnCustomizationCompleteVFXRequested = null;
            OnCustomizationOpened = null;
            OnCustomizationClosed = null;
            OnStudioEntered = null;
            OnRandomOutfitUsed = null;
            OnItemEquipped = null;
            OnItemRemoved = null;
        }
    }
}
