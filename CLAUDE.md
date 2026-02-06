# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Barbie Fashion Designer is a Unity 2022.3 LTS mobile game (iOS/Android) by Kiddopia (Paperboat Apps). Players select a Barbie character by ethnicity and body type, customize outfits with clothing/patterns/colors, take photos in a studio, and manage a scrapbook.

## Unity Version

Unity **2022.3.67f2** (LTS). Open the project with this exact version or a compatible 2022.3.x patch.

## Build & Run

- Open in Unity Editor and use **File > Build Settings** for iOS/Android builds
- No CI/CD pipeline or command-line build scripts exist in this repo
- No automated test suite exists (test framework is included but no tests are written)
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
    │   └── Patterns/                Pattern SOs (TopPattern, PantsPattern)
    ├── UI/                          UI button behavior, long-press controllers
    ├── Testing/                     Dev/debug scripts (not shipped tests)
    └── Others/                      Utility scripts
```

Editor tools are in `Assets/Editor/` (not in the asmdef — they compile separately).

## Architecture

**Singleton Managers** — All core systems use `Instance { get; private set; }` with `DontDestroyOnLoad`:
- `BFDGameManager` — Game init, character spawning, particle effects
- `BFDUIManager` — UI panel management, button pooling for items/patterns
- `BFDClothingHandler` — Customization logic, item selection, camera zoom coordination
- `BFDCharacter` — Character data persistence across scenes
- `BFDStudioManager` — Photo studio capture, background management
- `BFDStickersManager` — Sticker palette in studio mode
- `BFDVOManager` — Voice-over with per-locale bundle loading
- `BFDSoundManager` — SFX playback
- `BFDImageProvider` — Scrapbook image file I/O (persistentDataPath)
- `BFDItemLockManager` — Free/paid item gating

**ScriptableObject Hierarchy** — Data-driven wearable system:
- `BFDWearableBaseSO` (abstract base) → `BFDTop_SO`, `BFDBottom_SO`, `BFDJacket_SO`, `BFDShoes_SO`, `BFDHat_SO`, `BFDGlasses_SO`
- Each wearable SO contains `ClothLayerData[]` for multi-layer rendering (highlight, shadow, pattern, base)
- `BFDClothingDataSO` aggregates items per theme via `SerializedDictionary<CustomizableItemsEnum, BFDWearableBaseSO[]>`
- `BFDGameDataSO` — Character profiles per ethnicity/body type with prefab references
- `BFDBarbieProfileSO` — Sprite library assets for ethnicity switching

**Constants & Enums** (`BFDConstants.cs`):
- `Ethnicity` — American, African, Indian, Asian
- `BodyType` — Curvy, Original, Tall, Petite
- `CustomizableItemsEnum` — Hat, Glasses, Top, Jacket, Bottom, Shoes
- `ThemesEnum` — Default, Halloween, Christmas, Easter, Candy, Summer, USIndependance, BackToSchool
- `CustomLocale` — English, Chinese, German, French, Japanese, Spanish
- `ItemType` — Free, Paid
- Scene name constants: `Scene_Home`, `Scene_Splash`, `Scene_Ethnicity`, `Scene_BodyType`, `Scene_GamePlayMain`, `Scene_Studio`, `Scene_ScrapBook`

## Scene Flow

```
Home → BarbieFashionDesigner (splash/bundle loading) → Ethnicity → BodyType → GamePlayMain ↔ Studio → ScrapBook
```

Seven scenes in build settings. `GamePlayMain` is the core dress-up scene. `Studio` handles photo capture. `ScrapBook` displays saved images.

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

All Kiddopia packages are sourced from private GitHub repos via SSH git URLs.

## Conventions

- **Namespace**: All game code uses `BarbieFashionDesigner`
- **Prefix**: All classes prefixed with `BFD` (e.g., `BFDGameManager`, `BFDClothingHandler`)
- **PlayerPrefs**: All keys prefixed with `BarbieFashionDesigner_` via `BFDPlayerPrefManager` (wraps pblib's `PBPlayerPrefs`)
- **Persistence**: Scrapbook images stored at `Application.persistentDataPath/BarbieFashionDesigner_Scrapbook/`
- **Free/Paid**: `BFDConstants.isFreeUser` gates content; `BFDItemLockManager` manages lock UI; `GameInfoPopup` (pblib) shows monetization prompt

## Editor Tools (Assets/Editor/)

- `ExecuteSetBundleNameWindow` — Bulk-assign bundle names to wearable SOs
- `WearableThumbnailAssigner` — Auto-assign thumbnail sprites to SOs
- `WearablePathSaver` — Save asset paths to SOs for bundle loading
- `SceneSwitcher` — Quick scene navigation during development
- `BFDTopSOEditor`, `BFDBottomSOEditor`, `BFDJacketSOEditor` — Custom inspectors for wearable SOs
- `BFDSortingLayerEditor` — Sorting layer inspector
