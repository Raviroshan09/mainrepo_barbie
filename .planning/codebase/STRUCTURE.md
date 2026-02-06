# Codebase Structure

**Analysis Date:** 2026-02-06

## Directory Layout

```
Assets/
├── com.paperboatapps.barbiefashiondesigner/
│   ├── BarbieFashionDesigner.asmdef         # Assembly definition (namespace: BarbieFashionDesigner)
│   ├── Runtime/
│   │   └── Scripts/
│   │       ├── Manager/                     # Singleton managers
│   │       │   ├── BFDGameManager.cs
│   │       │   ├── BFDUIManager.cs
│   │       │   ├── BFDStudioManager.cs
│   │       │   ├── BFDStickersManager.cs
│   │       │   ├── BFDVOManager.cs
│   │       │   └── BFDPlayerPrefManager.cs
│   │       ├── SO/                          # ScriptableObject data definitions
│   │       │   ├── Cloths/                  # Per-item-type SOs
│   │       │   │   ├── BFDTop_SO.cs
│   │       │   │   ├── BFDBottom_SO.cs
│   │       │   │   ├── BFDJacket_SO.cs
│   │       │   │   ├── BFDShoes_SO.cs
│   │       │   │   ├── BFDHat_SO.cs
│   │       │   │   └── BFDGlasses_SO.cs
│   │       │   ├── Patterns/                # Pattern SOs
│   │       │   ├── BFDWearableBaseSO.cs     # Abstract base for all wearables
│   │       │   ├── BFDClothingDataSO.cs     # Themed clothing collections
│   │       │   ├── BFDGameDataSO.cs         # Character profiles & prefabs
│   │       │   ├── BFDBarbieProfileSO.cs    # Per-ethnicity sprite assets
│   │       │   ├── BFDColorDatabaseSO.cs    # Color palette definitions
│   │       │   ├── BFDSortingOrderConfig.cs # Sorting layer configuration
│   │       │   └── BFDUIButtonSO.cs         # UI button template data
│   │       ├── UI/                          # UI interaction components
│   │       │   ├── BFDUIButton.cs
│   │       │   ├── BFDUILongPressController.cs
│   │       │   └── BFDUILongPressItem.cs
│   │       ├── Testing/                     # Development/debug utilities
│   │       ├── Others/                      # Specialized utility scripts
│   │       │   ├── BFDFrockFollower.cs
│   │       │   ├── SO_Filler.cs
│   │       │   └── StretchSpriteToScreenWidth.cs
│   │       ├── BFDConstants.cs              # Global enums & constants
│   │       ├── BFDCharacter.cs              # Main character singleton (persists across scenes)
│   │       ├── BFDClothingHandler.cs        # Customization logic & zoom coordination
│   │       ├── BFDEthnicitySelection.cs     # Ethnicity selection scene
│   │       ├── BFDCharacterSelection.cs     # Body type selection scene
│   │       ├── BFDCloth.cs                  # Individual clothing item renderer
│   │       ├── BFDCharacterBody.cs          # Character body sprite management
│   │       ├── BFDBarbieAnimation.cs        # Spine animation controller
│   │       ├── BFDBarbieAppearance.cs       # Sprite swapping & appearance
│   │       ├── BFDBarbieFace.cs             # Face sprite management
│   │       ├── BFDImageProvider.cs          # Scrapbook image I/O
│   │       ├── BFDScrapbook.cs              # Scrapbook UI & pagination
│   │       ├── BFDSoundManager.cs           # SFX playback
│   │       ├── BFDVOManager.cs              # Voice-over asset bundle loading
│   │       ├── BFDItemLockManager.cs        # Free/paid item gating UI
│   │       ├── BFDStudioManager.cs          # Photo studio capture
│   │       ├── BFDSplashScript.cs           # Splash scene initialization
│   │       ├── BFDAssetBundleLoader.cs      # Asset bundle loading coordination
│   │       ├── Home.cs                      # Home scene UI & language/theme selection
│   │       ├── BFDStickerThemeIcon.cs       # Theme selector in studio
│   │       ├── BFDStickers.cs               # Individual sticker
│   │       ├── BFDStickersHandle.cs         # Sticker palette management
│   │       ├── BFDPopupBarbie.cs            # Popup character animation
│   │       ├── BFDTutorialManager.cs        # Tutorial overlay system
│   │       ├── BFDEventManager.cs           # Event placeholder
│   │       ├── BFDPlayerPrefManager.cs      # PlayerPrefs wrapper
│   │       ├── BFDCameraScript.cs           # Camera zoom/positioning
│   │       ├── BFDCustomScreenLayout.cs     # Responsive layout adjustments
│   │       ├── BFDSpriteButton.cs           # Sprite-based button behavior
│   │       ├── BFDSortingLayer.cs           # Sorting order management
│   │       ├── BFDSpriteMask.cs             # Masking utility
│   │       ├── BFDCurtains.cs               # Curtain animation UI
│   │       ├── BFDScreenBlocker.cs          # Input blocker during animations
│   │       ├── BFDShadow.cs                 # Shadow sprite rendering
│   │       ├── BFDScrollBackAnimation.cs    # Scroll animation utility
│   │       ├── BFDBodyPartInfo.cs           # Character body part metadata
│   │       └── BFDBoneFollower.cs           # Spine bone following system
│   └── ContentDelivery/                     # Pre-built asset bundles
│       ├── barbiefashiondesigner_free/
│       │   └── BarbieFashionDesigner/{Android,iOS}/
│       └── barbiefashiondesigner_paid/
│           └── BarbieFashionDesigner/{Android,iOS}/
│
├── Editor/                                  # Editor tools (outside asmdef)
│   ├── ExecuteSetBundleNameWindow.cs        # Bulk bundle name assignment
│   ├── WearableThumbnailAssigner.cs         # Auto-assign thumbnails to SOs
│   ├── WearablePathSaver.cs                 # Save asset paths to SOs
│   ├── BFDTopSOEditor.cs                    # Custom Top SO inspector
│   ├── BFDBottomSOEditor.cs                 # Custom Bottom SO inspector
│   ├── BFDJacketSOEditor.cs                 # Custom Jacket SO inspector
│   ├── BFDSortingLayerEditor.cs             # Sorting layer inspector
│   ├── SceneSwitcher.cs                     # Quick scene navigation
│   └── [Other utilities]
│
└── StreamingAssets/
    └── build_info                           # Build metadata
```

## Directory Purposes

**Manager/**
- Purpose: System orchestration with singleton pattern
- Contains: BFDGameManager, BFDUIManager, BFDStudioManager, BFDStickersManager, BFDVOManager, BFDPlayerPrefManager
- Scope: Game-wide systems that persist across scenes via DontDestroyOnLoad

**SO/Cloths/**
- Purpose: Wearable item data hierarchy
- Contains: BFDTop_SO, BFDBottom_SO, BFDJacket_SO, BFDShoes_SO, BFDHat_SO, BFDGlasses_SO (all inherit from BFDWearableBaseSO)
- Key files: One .cs file per item type; instances created in Unity Editor as .asset files

**SO/Patterns/**
- Purpose: Pattern texture definitions for clothing customization
- Contains: TopPattern, PantsPattern SO classes
- Usage: Applied as overlay to clothing via ClothLayerData.basePatternTexture

**UI/**
- Purpose: UI interaction components
- Contains: Button handler (BFDUIButton), long-press detection (BFDUILongPressController, BFDUILongPressItem)
- Pattern: UI components attached to button prefabs in prefab pools managed by BFDUIManager

**Testing/**
- Purpose: Development/debug utilities (not shipped)
- Contains: Debug scripts only, not part of production build

**Others/**
- Purpose: Specialized utilities
- Contains: BFDFrockFollower (Spine bone following), SO_Filler (data filler), StretchSpriteToScreenWidth (responsive layout)
- Usage: Helper systems for character animation and UI scaling

**ContentDelivery/**
- Purpose: Platform-specific pre-built asset bundles
- Contains: Free and paid bundles for Android and iOS
- Structure: `barbiefashiondesigner_free/BarbieFashionDesigner/{Android,iOS}/` and `barbiefashiondesigner_paid/BarbieFashionDesigner/{Android,iOS}/`
- Built via Unity Asset Bundle system; assigned names via ExecuteSetBundleNameWindow

**Editor/**
- Purpose: Editor-time tools and custom inspectors
- Contains: Bundle name assignment, thumbnail assignment, path saving, custom inspectors
- Compiled: Separate from main asmdef (outside assembly definition)

## Key File Locations

**Entry Points:**
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Home.cs` — Home scene initialization and language/theme selection
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSplashScript.cs` — Splash scene for bundle loading and theme/locale setup
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDAssetBundleLoader.cs` — Asset bundle loading coordination

**Configuration:**
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDConstants.cs` — Global enums (Ethnicity, BodyType, CustomizableItemsEnum, ThemesEnum, CustomLocale), scene names, constants
- `Assets/com.paperboatapps.barbiefashiondesigner/BarbieFashionDesigner.asmdef` — Assembly definition with references to pblib, Spine, DOTween, SerializedDictionary, Localization, 2D Animation

**Core Logic:**
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCharacter.cs` — Main character singleton managing appearance and persistence
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs` — Customization panel logic, item selection, camera zoom coordination
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/BFDClothingDataSO.cs` — Themed clothing aggregation by item type
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/BFDGameDataSO.cs` — Character profile lookup by ethnicity/body type

**Testing:**
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Testing/` — Development debug scripts (not shipped)

## Naming Conventions

**Files:**
- Pattern: `BFD[SystemName].cs` for all scripts (e.g., BFDGameManager, BFDUIButton, BFDCharacter)
- Editor tools: `[ToolName].cs` in `Assets/Editor/` (e.g., ExecuteSetBundleNameWindow, WearableThumbnailAssigner)
- ScriptableObjects: `BFD[ItemType]_SO.cs` (e.g., BFDTop_SO, BFDClothingDataSO)

**Directories:**
- Camel case with leading uppercase (Manager, SO, UI, Testing, Others)
- Functional grouping (Manager, SO, UI) over alphabetical

**Classes:**
- Prefix: All classes start with `BFD` (e.g., BFDGameManager, BFDCharacter)
- Suffix: ScriptableObjects end with `_SO` (e.g., BFDTop_SO, BFDGameDataSO)
- Enums: No prefix (Ethnicity, BodyType, CustomizableItemsEnum, ThemesEnum)

**PlayerPrefs Keys:**
- All keys prefixed with `BarbieFashionDesigner_` via BFDPlayerPrefManager

## Where to Add New Code

**New Customization Item (e.g., Accessory):**
1. Create SO class: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Cloths/BFD[ItemName]_SO.cs` (inherit from BFDWearableBaseSO)
2. Add enum value: `BFDConstants.CustomizableItemsEnum` (if new category)
3. Add data to: `BFDClothingDataSO` instance in project (configure per theme)
4. Add UI rendering: Add SpriteRenderer to BFDCharacterBody for new slot
5. Add to sort order: `BFDConstants.SortingOrderEnum` if new layer needed

**New Manager System:**
1. Create class in: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFD[SystemName]Manager.cs`
2. Implement singleton: `public static BFD[SystemName]Manager Instance { get; private set; }`
3. Add DontDestroyOnLoad in Awake(): `DontDestroyOnLoad(gameObject)`
4. Register in scene: Attach to persistent GameObject in appropriate scene

**New Scene Logic:**
1. Create script in: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFD[SceneName].cs`
2. Coordinate managers: Query relevant singleton instances (BFDGameManager, BFDCharacter, etc.)
3. Add scene name constant: `BFDConstants.Scene_[SceneName] = "[SceneName]"`
4. Register in Build Settings: File > Build Settings, add scene to list

**New UI Component:**
1. Behavior script: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/BFDUIButton[Type].cs` (attach to prefab)
2. Register in manager: If pooled, add to BFDUIManager pool lists (patterBtn_List, clothBtn_List)
3. Long-press handling: Use BFDUILongPressController pattern if needed

**New Utility/Helper:**
1. Specialized utilities: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Others/BFD[UtilityName].cs`
2. General helpers: Add static methods to BFDConstants or create BFDUtilities.cs

**Editor Tools:**
1. Location: `Assets/Editor/[ToolName].cs`
2. Add menu item: Use [MenuItem("Tools > [Name]")] attribute
3. Bulk operations: Follow ExecuteSetBundleNameWindow pattern for batch processing

## Special Directories

**SO/ (ScriptableObjects):**
- Purpose: Data-driven game configuration
- Generated: No (manually created instances in Unity Editor)
- Committed: Yes (SO instances are project assets)
- Key subdirectories: Cloths/ (wearable item definitions), Patterns/ (pattern textures)

**ContentDelivery/:**
- Purpose: Pre-built platform-specific asset bundles
- Generated: Yes (built via Unity Asset Bundle system, committed to repo)
- Committed: Yes (platform-specific bundles for iOS/Android)
- Structure: barbiefashiondesigner_free/ and barbiefashiondesigner_paid/ per platform

**Editor/:**
- Purpose: Development tools, not shipped to players
- Generated: No (manually written editor utilities)
- Committed: Yes (editor tools part of development workflow)
- Scope: Outside main assembly definition; separate compilation

**Testing/:**
- Purpose: Debug/development utilities
- Generated: No
- Committed: Yes (but not shipped to production builds)
- Usage: Conditional compilation or manual disable via BFDConstants.isTestingMode

**StreamingAssets/:**
- Purpose: Platform-specific binary assets
- Generated: Yes (build_info auto-generated at build time)
- Committed: Partially (build_info generated; other assets depend on project setup)

---

*Structure analysis: 2026-02-06*
