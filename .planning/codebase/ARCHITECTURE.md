# Architecture

**Analysis Date:** 2026-02-13

## Pattern Overview

**Overall:** Hybrid Singleton + VContainer DI

**Key Characteristics:**
- Dual-access pattern: VContainer injection for modern code, singleton fallbacks for legacy/dynamic components
- Event-driven cross-system communication via `BFDGameEvents` static C# events
- ScriptableObject-driven data architecture for wearables, characters, and game configuration
- DontDestroyOnLoad (DDO) singleton managers persist across 7-scene flow
- JSON-based persistence with deferred save for performance

## Layers

**Presentation Layer:**
- Purpose: UI, camera control, visual effects, tutorial overlays
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDUIManager.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCameraScript.cs`
- Contains: UI button components, long-press controllers, panel management, camera zoom coordination
- Depends on: Game Logic Layer (customization state), Infrastructure Layer (events, config)
- Used by: Unity scene hierarchies (prefab instances)

**Game Logic Layer:**
- Purpose: Core gameplay systems, character management, customization, studio photo capture
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCharacter.cs`
- Contains: BFDGameManager, BFDClothingHandler, BFDStudioManager, BFDCharacter, BFDStickersManager
- Depends on: Infrastructure Layer (DI, events, persistence, state), Data Layer (ScriptableObjects)
- Used by: Presentation Layer (UI triggers logic), VContainer scopes (injection)

**Infrastructure Layer:**
- Purpose: DI framework, event bus, persistence, configuration, cross-cutting services
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/`
- Contains: VContainer LifetimeScopes (BFDProjectScope, BFDGamePlayScope, BFDStudioScope, BFDScrapbookScope), BFDGameEvents, BFDJsonPersistence, BFDGameConfig, interfaces (IBFDSoundService, IBFDVOService, IBFDPersistenceService, IBFDVFXService, IBFDTutorialService, IBFDImageService, IBFDClothingHandler, IBFDCharacter, IBFDGameState)
- Depends on: External packages (VContainer, pblib)
- Used by: All layers

**Data Layer:**
- Purpose: ScriptableObject definitions for wearables, characters, game data, patterns, colors
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/`
- Contains: BFDWearableBaseSO (abstract), BFDTop_SO, BFDBottom_SO, BFDJacket_SO, BFDShoes_SO, BFDHat_SO, BFDGlasses_SO, BFDTopPattern_SO, BFDPantsPattern_SO, BFDClothingDataSO, BFDGameDataSO, BFDBarbieProfileSO
- Depends on: BFDConstants (enums), Unity serialization
- Used by: Game Logic Layer (runtime lookups), Editor Tools (pipeline generation)

**Asset Bundle Layer:**
- Purpose: Lazy-loading of wearable textures and theme content from platform-specific bundles
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDAssetBundleLoader.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/ContentDelivery/`
- Contains: Bundle loading logic, texture path resolution, theme/locale bundle management
- Depends on: pblib (PBAssetBundleManager), ContentDelivery package
- Used by: Data Layer (BFDWearableBaseSO.LoadAssetsFromPath())

## Data Flow

**Character Customization Flow:**

1. User taps customization category button (Hat/Glasses/Top/Jacket/Bottom/Shoes) → BFDUIManager.ShowCustomizableUI()
2. BFDGameEvents.RaiseCustomizationOpened(itemEnum) fires → BFDTutorialManager subscribes to show first-time hints
3. BFDClothingHandler.SetItemsInUI() queries BFDClothingDataSO for available wearables, populates UI button pool
4. User selects item → BFDClothingHandler.OnItemClicked() → BFDCharacter.SetTop/SetBottom/SetJacket/SetHat/SetGlasses()
5. BFDCharacter instantiates cloth GameObjects with layered sprites (highlight, shadow, basePattern, baseShape via ClothLayerData)
6. BFDGameEvents.RaiseItemEquipped() fires → audio/VFX systems respond
7. BFDCameraScript zooms to appropriate body part via itemZoom_Dict
8. User closes category → BFDGameEvents.RaiseCustomizationClosed() fires, camera resets

**State Management:**
- BFDConstants holds static inter-scene data (CURRENT_ETHNICITY, CURRENT_BODY_TYPE, currentTheme, currentLocale, isFreeUser)
- BFDGameState (injectable via IBFDGameState) provides facade over BFDConstants for DI-aware code
- BFDCharacter instance persists via DontDestroyOnLoad on parent holder GameObject across GamePlayMain ↔ Studio transitions
- BFDCharacterProvider (VContainer singleton) holds current IBFDCharacter reference, cleared/set by BFDGameManager on scene transitions

**Persistence Flow:**

1. Game sets pref (BFDPlayerPrefManager.SetInt/SetString/SetFloat) → in-memory dict update + `_dirty = true`
2. No disk I/O occurs until flush trigger:
   - BFDProjectScope lifecycle hooks (OnApplicationPause, OnApplicationQuit, OnDestroy)
   - Checkpoint moments (BFDSplashScript.Start batch, tutorial completion, scrapbook deletion, theme icon dismissal)
3. BFDPlayerPrefManager.FlushToDisk() → BFDJsonPersistence.Save() writes `bfd_save.json` to persistentDataPath

## Key Abstractions

**IBFDClothingHandler / IBFDClothingData:**
- Purpose: Decouple customization logic access from BFDClothingHandler singleton
- Examples: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Interfaces/IBFDClothingHandler.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Interfaces/IBFDClothingData.cs`
- Pattern: Dual interface (handler for behavior, data for read-only state)

**IBFDCharacter:**
- Purpose: Abstract character reference for DI injection, prevents MonoBehaviour singleton coupling
- Examples: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Interfaces/IBFDCharacter.cs`
- Pattern: Interface over MonoBehaviour with Unity null check gotcha (must cast: `ch is UnityEngine.Object obj && obj != null`)

**BFDWearableBaseSO (abstract ScriptableObject):**
- Purpose: Base class for all clothing items, defines multi-layer rendering via ClothLayerData[]
- Examples: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/BFDWearableBaseSO.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Cloths/BFDTop_SO.cs`
- Pattern: Template method with virtual LoadAssetsFromPath() for lazy bundle loading

**BFDGameEvents (static event hub):**
- Purpose: Zero-allocation, type-safe pub/sub for audio, VFX, gameplay events
- Examples: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Events/BFDGameEvents.cs`
- Pattern: Static C# events with Raise* helper methods, auto-reset on domain reload

**VContainer LifetimeScopes:**
- Purpose: Hierarchical DI scopes (project-lifetime DDO, scene-lifetime)
- Examples: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDProjectScope.cs` (DDO), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDGamePlayScope.cs` (scene)
- Pattern: BFDProjectScope is DontDestroyOnLoad, scene scopes use `FindObjectOfType<BFDProjectScope>()` for runtime parent resolution

## Entry Points

**Splash Scene (BarbieFashionDesigner.unity):**
- Location: `Assets/Scenes/BarbieFashionDesigner.unity`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSplashScript.cs`
- Triggers: App launch, BFDProjectScope.Awake() initializes DDO services
- Responsibilities: Asset bundle loading (theme/locale/paid), migration from PlayerPrefs to JSON, language/theme setup, batch persistence flush, transition to Ethnicity scene

**GamePlayMain Scene:**
- Location: `Assets/Scenes/GamePlayMain.unity`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs`
- Triggers: After BodyType selection, BFDGamePlayScope.Awake() injects scene managers
- Responsibilities: Character spawning (BFDGameManager.Start() destroys existing, instantiates new from BFDGameDataSO), UI panel initialization, tutorial orchestration, customization loop, random outfit generation, navigation to Studio

**Studio Scene:**
- Location: `Assets/Scenes/Studio.unity`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDStudioManager.cs`
- Triggers: Studio button from GamePlayMain, BFDStudioScope.Awake() injects studio managers
- Responsibilities: Photo capture (RenderTexture → PNG via BFDImageProvider), background switching, sticker overlays, save to scrapbook, return to GamePlayMain

**Ethnicity/BodyType Scenes:**
- Location: `Assets/Scenes/Ethnicity.unity`, `Assets/Scenes/BodyType.unity`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDEthnicitySelection.cs`
- Triggers: Scene load, NO VContainer scope (dual-access fallback only)
- Responsibilities: Set BFDConstants.CURRENT_ETHNICITY / CURRENT_BODY_TYPE, play selection animations, transition to next scene

**Scrapbook Scene:**
- Location: `Assets/Scenes/ScrapBook.unity`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDScrapbook.cs`
- Triggers: Scrapbook button from Home, BFDScrapbookScope.Awake() injects managers
- Responsibilities: Load saved images from persistentDataPath, display gallery, delete images (immediate persistence flush)

## Error Handling

**Strategy:** Defensive null checks with graceful degradation, dual-access fallback for missing DI, Debug.LogWarning for non-critical failures

**Patterns:**
- Dual-access: `_injected != null ? _injected : T.Instance` — if VContainer injection fails, fall back to singleton
- Interface null check: For destroyed MonoBehaviours behind interfaces, cast before null check: `ch is UnityEngine.Object obj && obj != null`
- Missing bundle textures: BFDWearableBaseSO.LoadAssetsFromPath() logs warning, continues with null textures (visual glitch, no crash)
- Config file not found: BFDGameConfig returns default values, logs info message
- Persistence migration: BFDJsonPersistence auto-migrates on first run if PlayerPrefs data exists, sets flag to prevent re-migration

## Cross-Cutting Concerns

**Logging:** Unity Debug.Log/LogWarning/LogError, no structured logging framework

**Validation:** Free/paid content gating via `BFDConstants.isFreeUser` and `BFDItemLockManager.IsItemLocked()`, shows pblib GameInfoPopup for monetization

**Authentication:** Kiddopia User.Instance.IsMember (conditional compilation `#if KIDDOPIA`), sets `BFDGameState.IsFreeUser` at splash

**Dependency Injection:** VContainer 1.17.0 with hierarchical scopes (BFDProjectScope as DDO parent, BFDGamePlayScope/BFDStudioScope/BFDScrapbookScope as scene children)

**Asset Bundle Management:** PBAssetBundleManager (pblib) loads bundles from StreamingAssets, BFDWearableBaseSO lazy-loads textures via stored asset paths

**Localization:** Unity Localization 1.5.4 for UI strings, custom BFDConstants.CustomLocale enum for VO bundle loading

---

*Architecture analysis: 2026-02-13*
