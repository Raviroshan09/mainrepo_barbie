> **HISTORICAL SNAPSHOT (pre-refactoring)**
> This document describes the architecture before the AI-ready refactoring (Phases 0-6).
> For current architecture after VContainer migration, see:
> - `ARCHITECTURE_REFACTORING_PLAN.md` (what was changed)
> - `CLAUDE.md` (current state)
> - `.planning/ROADMAP.md` (phase execution history)

# Architecture

**Analysis Date:** 2026-02-06

## Pattern Overview

**Overall:** Singleton Manager Pattern with Data-Driven ScriptableObject System

**Key Characteristics:**
- All core systems use singleton instances with `DontDestroyOnLoad` persistence across scenes
- Data hierarchy driven by ScriptableObjects (SOs) for wearable items, game data, and configuration
- Asset bundles for lazy-loaded content delivery (textures, themes, voice-overs)
- Multi-layer rendering system for clothing customization with base, shadow, highlight, and pattern layers
- Scene-based flow with managers coordinating cross-scene state

## Layers

**Managers Layer:**
- Purpose: System orchestration and lifecycle management
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/`
- Contains: Singleton managers (BFDGameManager, BFDUIManager, BFDCharacter, BFDClothingHandler, BFDStudioManager, BFDStickersManager, BFDSoundManager, BFDVOManager, BFDImageProvider, BFDItemLockManager)
- Depends on: ScriptableObjects, pblib framework, Unity core systems
- Used by: Scene controllers, UI components, character rendering logic

**ScriptableObject Data Layer:**
- Purpose: Define game data, clothing definitions, game configuration
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/`
- Contains: BFDWearableBaseSO hierarchy, BFDGameDataSO, BFDClothingDataSO, BFDBarbieProfileSO, color database
- Depends on: Unity ScriptableObject system, AYellowpaper.SerializedCollections
- Used by: Managers, character appearance systems

**UI Layer:**
- Purpose: UI interaction, button pooling, long-press handling
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/`
- Contains: BFDUIButton, BFDUILongPressController, BFDUILongPressItem, button prefab pool management
- Depends on: Managers layer, UI framework
- Used by: Scene UI canvases, customization panels

**Character & Rendering Layer:**
- Purpose: Character appearance, sprite rendering, multi-layer clothing application
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/` (distributed)
- Contains: BFDCharacter (main character state), BFDBarbieAppearance (sprite rendering), BFDCharacterBody (body prefab handler), BFDCloth (individual item rendering)
- Depends on: SO layer, pblib sprite animation
- Used by: Customization system, studio system

**Scene Controllers:**
- Purpose: Scene-specific initialization and flow
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/` (root level)
- Contains: Home, BFDEthnicitySelection, BFDCharacterSelection, BFDSplashScript, BFDAssetBundleLoader, BFDScrapbook, BFDStudioManager
- Depends on: All layers
- Used by: Unity scene system, pblib scene manager

**Utilities & Others:**
- Purpose: Helper functions, specialized rendering, animation followers
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Others/`
- Contains: BFDFrockFollower, SO_Filler, StretchSpriteToScreenWidth
- Depends on: Character and rendering layer
- Used by: Character and rendering systems

## Data Flow

**Character Customization Flow:**

1. User selects Ethnicity → BFDEthnicitySelection stores choice in BFDConstants.CURRENT_ETHNICITY
2. User selects Body Type → BFDCharacterSelection stores in BFDConstants.CURRENT_BODY_TYPE
3. BFDGameManager.Awake() checks testing flags and initializes with selected ethnicity/body type
4. BFDCharacter.Instantiate() queries BFDGameDataSO.GetCharacter(ethnicity, bodyType) to fetch BFDBarbieProfileSO
5. Character prefab spawned (barbie_Original or barbie_Curvy based on body type)
6. BFDCharacterBody attaches sprite renderers per clothing slot (hat, glasses, shoes, tops, bottoms, jackets)
7. BFDClothingHandler manages item selection UI and zoom coordination
8. On item selection: BFDClothingHandler queries BFDClothingDataSO for themed wearable SO array
9. Selected wearable SO provides ClothLayerData[] for multi-layer rendering (base shape, pattern, shadow, highlight)
10. BFDCharacter.ApplyCloth() instantiates BFDCloth GameObject with ClothLayerData applied to sprite renderers
11. SpriteRenderer assigned appropriate sorting order via BFDConstants.SortingOrderEnum

**Asset Bundle Loading Flow:**

1. Game startup → BFDSplashScript checks for Kiddopia integration
2. Home scene → calls PBAssetBundleManager to load "barbiefashiondesigner" bundle from StreamingAssets
3. BFDWearableBaseSO.LoadAssetsFromPath() lazy-loads textures from bundle via pblib asset bundle manager
4. Theme bundles (bfd_[theme]_free, bfd_[theme]_paid) loaded on demand when theme selected
5. Locale-specific VO bundles loaded by BFDVOManager for voice-over playback

**Photo Studio & Scrapbook Flow:**

1. User transitions to Studio scene
2. BFDStudioManager initializes with current character state
3. User takes photo → canvas rendered to texture via RenderTexture
4. BFDImageProvider saves texture as PNG to `Application.persistentDataPath/BarbieFashionDesigner_Scrapbook/`
5. Scrapbook scene loads image paths from persistent storage
6. BFDImageProvider lazy-loads images as user scrolls (initial 10, then on-demand)

**State Management:**

- **Persistent State:** BFDConstants static fields (CURRENT_ETHNICITY, CURRENT_BODY_TYPE, theme, locale)
- **Manager State:** DontDestroyOnLoad singleton managers maintain state across scene transitions
- **Character State:** BFDCharacter singleton persists active character instance and clothing selections
- **PlayerPrefs:** BFDPlayerPrefManager (wraps pblib) stores: launch count, item unlock state, UI preferences

## Key Abstractions

**BFDWearableBaseSO Hierarchy:**
- Purpose: Abstract base for all wearable items with common multi-layer data structure
- Examples: `BFDTop_SO`, `BFDBottom_SO`, `BFDJacket_SO`, `BFDShoes_SO`, `BFDHat_SO`, `BFDGlasses_SO`
- Pattern: Each subclass owns SerializedDictionary<BodyType, List<ClothLayerData>> for body-type-specific rendering
- Bundle path stored in SO for lazy loading

**ClothLayerData Structure:**
- Purpose: Define multi-layer appearance for single wearable (base, pattern, shadow, highlight)
- Used by: BFDTop_SO, BFDBottom_SO, BFDJacket_SO for complex rendering
- Each layer has: texture path, color, body layer type (torso, arm, forearm, etc.)

**BFDGameDataSO:**
- Purpose: Central game configuration containing character profiles and prefabs
- Contains: CharacterClass[] array mapping (ethnicity, body type) → BFDBarbieProfileSO
- Used by: BFDCharacter for character instantiation

**BFDClothingDataSO:**
- Purpose: Aggregates themed wearable collections
- Contains: ClothingData[] array per theme with SerializedDictionary<CustomizableItemsEnum, BFDWearableBaseSO[]>
- Also holds: Offset dictionaries per body type for layer positioning

**BFDCharacter Singleton:**
- Purpose: Maintain active character instance and current clothing state
- State: crrTop_SO, crrBottom_SO, crrJacket_SO, pattern selections via SerializedDictionary
- Coordinates: sprite swapping, texture loading, appearance updates

## Entry Points

**Home Scene (`BFDConstants.Scene_Home`):**
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Home.cs`
- Triggers: Application startup (after splash)
- Responsibilities: Language/theme selection UI, fonts bundle loading, transition to Ethnicity selection

**Splash Scene (`BFDConstants.Scene_Splash`):**
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSplashScript.cs`
- Triggers: First game launch or between scene transitions
- Responsibilities: Check free/paid user status (Kiddopia), set theme/language, load base asset bundle, 3-second wait before Home

**Asset Bundle Loader (`BFDAssetBundleLoader`):**
- Location: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDAssetBundleLoader.cs`
- Triggers: Splash scene initialization
- Responsibilities: Load barbiefashiondesigner bundle, queue Ethnicity scene, trigger Home load

**GamePlayMain Scene (`BFDConstants.Scene_GamePlayMain`):**
- Location: Managed via BFDClothingHandler and BFDGameManager
- Triggers: After body type selection
- Responsibilities: Instantiate character, initialize clothing panels, manage customization interactions

## Error Handling

**Strategy:** Limited error handling with logging via pblib.PBLogger

**Patterns:**
- Asset bundle failures logged but not explicitly caught (relies on pblib error handling)
- Missing SOs at runtime would cause NullReferenceException (no null checks before SO access)
- PlayerPrefs failures wrapped in BFDPlayerPrefManager (pblib wrapping layer)
- Character instantiation assumes valid BFDGameDataSO configuration (fails if profile not found)

**Testing Mode:** BFDConstants.isTestingMode enables bypass of Ethnicity/BodyType selection for development

## Cross-Cutting Concerns

**Logging:**
- Framework: pblib.PBLogger for system messages
- Usage: Bundle loading status, scene transitions, launch count increment

**Validation:**
- Minimal input validation (assumes well-formed SOs and scene configuration)
- Theme/locale conversion in BFDConstants.SetCurrentTheme() and SetCurrentLanguage() validate against enum
- Ethnicity/BodyType selection validated against BFDGameDataSO character profiles

**Authentication:**
- Handled via Kiddopia integration in BFDSplashScript (checks User.Instance.IsMember for free/paid)
- Falls back to BFDConstants.isFreeUser = true in standalone mode
- Free/paid gating: BFDItemLockManager toggles item lock UI; GameInfoPopup (pblib) shows monetization prompt

**Localization:**
- Framework: Unity Localization 1.5.4 (configured but minimal usage in code)
- Per-locale VO bundles: BFDVOManager loads locale-specific audio
- Language dropdown in Home scene triggers SetLanguage() → BFDConstants.SetCurrentLanguage()

**Analytics:**
- Kiddopia integration: GameInfoPopup.Create() passes gameName for tracking
- pblib.PBLogger used for diagnostic logging (not formal analytics)

---

*Architecture analysis: 2026-02-06*
