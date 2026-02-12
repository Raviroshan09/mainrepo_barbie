# Codebase Structure

**Analysis Date:** 2026-02-12

## Directory Layout

```
BarbieFashionDesigner/
├── Assets/
│   ├── com.paperboatapps.barbiefashiondesigner/    # Main game package
│   │   ├── BarbieFashionDesigner.asmdef            # Assembly definition
│   │   ├── Runtime/Scripts/                        # All game scripts
│   │   │   ├── Manager/                            # Core singleton managers
│   │   │   ├── Infrastructure/                     # DI, events, interfaces
│   │   │   ├── SO/                                 # ScriptableObject definitions
│   │   │   ├── UI/                                 # UI behavior scripts
│   │   │   ├── Others/                             # Utility scripts
│   │   │   └── Testing/                            # Dev/debug scripts
│   │   └── ContentDelivery/                        # Asset bundles (built)
│   ├── Editor/                                     # Editor tools (not in asmdef)
│   ├── Tests/Editor/                               # Unit tests
│   ├── Scenes/                                     # Unity scenes
│   ├── Prefabs/                                    # Prefab assets
│   ├── Resources/                                  # Runtime-loadable assets
│   ├── StreamingAssets/                            # Platform-specific data
│   ├── Animation/                                  # Animation assets
│   ├── Spine/                                      # Spine skeletal assets
│   └── [Third-party packages]                      # TextMesh Pro, Epic Toon FX
├── Packages/                                       # Unity package manager
├── ProjectSettings/                                # Unity project config
├── .planning/                                      # GSD planning docs
└── [Unity meta directories]                        # Library/, Temp/, Logs/
```

## Directory Purposes

**Assets/com.paperboatapps.barbiefashiondesigner/**
- Purpose: Main game package following Unity package conventions
- Contains: All game code, data, and built asset bundles
- Key files: `BarbieFashionDesigner.asmdef` (assembly definition), `package.json`

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/**
- Purpose: All game C# code in single assembly
- Contains: Managers, data structures, UI controllers, infrastructure
- Key files: `BFDConstants.cs` (enums, constants, static state)

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/**
- Purpose: Core scene-scoped singleton managers
- Contains: Game, UI, Studio, Stickers, PlayerPref managers
- Key files:
  - `BFDGameManager.cs`: Game initialization, character spawning
  - `BFDUIManager.cs`: UI panel management, button pooling
  - `BFDStudioManager.cs`: Photo capture, background management
  - `BFDStickersManager.cs`: Sticker palette (no DontDestroyOnLoad)
  - `BFDPlayerPrefManager.cs`: Static utility for JSON persistence

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/**
- Purpose: Architecture layer for VContainer DI, events, interfaces
- Contains: DI scopes, service interfaces, event system, config, persistence
- Subdirectories:
  - `DI/`: VContainer LifetimeScope classes + BFDCharacterProvider
  - `Interfaces/`: Service interfaces (IBFDSoundService, IBFDVOService, etc.)
  - `Events/`: BFDGameEvents.cs (static C# event bus)
  - `Config/`: BFDGameConfig.cs (JSON config loader)
  - `State/`: BFDGameState.cs (injectable facade for BFDConstants)
  - `Persistence/`: BFDJsonPersistence.cs (deferred save system)

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/**
- Purpose: VContainer dependency injection scopes
- Contains: LifetimeScope classes for each scene layer
- Key files:
  - `BFDProjectScope.cs`: DontDestroyOnLoad root scope
  - `BFDGamePlayScope.cs`: GamePlayMain scene scope
  - `BFDStudioScope.cs`: Studio scene scope
  - `BFDScrapbookScope.cs`: ScrapBook scene scope
  - `BFDCharacterProvider.cs`: Pure C# singleton holding IBFDCharacter

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Interfaces/**
- Purpose: Service abstractions for DI
- Contains: Interface definitions for all injectable services
- Key files:
  - `IBFDSoundService.cs`, `IBFDVOService.cs`: Audio services
  - `IBFDPersistenceService.cs`, `IBFDImageService.cs`: Data services
  - `IBFDVFXService.cs`, `IBFDTutorialService.cs`: Gameplay services
  - `IBFDClothingHandler.cs`, `IBFDClothingData.cs`: Customization
  - `IBFDCharacter.cs`: Character abstraction
  - `IBFDGameState.cs`: State facade

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/**
- Purpose: ScriptableObject data definitions
- Contains: Base classes, concrete wearable types, game data, configs
- Subdirectories:
  - `Cloths/`: Wearable item types (Top, Bottom, Jacket, Shoes, Hat, Glasses)
  - `Patterns/`: Pattern variants for Tops and Bottoms
- Key files:
  - `BFDWearableBaseSO.cs`: Abstract base for wearables
  - `BFDClothingDataSO.cs`: Aggregates items per theme
  - `BFDGameDataSO.cs`: Character profiles per ethnicity/body type
  - `BFDBarbieProfileSO.cs`: Sprite library assets for ethnicity switching

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Cloths/**
- Purpose: Concrete wearable ScriptableObject types
- Contains: Six wearable item type implementations
- Key files:
  - `BFDTop_SO.cs`, `BFDBottom_SO.cs`: Tops and bottoms (with patterns)
  - `BFDJacket_SO.cs`: Jackets (multi-layer, no patterns)
  - `BFDHat_SO.cs`, `BFDGlasses_SO.cs`: Accessories (simple sprites)
  - `BFDShoes_SO.cs`: Shoes (no patterns)

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Patterns/**
- Purpose: Pattern variant ScriptableObjects
- Contains: Pattern types for Tops and Bottoms only
- Key files:
  - `BFDTopPattern_SO.cs`: Top pattern variants
  - `BFDPantsPattern_SO.cs`: Bottom pattern variants

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/**
- Purpose: UI component behavior scripts
- Contains: Button controllers, long-press handlers
- Key files:
  - `BFDUIButton.cs`: Custom button behavior
  - `BFDUILongPressController.cs`: Long-press gesture detection
  - `BFDUILongPressItem.cs`: Individual long-press item

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Others/**
- Purpose: Utility and helper scripts
- Contains: Miscellaneous game utilities
- Key files:
  - `BFDFrockFollower.cs`: Frock physics follower
  - `SO_Filler.cs`: ScriptableObject populator
  - `StretchSpriteToScreenWidth.cs`: Screen-adaptive sprite

**Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Testing/**
- Purpose: Development and debugging scripts (not shipped unit tests)
- Contains: Dev tools, test scenes, layout prototypes
- Key files:
  - `TestScript.cs`: General debug script
  - `CircularUILayout.cs`: Radial UI layout prototype
  - `CharacterAnimatorSequence.cs`: Animation sequence tester

**Assets/com.paperboatapps.barbiefashiondesigner/ContentDelivery/**
- Purpose: Built asset bundles for platform-specific content delivery
- Contains: Free and paid bundles for iOS/Android
- Subdirectories:
  - `barbiefashiondesigner_free/BarbieFashionDesigner/iOS/`
  - `barbiefashiondesigner_free/BarbieFashionDesigner/Android/`
  - `barbiefashiondesigner_paid/BarbieFashionDesigner/iOS/`
  - `barbiefashiondesigner_paid/BarbieFashionDesigner/Android/`

**Assets/Editor/**
- Purpose: Unity Editor tooling (not in game assembly)
- Contains: Custom inspectors, content pipeline tools, utilities
- Subdirectories:
  - `AIContentPipeline/`: Hat MVP content generation tools
- Key files:
  - `ExecuteSetBundleNameWindow.cs`: Bulk asset bundle name assignment
  - `WearableThumbnailAssigner.cs`: Auto-assign thumbnails
  - `WearablePathSaver.cs`: Save asset paths to SOs
  - `BFDTopSOEditor.cs`, `BFDBottomSOEditor.cs`, `BFDJacketSOEditor.cs`: Custom inspectors

**Assets/Editor/AIContentPipeline/**
- Purpose: AI-assisted content generation for hats
- Contains: PSD import, SO generation, registration automation
- Key files:
  - `AIContentPipelineWindow.cs`: Main editor window (Tools > AI Content Pipeline)
  - `PSDImporter.cs`: Extract layers from PSD via ImageMagick
  - `HatSOGenerator.cs`: Generate BFDHat_SO assets
  - `RegistrationHelper.cs`: Register hats in BFDClothingDataSO
  - `ValidationReporter.cs`: Report validation errors

**Assets/Tests/Editor/**
- Purpose: Unit tests (PlayMode and EditMode)
- Contains: Test classes for critical systems
- Assembly: `BFD.Tests.Editor.asmdef`
- Key files:
  - `BFDPlayerPrefManagerTests.cs`: Persistence tests
  - `BFDClothingHandlerTests.cs`: Customization logic tests
  - `BFDItemLockManagerTests.cs`: Free/paid gating tests
  - `BFDImageProviderTests.cs`: Scrapbook I/O tests
  - `BFDJsonPersistenceTests.cs`: JSON save system tests
  - `BFDConstantsTests.cs`, `BFDGameStateTests.cs`: State tests
  - `BFDCharacterProviderTests.cs`: Character provider tests

**Assets/Scenes/**
- Purpose: Unity scene files
- Contains: Production and test scenes
- Production scenes (7 in build settings):
  - `Home.unity`: Main menu / launcher
  - `BarbieFashionDesigner.unity`: Splash screen, bundle loading
  - `Ethnicity.unity`: Character ethnicity selection
  - `BodyType.unity`: Character body type selection
  - `GamePlayMain.unity`: Core dress-up gameplay
  - `Studio.unity`: Photo capture studio
  - `ScrapBook.unity`: Saved photo gallery
- Test scenes:
  - `AnimationShowcase.unity`, `AnimationRecord.unity`: Animation tools
  - `PsbTesting.unity`: Sprite library testing
  - `PatternShowcase.unity`: Pattern preview
- Subdirectory:
  - `Extra/`: Deprecated/demo scenes (Demo, GamePlayMain Radial, GamePlaySelection)

**Assets/Prefabs/**
- Purpose: Reusable GameObject prefabs
- Contains: UI, characters, clothing, tutorial overlays
- Subdirectories:
  - `UI/`: UI panel prefabs
  - `Tutorial/`: Tutorial overlay prefabs
  - `Character/`: Character prefabs by ethnicity (American, African, Indian, Asian)
  - `Barbie/`: Barbie character prefabs (Ethnicity, InGame, Menu, Base)
  - `Cloths/`: Clothing item prefabs (Default Theme, etc.)

**Assets/Resources/**
- Purpose: Runtime-loadable assets via Resources.Load()
- Contains: JSON config files
- Key files:
  - `bfd_gameplay_config.json`: Gameplay parameters
  - `bfd_timing_config.json`: Timing/animation configs

**Assets/StreamingAssets/**
- Purpose: Platform-specific runtime data
- Contains: Same config files as Resources (for Android fallback), fonts
- Key files:
  - `bfd_gameplay_config.json`, `bfd_timing_config.json`: Config fallbacks
  - `build_info`: Build metadata
  - `Fonts/`: Custom font files

**Assets/Animation/**
- Purpose: Animation clips and controllers
- Contains: UI animations, body type animations
- Subdirectories:
  - `UI/`: UI animation clips
  - `animation_curvy/`, `animation_tall/`, `animation_petite/`, `animation_original/`: Body type animations
  - `barbie_white/`: Legacy animation set

**Assets/Spine/**
- Purpose: Spine skeletal animation assets
- Contains: Spine rigs for popup Barbie, curtain, hand
- Subdirectories:
  - `Popup Barbie/`: Main popup Barbie character
  - `Curtain/`: Curtain animation
  - `hand/`, `BarbieHand/`: Hand interaction animations

**Assets/Particle Effects/**
- Purpose: Custom particle effect assets
- Contains: Particle textures and materials
- Subdirectories:
  - `Texture/`: Particle textures
  - `Material/`: Particle materials

**Assets/barbie particles/**
- Purpose: Additional particle prefabs
- Contains: Barbie-themed particle prefabs
- Subdirectory: `Prefab/`: Particle prefab assets

**Assets/Epic Toon FX/**
- Purpose: Third-party particle effects package
- Contains: Asset Store package for cartoon VFX
- Subdirectories: `Demo/`, `Textures/`, `Materials/`, `Models/`

**Assets/TextMesh Pro/**
- Purpose: TextMesh Pro package (Unity standard UI text)
- Contains: TMP fonts, resources, shaders, documentation
- Subdirectories: `Resources/`, `Fonts/`, `Shaders/`, `Sprites/`, `Documentation/`

**Assets/Barbie/**
- Purpose: Barbie-specific assets
- Contains: Barbie brand assets

**Assets/Testing/**
- Purpose: Test assets, old sprites, prototypes
- Contains: Legacy sprites, Spine test assets
- Subdirectories:
  - `Sprites_Old/`: Deprecated sprite assets
  - `SpineTest/`: Spine prototyping
  - `BodyTemp Sprites/`: Temporary body type sprites
  - `Test/`: General test assets

**Assets/Adaptive Performance/**
- Purpose: Unity Adaptive Performance package settings
- Contains: Performance management configs
- Subdirectory: `Settings/`: Performance settings assets

**Assets/WackAMonster/**
- Purpose: Legacy or test mini-game assets
- Contains: Materials, sprites
- Subdirectories: `Materials/`, `Sprites/`

**Packages/**
- Purpose: Unity Package Manager packages
- Contains: `manifest.json` (dependencies), `packages-lock.json` (lockfile)
- Key dependencies:
  - `com.paperboatapps.pblib`: Kiddopia internal framework
  - `jp.hadashikick.vcontainer`: VContainer 1.17.0 DI
  - `com.esotericsoftware.spine.spine-unity`: Spine animation
  - `com.paperboatapps.dotween`: DOTween
  - `ayellowpaper.serialized-dictionary`: SerializedDictionary

**ProjectSettings/**
- Purpose: Unity project-wide settings
- Contains: Build settings, quality settings, input, physics, etc.
- Key files:
  - `ProjectSettings.asset`: Main project config
  - `EditorBuildSettings.asset`: Build scene list
  - `QualitySettings.asset`: Quality presets
  - `ProjectVersion.txt`: Unity version (2022.3.67f2)

**.planning/**
- Purpose: GSD project planning and analysis
- Contains: Codebase docs, phase plans, requirements
- Subdirectories:
  - `codebase/`: Codebase analysis documents (this file)
  - `phases/`: Phase-specific implementation plans
- Key files:
  - `PROJECT.md`, `ROADMAP.md`, `STATE.md`, `REQUIREMENTS.md`
  - `DEFERRED_SAVE_PLAN.md`: Persistence strategy doc

## Key File Locations

**Entry Points:**
- `Assets/Scenes/Home.unity`: Main menu / app launcher
- `Assets/Scenes/BarbieFashionDesigner.unity`: Splash screen, asset bundle loading
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Home.cs`: Home scene controller
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSplashScript.cs`: Splash scene controller

**Configuration:**
- `Assets/com.paperboatapps.barbiefashiondesigner/BarbieFashionDesigner.asmdef`: Assembly definition
- `Assets/Resources/bfd_gameplay_config.json`: Gameplay parameters
- `Assets/Resources/bfd_timing_config.json`: Timing/animation configs
- `Packages/manifest.json`: Unity package dependencies
- `ProjectSettings/ProjectSettings.asset`: Unity project settings

**Core Logic:**
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDConstants.cs`: Enums, constants, static state
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs`: Game initialization
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs`: Customization logic
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCharacter.cs`: Character persistence
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Events/BFDGameEvents.cs`: Event bus
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Persistence/BFDJsonPersistence.cs`: Save system

**Testing:**
- `Assets/Tests/Editor/BFD.Tests.Editor.asmdef`: Test assembly definition
- `Assets/Tests/Editor/BFDPlayerPrefManagerTests.cs`: Persistence tests
- `Assets/Tests/Editor/BFDClothingHandlerTests.cs`: Customization tests

**ScriptableObject Data:**
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/BFDClothingDataSO.cs`: Wearable item aggregator
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/BFDGameDataSO.cs`: Character profile data
- ScriptableObject assets stored throughout `Assets/` (not in Runtime/Scripts)

**Dependency Injection:**
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDProjectScope.cs`: Root DI scope
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDGamePlayScope.cs`: GamePlay DI scope
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDStudioScope.cs`: Studio DI scope
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDScrapbookScope.cs`: Scrapbook DI scope

## Naming Conventions

**Files:**
- C# scripts: `BFD[ClassName].cs` (all prefixed with BFD)
- Unity scenes: `[SceneName].unity` (PascalCase, descriptive)
- Assembly definitions: `[NameSpace].asmdef` (e.g., `BarbieFashionDesigner.asmdef`, `BFD.Tests.Editor.asmdef`)
- JSON configs: `bfd_[config_name].json` (lowercase with underscores)
- ScriptableObjects: `BFD[Type]_SO.cs` for classes, actual asset files named descriptively

**Directories:**
- Package root: `com.paperboatapps.[packagename]` (Unity package convention)
- Scripts: PascalCase (e.g., `Manager/`, `Infrastructure/`, `SO/`)
- Asset folders: Descriptive PascalCase (e.g., `Prefabs/`, `Animation/`, `Scenes/`)
- Theme folders: `[Theme Name] Theme` (e.g., `Default Theme`, `Halloween Theme`)

**Classes:**
- All game classes: `BFD[ClassName]` prefix (e.g., `BFDGameManager`, `BFDClothingHandler`)
- ScriptableObjects: `BFD[Type]_SO` suffix (e.g., `BFDTop_SO`, `BFDGameDataSO`)
- Interfaces: `IBFD[ServiceName]` prefix (e.g., `IBFDSoundService`, `IBFDPersistenceService`)
- VContainer scopes: `BFD[ScopeName]Scope` (e.g., `BFDProjectScope`, `BFDGamePlayScope`)

**Variables:**
- camelCase for fields and locals
- PlayerPrefs keys: `BarbieFashionDesigner_[key]` prefix
- Enums: PascalCase enum names, PascalCase values

**Assemblies:**
- Main: `BarbieFashionDesigner` (namespace: `BarbieFashionDesigner`)
- Tests: `BFD.Tests.Editor` (namespace: `BarbieFashionDesigner`)
- Editor tools: Compiled separately (no assembly definition)

## Where to Add New Code

**New Singleton Manager:**
- **Script**: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFD[ManagerName].cs`
- **Interface**: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Interfaces/IBFD[ServiceName].cs`
- **Registration**: Add to appropriate LifetimeScope in `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/`
- Pattern: Implement `IBFD[ServiceName]`, singleton Instance property with [Obsolete] attribute, [Inject] fields for dependencies

**New Wearable Item Type:**
- **ScriptableObject class**: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Cloths/BFD[ItemType]_SO.cs`
- **Custom inspector** (optional): `Assets/Editor/BFD[ItemType]SOEditor.cs`
- **Enum**: Add to `CustomizableItemsEnum` in `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDConstants.cs`
- Inherit from `BFDWearableBaseSO`

**New Pattern Type:**
- **ScriptableObject class**: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Patterns/BFD[ItemType]Pattern_SO.cs`
- Pattern: Inherit from `ScriptableObject`, contain layer data arrays

**New UI Component:**
- **Script**: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/BFDUI[ComponentName].cs`
- **Prefab**: `Assets/Prefabs/UI/[PrefabName].prefab`
- Pattern: MonoBehaviour with public methods for BFDUIManager

**New Utility/Helper:**
- **Script**: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Others/BFD[UtilityName].cs`
- Keep static utilities or small MonoBehaviours here

**New Editor Tool:**
- **Script**: `Assets/Editor/[ToolName].cs`
- Use `[MenuItem("Tools/[Tool Name]")]` attribute for menu entries
- Not in game assembly (no asmdef)

**New AI Content Pipeline Component:**
- **Script**: `Assets/Editor/AIContentPipeline/[ComponentName].cs`
- Integrate with `AIContentPipelineWindow.cs` main window

**New Unit Test:**
- **Script**: `Assets/Tests/Editor/BFD[ComponentName]Tests.cs`
- Inherit from NUnit test base, use `[Test]` attribute
- Reference `BFD.Tests.Editor.asmdef` assembly

**New Scene:**
- **Scene file**: `Assets/Scenes/[SceneName].unity`
- **Build settings**: Add to `ProjectSettings/EditorBuildSettings.asset` if production scene
- Test scenes can stay in `Assets/Scenes/` or `Assets/Scenes/Extra/`

**New Theme:**
- **Asset bundles**: `Assets/com.paperboatapps.barbiefashiondesigner/ContentDelivery/bfd_[theme]_free/` and `bfd_[theme]_paid/`
- **Prefabs**: `Assets/Prefabs/Cloths/[Theme Name] Theme/`
- **Enum**: Add to `ThemesEnum` in `BFDConstants.cs`
- **Data**: Register in `BFDClothingDataSO` instances

**New DI Service:**
- **Interface**: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Interfaces/IBFD[ServiceName].cs`
- **Implementation**: Implement interface on existing manager or create new MonoBehaviour in `Manager/`
- **Registration**: Add `.Register<IBFD[ServiceName]>()` to appropriate scope in `Infrastructure/DI/`

**New Config Parameter:**
- **JSON**: Add to `Assets/Resources/bfd_gameplay_config.json` or `bfd_timing_config.json`
- **Also**: Copy to `Assets/StreamingAssets/` (for Android fallback)
- **Code**: Add property to `BFDGameConfig.cs` class
- Pattern: Load via `BFDGameConfig.Instance.[PropertyName]`

**New Static Event:**
- **Event**: Add to `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Events/BFDGameEvents.cs`
- Pattern: `public static event Action<[Params]> [EventName];` + `public static void Raise[EventName]([Params]) { [EventName]?.Invoke([params]); }`

**New Persistence Key:**
- **Constant**: Add to `BFDPlayerPrefManager` or `BFDConstants`
- **Usage**: Call `BFDPlayerPrefManager.SetInt/SetString/SetFloat()` (deferred save)
- **Flush**: Automatic on pause/quit, or call `BFDPlayerPrefManager.FlushToDisk()` for checkpoints
- File: `Application.persistentDataPath/bfd_save.json`

## Special Directories

**Assets/com.paperboatapps.barbiefashiondesigner/ContentDelivery/**
- Purpose: Built asset bundles (platform-specific)
- Generated: Yes (via Unity AssetBundle build process)
- Committed: Yes (bundles stored in git)
- Note: Bundles loaded at runtime via `BFDAssetBundleLoader` + pblib

**Assets/StreamingAssets/**
- Purpose: Runtime data copied to app bundle/APK
- Generated: No (manually maintained)
- Committed: Yes
- Note: Android uses StreamingAssets for JSON configs (Resources fallback fails)

**Assets/Resources/**
- Purpose: Runtime-loadable assets via Resources.Load()
- Generated: No (manually maintained)
- Committed: Yes
- Note: iOS loads configs from Resources, Android from StreamingAssets

**Assets/Testing/**
- Purpose: Development assets not included in build
- Generated: No
- Committed: Yes (for team reference)
- Note: Contains old sprites, prototypes, test scenes

**Assets/Scenes/Extra/**
- Purpose: Deprecated/demo scenes not in build
- Generated: No
- Committed: Yes
- Note: Contains `Demo.unity`, `GamePlayMain Radial.unity`, `GamePlaySelection.unity`

**Library/**
- Purpose: Unity's cached build artifacts
- Generated: Yes (by Unity Editor)
- Committed: No (in `.gitignore`)

**Temp/**
- Purpose: Unity's temporary build files
- Generated: Yes (by Unity Editor)
- Committed: No (in `.gitignore`)

**Logs/**
- Purpose: Unity Editor and build logs
- Generated: Yes (by Unity)
- Committed: No (in `.gitignore`)

**AssetBundles/**
- Purpose: Local asset bundle build output
- Generated: Yes (via Tools > Execute Set Bundle Name + manual build)
- Committed: No (in `.gitignore`)
- Note: Built bundles copied to ContentDelivery/ for commit

**.planning/**
- Purpose: GSD planning and analysis documents
- Generated: Yes (by GSD commands)
- Committed: Yes
- Note: Consumed by `/gsd:plan-phase` and `/gsd:execute-phase`

**.vscode/**
- Purpose: VS Code workspace settings
- Generated: Yes (by IDE)
- Committed: Partially (shared settings yes, local no)

**.claude/**
- Purpose: Claude Code workspace data
- Generated: Yes (by Claude Code)
- Committed: No (in `.gitignore`)

---

*Structure analysis: 2026-02-12*
