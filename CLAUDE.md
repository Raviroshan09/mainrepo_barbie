# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Barbie Fashion Designer is a Unity 2022.3 LTS mobile game (iOS/Android) by Kiddopia (Paperboat Apps). Players select a Barbie character by ethnicity and body type, customize outfits with clothing/patterns/colors, take photos in a studio, and manage a scrapbook.

## Unity Version

Unity **2022.3.67f2** (LTS). Open the project with this exact version or a compatible 2022.3.x patch.

## Build & Run

- Open in Unity Editor and use **File > Build Settings** for iOS/Android builds
- No CI/CD pipeline or command-line build scripts exist in this repo
- Unit tests exist at `Assets/Tests/Editor/` covering critical systems (BFDPlayerPrefManager, BFDClothingHandler, BFDItemLockManager, BFDImageProvider, BFDConstants, BFDGameState, BFDCharacterProvider, BFDJsonPersistence)
- Asset bundles are managed via the custom editor tool **Tools > Execute Set Bundle Name** (`Assets/Editor/ExecuteSetBundleNameWindow.cs`)

## Code Location & Structure

All game scripts live in a single assembly definition:

```
Assets/com.paperboatapps.barbiefashiondesigner/
├── BarbieFashionDesigner.asmdef    (assembly: "BarbieFashionDesigner", namespace: "BarbieFashionDesigner")
└── Runtime/Scripts/
    ├── Manager/                     Core singleton managers
    ├── SO/                          ScriptableObject data definitions
    │   ├── Cloths/                  Per-item-type SOs (Top, Bottom, Jacket, Shoes, Hat, Glasses)
    │   └── Patterns/                Pattern SOs (BFDTopPattern_SO, BFDPantsPattern_SO)
    ├── UI/                          UI button behavior, long-press controllers
    ├── Testing/                     Dev/debug scripts (not shipped tests)
    └── Others/                      Utility scripts
```

Editor tools are in `Assets/Editor/` (not in the asmdef — they compile separately).

## Architecture

**Singleton Managers** — Most core systems use singleton pattern with `DontDestroyOnLoad`, though implementations vary:

*Manager/ subdirectory:*
- `BFDGameManager` — Game init, character spawning, particle effects
- `BFDUIManager` — UI panel management, button pooling for items/patterns
- `BFDStudioManager` — Photo studio capture, background management
- `BFDStickersManager` — Sticker palette in studio mode (singleton, but **no** `DontDestroyOnLoad`)
- `BFDPlayerPrefManager` — Static utility class for JSON persistence access via BFDJsonPersistence (migrated from PlayerPrefs to `bfd_save.json`)

*Runtime/Scripts/ root:*
- `BFDClothingHandler` — Customization logic, item selection, camera zoom coordination
- `BFDCharacter` — Character data persistence; applies `DontDestroyOnLoad` to parent holder (non-standard pattern)
- `BFDVOManager` — Voice-over with per-locale bundle loading
- `BFDSoundManager` — SFX playback
- `BFDImageProvider` — Scrapbook image file I/O (persistentDataPath); uses public static field instead of property
- `BFDItemLockManager` — Free/paid item gating
- `BFDTutorialManager` — Tutorial overlay system and step progression
- `BFDEventManager` — Event/messaging system

**VContainer DI Architecture (feature/ai-compatible branch):**

All managers have been migrated to VContainer 1.17.0 dependency injection while retaining singleton fallbacks for backward compatibility.

*DI Scopes:*
- `BFDProjectScope` (DontDestroyOnLoad) — BFDSoundManager, BFDVOManager, BFDImageProvider, BFDJsonPersistence, BFDGameState, BFDCharacterProvider
- `BFDGamePlayScope` — BFDScreenBlocker, BFDCurtains, BFDPopupBarbie, BFDGameManager, BFDUIManager, BFDClothingHandler, BFDCameraScript, BFDTutorialManager
- `BFDStudioScope` — BFDStudioManager, BFDStickersManager
- `BFDScrapbookScope` — BFDScreenBlocker, BFDCurtains (scrapbook scene context)

*Infrastructure (`Runtime/Scripts/Infrastructure/`):*
- `DI/` — VContainer LifetimeScope classes + BFDCharacterProvider
- `Interfaces/` — IBFDSoundService, IBFDVOService, IBFDPersistenceService, IBFDVFXService, IBFDTutorialService, IBFDImageService, IBFDClothingHandler, IBFDClothingData, IBFDCharacter, IBFDGameState
- `Events/` — BFDGameEvents.cs (static C# events for audio, VFX, gameplay decoupling)
- `State/` — BFDGameState.cs (injectable facade for BFDConstants static state)
- `Config/` — BFDGameConfig.cs (loads timing/gameplay config from StreamingAssets JSON)
- `Persistence/` — BFDJsonPersistence.cs (deferred save to `bfd_save.json`)

*Dual-Access Pattern:*
All migrated managers use `_injected != null ? _injected : T.Instance` fallback to support scenes without VContainer scopes (Ethnicity, BodyType). Instance properties are marked `[Obsolete]` on 8 managers (BFDGameManager, BFDUIManager, BFDStudioManager, BFDTutorialManager, BFDCameraScript, BFDClothingHandler, BFDCharacter, BFDVOManager). BFDSoundManager.Instance intentionally NOT obsolete (23+ consumer files access AudioClip fields).

*Known DI Gaps:*
- Ethnicity/BodyType scenes have NO VContainer scope — `[Inject]` fields remain null, dual-access fallback to Instance works because these scenes only access project-lifetime DDO singletons
- Interface null check gotcha: `IBFDCharacter ch != null` returns TRUE for destroyed MonoBehaviours — must cast: `ch is UnityEngine.Object obj && obj != null`
- Dual-instance persistence: BFDPlayerPrefManager owns a static `_persistence` (BFDJsonPersistence); VContainer registers a SEPARATE BFDJsonPersistence singleton. Only the static one holds data. Lifecycle hooks in BFDProjectScope flush the static one via `BFDPlayerPrefManager.FlushToDisk()`
- Editor gotcha: `OnApplicationQuit()` may not fire reliably on DDO objects when stopping Play mode — `OnDestroy()` serves as safety net for persistence flush

**ScriptableObject Hierarchy** — Data-driven wearable system:
- `BFDWearableBaseSO` (abstract base) → `BFDTop_SO`, `BFDBottom_SO`, `BFDJacket_SO`, `BFDShoes_SO`, `BFDHat_SO`, `BFDGlasses_SO`
- Each wearable SO contains `ClothLayerData[]` for multi-layer rendering (highlight, shadow, basePattern, baseShape)
- **Pattern SOs** (Tops & Bottoms only): `BFDTopPattern_SO`, `BFDPantsPattern_SO` — Hats, Glasses, Shoes, Jackets do not have pattern variants
- `BFDClothingDataSO` aggregates items per theme via `SerializedDictionary<CustomizableItemsEnum, BFDWearableBaseSO[]>`
- `BFDGameDataSO` — Character profiles per ethnicity/body type with prefab references
- `BFDBarbieProfileSO` — Sprite library assets for ethnicity switching

**Singleton Pattern Variations:**
- **Standard** (most managers): `public static T Instance { get; private set; }` with `DontDestroyOnLoad(gameObject)` in Awake
- **Parent Holder** (BFDCharacter): Applies `DontDestroyOnLoad` to a parent GameObject instead of self (unique pattern for character persistence)
- **Static Utility** (BFDPlayerPrefManager): Plain static class with no Instance property; accessed directly via static methods
- **Field-based** (BFDImageProvider): Uses public static field instead of property

**Conditional Compilation:**
- `#if KIDDOPIA` — Kiddopia-specific features (monetization, analytics, pblib integrations)
- `#if UNITY_EDITOR` — Editor-only tools and debugging features

**Constants & Enums** (`BFDConstants.cs`):
- `Ethnicity` — American, African, Indian, Asian
- `BodyType` — Curvy, Original, Tall, Petite
- `CustomizableItemsEnum` — Hat, Glasses, Top, Jacket, Bottom, Shoes
- `ThemesEnum` — Default, Halloween, Christmas, Easter, Candy, Summer, USIndependance, BackToSchool
- `CustomLocale` — English, Chinese, German, French, Japanese, Spanish, Portuguese, Arabic
- `ItemType` — Free, Paid
- Scene name constants: `Scene_Home`, `Scene_Splash`, `Scene_Ethnicity`, `Scene_BodyType`, `Scene_GamePlayMain`, `Scene_Studio`, `Scene_ScrapBook`

## Scene Flow

```
Home → BarbieFashionDesigner (splash/bundle loading) → Ethnicity → BodyType → GamePlayMain ↔ Studio → ScrapBook
```

**Production scenes** (7 in build settings):
- `Home`, `BarbieFashionDesigner` (splash), `Ethnicity`, `BodyType`, `GamePlayMain` (core dress-up), `Studio` (photo capture), `ScrapBook` (saved images)

**Additional scenes** (in Assets/Scenes/ for testing/development):
- Test scenes: `AnimationShowcase`, `PsbTesting`, `PatternShowcase`, `AnimationRecord`
- Demo/deprecated: `GamePlaySelection`, `Demo`, `GamePlayMain Radial` (in Extra/ subdirectory)

## Asset Bundle System

- Base bundle: `barbiefashiondesigner` (free default items)
- Theme bundles: `bfd_[theme]_free`, `bfd_[theme]_paid`
- Paid bundle: `barbiefashiondesigner_paid`
- `BFDAssetBundleLoader` loads bundles from StreamingAssets via `PBAssetBundleManager` (pblib)
- Wearable textures are lazy-loaded from bundles via `BFDWearableBaseSO.LoadAssetsFromPath()`
- Bundle names are assigned in bulk via the `ExecuteSetBundleNameWindow` editor tool

## Key Dependencies (Packages/manifest.json)

| Package | Purpose |
|---------|---------|
| `com.paperboatapps.pblib` | Kiddopia internal framework (scene mgmt, asset bundles, analytics, PlayerPrefs wrapper) |
| `com.esotericsoftware.spine.spine-unity` | Spine skeletal animation (popup Barbie character) |
| `com.paperboatapps.dotween` | DOTween — camera animations, UI tweens |
| `ayellowpaper.serialized-dictionary` | Inspector-friendly dictionaries for SO data |
| `com.kiddopia.particleimage` | Custom particle rendering |
| `com.unity.localization` (1.5.4) | Localization framework |
| `com.unity.2d.animation` | Sprite Library for ethnicity sprite swapping |
| `jp.hadashikick.vcontainer` | VContainer 1.17.0 — Dependency injection framework |

All Kiddopia packages are sourced from private GitHub repos via SSH git URLs.

## Conventions

- **Namespace**: All game code uses `BarbieFashionDesigner`
- **Prefix**: All classes prefixed with `BFD` (e.g., `BFDGameManager`, `BFDClothingHandler`)
- **PlayerPrefs**: All keys prefixed with `BarbieFashionDesigner_` via `BFDPlayerPrefManager` (backed by BFDJsonPersistence; migrated from pblib's `PBPlayerPrefs`)
- **Persistence**: Scrapbook images stored at `Application.persistentDataPath/BarbieFashionDesigner_Scrapbook/`
- **Deferred Save**: `bfd_save.json` at `Application.persistentDataPath/` — SetInt/SetString/SetFloat update in-memory only; flushed on app pause/quit/destroy and at checkpoint moments
- **Free/Paid**: `BFDConstants.isFreeUser` gates content; `BFDItemLockManager` manages lock UI; `GameInfoPopup` (pblib) shows monetization prompt

## Editor Tools (Assets/Editor/)

**Content Pipeline:**
- `ExecuteSetBundleNameWindow` (**Tools > Execute Set Bundle Name**) — Bulk-assign bundle names to wearable SOs
- `WearableThumbnailAssigner` — Auto-assign thumbnail sprites to SOs
- `WearablePathSaver` — Save asset paths to SOs for bundle loading
- `BFDTopSOEditor`, `BFDBottomSOEditor`, `BFDJacketSOEditor` — Custom inspectors for wearable SOs
- `BFDSortingLayerEditor` — Sorting layer inspector
- `AIContentPipeline/` (5 files) (**Tools > AI Content Pipeline**) — Hat MVP: PSD layer extraction → BFDHat_SO generation → BFDClothingDataSO registration. Requires ImageMagick CLI.

**Asset Management:**
- `VOAudioRenamerWindow` — Batch rename voice-over audio files
- `FileNameReplacer` — Search-replace file names in bulk
- `RenameFilesEditor` — Rename files with batch operations
- `TopKeywordRenamer` — Update top-level asset keywords
- `FindObjectsBySortingLayer` — Query objects by sorting layer

**Utilities:**
- `SceneSwitcher` — Quick scene navigation during development
- `ScriptableObjectLocationPing` — Locate ScriptableObject assets in project
