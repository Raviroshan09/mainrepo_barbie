# Codebase Structure

**Analysis Date:** 2026-02-13

## Directory Layout

```
BarbieFashionDesigner/
├── Assets/
│   ├── com.paperboatapps.barbiefashiondesigner/  # Main game assembly
│   │   ├── BarbieFashionDesigner.asmdef          # Assembly definition
│   │   ├── Runtime/Scripts/                       # All game code
│   │   └── ContentDelivery/                       # Asset bundles (iOS/Android)
│   ├── Scenes/                                    # Unity scenes (7 production + 5 test)
│   ├── Prefabs/                                   # Prefabs (UI, Character, Cloths, Barbie)
│   ├── Resources/                                 # Fallback config JSONs (Android)
│   ├── StreamingAssets/                           # Config JSONs, build_info
│   ├── Animation/                                 # Animator controllers per body type
│   ├── Spine/                                     # Spine skeletal assets (popup Barbie, curtains)
│   ├── Editor/                                    # Editor tools (separate from asmdef)
│   ├── Tests/Editor/                              # Unit tests (Phase 1: 8 test files)
│   ├── TextMesh Pro/                              # TMP package essentials
│   ├── Particle Effects/                          # VFX textures/materials
│   └── Barbie/                                    # Legacy art assets
├── Packages/                                      # manifest.json, packages-lock.json
├── ProjectSettings/                               # Unity project settings
├── .planning/                                     # GSD planning docs
├── docs/                                          # Architecture documentation
└── AssetBundles/                                  # Built asset bundles (not committed)
```

## Directory Purposes

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/**
- Purpose: All game code in single assembly (namespace: BarbieFashionDesigner)
- Contains: Manager/, SO/, UI/, Infrastructure/, Testing/, Others/, root-level singletons
- Key files: BFDConstants.cs (enums, static state), BFDClothingHandler.cs, BFDCharacter.cs, BFDSoundManager.cs, BFDVOManager.cs, BFDImageProvider.cs

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/**
- Purpose: Singleton manager components (DontDestroyOnLoad)
- Contains: BFDGameManager.cs, BFDUIManager.cs, BFDStudioManager.cs, BFDStickersManager.cs, BFDPlayerPrefManager.cs (static utility class)

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/**
- Purpose: VContainer DI framework, event bus, persistence, config, interfaces
- Contains:
  - `DI/` — BFDProjectScope.cs, BFDGamePlayScope.cs, BFDStudioScope.cs, BFDScrapbookScope.cs, BFDCharacterProvider.cs
  - `Events/` — BFDGameEvents.cs
  - `Interfaces/` — IBFDSoundService.cs, IBFDVOService.cs, IBFDPersistenceService.cs, IBFDVFXService.cs, IBFDTutorialService.cs, IBFDImageService.cs, IBFDClothingHandler.cs, IBFDClothingData.cs, IBFDCharacter.cs, IBFDGameState.cs
  - `Config/` — BFDGameConfig.cs
  - `State/` — BFDGameState.cs
  - `Persistence/` — BFDJsonPersistence.cs

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/**
- Purpose: ScriptableObject data definitions for wearables, patterns, game data
- Contains:
  - `Cloths/` — BFDTop_SO.cs, BFDBottom_SO.cs, BFDJacket_SO.cs, BFDShoes_SO.cs, BFDHat_SO.cs, BFDGlasses_SO.cs
  - `Patterns/` — BFDTopPattern_SO.cs, BFDPantsPattern_SO.cs
  - Root: BFDWearableBaseSO.cs (abstract base), BFDClothingDataSO.cs, BFDGameDataSO.cs, BFDBarbieProfileSO.cs, BFDColorDatabaseSO.cs, BFDSortingOrderConfig.cs

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/**
- Purpose: UI component scripts (buttons, long-press interactions)
- Contains: BFDUIButton.cs, BFDUILongPressController.cs, BFDUILongPressItem.cs

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Testing/**
- Purpose: Dev/debug scripts (NOT unit tests — those are in Assets/Tests/)
- Contains: Development testing utilities

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Others/**
- Purpose: Utility scripts (sprite stretching, SO fillers, frock follower)
- Contains: StretchSpriteToScreenWidth.cs, SO_Filler.cs, BFDFrockFollower.cs

**Assets/com.paperboatapps.barbiefashiondesigner/ContentDelivery/**
- Purpose: Asset bundles for themes, paid content, locales
- Contains:
  - `barbiefashiondesigner_free/BarbieFashionDesigner/iOS/` — iOS base bundle
  - `barbiefashiondesigner_free/BarbieFashionDesigner/Android/` — Android base bundle
  - `barbiefashiondesigner_paid/` — Paid content bundles

**Assets/Scenes/**
- Purpose: Unity scene files (7 production + test scenes)
- Contains:
  - Production: Home.unity, BarbieFashionDesigner.unity (splash), Ethnicity.unity, BodyType.unity, GamePlayMain.unity, Studio.unity, ScrapBook.unity
  - Test: AnimationShowcase.unity, PsbTesting.unity, PatternShowcase.unity, AnimationRecord.unity
  - Extra/ — GamePlaySelection.unity, Demo.unity, GamePlayMain Radial.unity (deprecated)

**Assets/Prefabs/**
- Purpose: Prefab instances for UI, characters, clothing, Barbie animations
- Contains:
  - `Character/` — Prefabs per ethnicity (American, African, Indian, Asian)
  - `Cloths/Default Theme/` — Clothing prefabs per body type (Original, Curvy, Tall, Petite)
  - `Barbie/` — Popup Barbie prefabs (Ethnicity, InGame, Menu, Base)
  - `UI/` — UI panel prefabs
  - `Tutorial/` — Tutorial overlay prefabs
  - Root: BFD_SoundManager.prefab, BFD_VOManager.prefab, BFD_ImageProvider.prefab (DDO singletons)

**Assets/Resources/**
- Purpose: Fallback config files for Android (where StreamingAssets are inside APK)
- Contains: bfd_timing_config.json, bfd_gameplay_config.json, Fonts/

**Assets/StreamingAssets/**
- Purpose: Config files loaded at runtime via BFDGameConfig
- Contains: bfd_timing_config.json, bfd_gameplay_config.json, build_info, Fonts/

**Assets/Animation/**
- Purpose: Animator controllers per body type (animation_original, animation_curvy, animation_tall, animation_petite)
- Contains: Idle, selection, customization animations, UI/ subdirectory for UI animations

**Assets/Spine/**
- Purpose: Spine skeletal animation assets (Popup Barbie, curtains, hands)
- Contains: Popup Barbie/, Curtain/, BarbieHand/, hand/

**Assets/Editor/**
- Purpose: Editor-only tools (NOT in BarbieFashionDesigner.asmdef)
- Contains:
  - ExecuteSetBundleNameWindow.cs — Bulk assign bundle names (Tools > Execute Set Bundle Name)
  - AIContentPipeline/ — Hat MVP pipeline (PSD → BFDHat_SO)
  - WearableThumbnailAssigner.cs, WearablePathSaver.cs — Asset pipeline helpers
  - BFDTopSOEditor.cs, BFDBottomSOEditor.cs, BFDJacketSOEditor.cs — Custom inspectors
  - SceneSwitcher.cs, ScriptableObjectLocationPing.cs — Dev utilities

**Assets/Tests/Editor/**
- Purpose: Unit tests (NUnit framework)
- Contains: BFD.Tests.Editor.asmdef, 8 test files (BFDPlayerPrefManagerTests.cs, BFDClothingHandlerTests.cs, BFDItemLockManagerTests.cs, BFDImageProviderTests.cs, BFDConstantsTests.cs, BFDGameStateTests.cs, BFDCharacterProviderTests.cs, BFDJsonPersistenceTests.cs)

**Assets/Particle Effects/**
- Purpose: VFX textures and materials
- Contains: Texture/, Material/

**Assets/barbie particles/**
- Purpose: Additional particle prefabs
- Contains: Prefab/

**Assets/Epic Toon FX/**
- Purpose: Third-party VFX asset package
- Contains: Demo/, Textures/, Materials/, Models/

**Assets/Barbie/**
- Purpose: Legacy art assets (may be superseded by ContentDelivery bundles)
- Contains: Character sprites, clothing sprites

**Assets/Testing/**
- Purpose: Test assets (sprites, prototypes, old assets)
- Contains: Test/, Sprites_Old/, BodyTemp Sprites/, SpineTest/

**Packages/**
- Purpose: Unity Package Manager manifest and lock files
- Contains: manifest.json (dependencies), packages-lock.json (resolved versions)

**.planning/**
- Purpose: GSD planning documentation (codebase analysis, phases, roadmap)
- Contains: codebase/ (this document)

**docs/**
- Purpose: Architecture documentation (ARCHITECTURE_REFACTORING_PLAN.md)
- Contains: Architecture refactoring plans, design docs

**AssetBundles/**
- Purpose: Built asset bundles (generated, not committed)
- Contains: Platform-specific bundles after editor build

## Key File Locations

**Entry Points:**
- `Assets/Scenes/BarbieFashionDesigner.unity`: Splash scene (app launch)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSplashScript.cs`: Splash controller
- `Assets/Scenes/GamePlayMain.unity`: Main gameplay scene
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs`: GamePlayMain entry point

**Configuration:**
- `Assets/StreamingAssets/bfd_timing_config.json`: Timing config (delays, durations)
- `Assets/StreamingAssets/bfd_gameplay_config.json`: Gameplay config (probabilities, pool sizes)
- `Assets/Resources/bfd_timing_config.json`: Fallback for Android
- `Assets/Resources/bfd_gameplay_config.json`: Fallback for Android
- `Assets/com.paperboatapps.barbiefashiondesigner/BarbieFashionDesigner.asmdef`: Assembly definition

**Core Logic:**
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDConstants.cs`: Enums, scene names, static state
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs`: Customization logic
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCharacter.cs`: Character management
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs`: Game initialization, VFX
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDUIManager.cs`: UI panel management
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDStudioManager.cs`: Photo studio logic
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Events/BFDGameEvents.cs`: Event bus

**Testing:**
- `Assets/Tests/Editor/BFDPlayerPrefManagerTests.cs`: Persistence unit tests
- `Assets/Tests/Editor/BFDClothingHandlerTests.cs`: Customization unit tests
- `Assets/Tests/Editor/BFDItemLockManagerTests.cs`: Free/paid gating tests
- `Assets/Tests/Editor/BFDImageProviderTests.cs`: Scrapbook I/O tests
- `Assets/Tests/Editor/BFD.Tests.Editor.asmdef`: Test assembly definition

**DI Infrastructure:**
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDProjectScope.cs`: Project-lifetime DDO scope
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDGamePlayScope.cs`: GamePlayMain scene scope
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDStudioScope.cs`: Studio scene scope
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDScrapbookScope.cs`: Scrapbook scene scope
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDCharacterProvider.cs`: Character reference holder

## Naming Conventions

**Files:**
- Classes: `BFD{Name}.cs` (e.g., `BFDGameManager.cs`, `BFDClothingHandler.cs`)
- ScriptableObjects: `BFD{Name}_SO.cs` (e.g., `BFDTop_SO.cs`, `BFDBottom_SO.cs`)
- Interfaces: `IBFD{Name}.cs` (e.g., `IBFDSoundService.cs`, `IBFDCharacter.cs`)
- Tests: `BFD{Name}Tests.cs` (e.g., `BFDPlayerPrefManagerTests.cs`)

**Directories:**
- PascalCase for subdirectories: `Manager/`, `Infrastructure/`, `SO/`
- Lowercase for package identifiers: `com.paperboatapps.barbiefashiondesigner/`

**Prefabs:**
- Patterns: `BFD_{Name}.prefab` for singleton managers (e.g., `BFD_SoundManager.prefab`), `Barbie_{BodyType}_Holder.prefab` for character prefabs

**Scenes:**
- PascalCase, descriptive: `GamePlayMain.unity`, `BarbieFashionDesigner.unity` (splash), `Ethnicity.unity`, `BodyType.unity`, `Studio.unity`, `ScrapBook.unity`

**Asset Bundles:**
- Pattern: `bfd_{theme}_{type}` (e.g., `bfd_halloween_free`, `bfd_christmas_paid`), base bundle: `barbiefashiondesigner_free` / `barbiefashiondesigner_paid`

## Where to Add New Code

**New Feature:**
- Primary code: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/` (root if singleton, or Manager/ if manager)
- Tests: `Assets/Tests/Editor/{FeatureName}Tests.cs`
- Interfaces: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Interfaces/IBFD{Feature}.cs` (if DI-injectable)
- Events: Add to `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Events/BFDGameEvents.cs`

**New Component/Module:**
- Implementation: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/` (root or create subdirectory if >5 related files)
- If UI-related: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/`
- If ScriptableObject: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/` (or SO/Cloths/, SO/Patterns/)

**Utilities:**
- Shared helpers: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Others/`
- Editor tools: `Assets/Editor/`

**New Wearable Type:**
- ScriptableObject: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Cloths/BFD{WearableType}_SO.cs` (inherit from BFDWearableBaseSO)
- Custom inspector: `Assets/Editor/BFD{WearableType}SOEditor.cs`
- Add to BFDClothingDataSO via custom inspector or AI Content Pipeline

**New Scene:**
- Unity scene: `Assets/Scenes/{SceneName}.unity`
- Controller script: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/{SceneName}.cs`
- VContainer scope: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFD{SceneName}Scope.cs` (if DI needed)
- Add scene name constant to `BFDConstants.cs`

**New Test:**
- Test file: `Assets/Tests/Editor/{SystemName}Tests.cs`
- Ensure BFD.Tests.Editor.asmdef references BarbieFashionDesigner assembly

## Special Directories

**Assets/com.paperboatapps.barbiefashiondesigner/ContentDelivery/**
- Purpose: Asset bundles for themes, paid content, locale-specific audio
- Generated: Yes (via Unity Asset Bundle Browser or ExecuteSetBundleNameWindow)
- Committed: Platform-specific bundle manifests (iOS/Android subdirectories)

**Assets/StreamingAssets/**
- Purpose: Config files loaded at runtime (bfd_timing_config.json, bfd_gameplay_config.json)
- Generated: No (hand-authored JSON)
- Committed: Yes

**Assets/Resources/**
- Purpose: Fallback config files for Android (where StreamingAssets require UnityWebRequest)
- Generated: No (mirrors StreamingAssets/)
- Committed: Yes

**AssetBundles/**
- Purpose: Built asset bundles (output from Unity build)
- Generated: Yes
- Committed: No (.gitignore excludes)

**Library/**
- Purpose: Unity cached build artifacts
- Generated: Yes
- Committed: No

**Temp/**
- Purpose: Unity temporary build files
- Generated: Yes
- Committed: No

**Logs/**
- Purpose: Unity Editor logs
- Generated: Yes
- Committed: No

**.planning/**
- Purpose: GSD planning documentation (generated by /gsd commands)
- Generated: Yes (by Claude agents)
- Committed: Yes (helps with project understanding)

**docs/**
- Purpose: Architecture documentation, refactoring plans
- Generated: No (hand-authored)
- Committed: Yes

---

*Structure analysis: 2026-02-13*
