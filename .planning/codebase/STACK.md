# Technology Stack

**Analysis Date:** 2026-02-13

## Languages

**Primary:**
- C# - All game code, Unity scripts, editor tools
- YAML - Unity scene files, prefabs, asset configuration

**Secondary:**
- JSON - Configuration files (`bfd_timing_config.json`, `bfd_gameplay_config.json`), save data persistence (`bfd_save.json`)
- Shader Graph - Visual shader authoring (14.0.12)

## Runtime

**Environment:**
- Unity 2022.3.67f2 LTS
- Platforms: iOS, Android (mobile-only)
- Target: IL2CPP (mobile builds)
- Scripting Backend: Mono (Editor), IL2CPP (Production)

**Package Manager:**
- Unity Package Manager (UPM)
- No lockfile present (Unity manages package resolution)

## Frameworks

**Core:**
- Unity 2022.3 LTS - Game engine
- Unity 2D Feature Set (com.unity.feature.2d@2.0.1) - 2D rendering, animation, sprite libraries
- Unity Mobile Feature Set (com.unity.feature.mobile@1.0.0) - Mobile platform support

**Dependency Injection:**
- VContainer 1.17.0 (jp.hadashikick.vcontainer) - DI framework for singletons, scopes: BFDProjectScope (DDO), BFDGamePlayScope, BFDStudioScope, BFDScrapbookScope

**Animation & Rendering:**
- Spine Unity (com.esotericsoftware.spine.spine-unity) - Skeletal animation for popup Barbie character
- DOTween (com.paperboatapps.dotween) - Camera animations, UI tweens
- Unity 2D Animation (com.unity.2d.animation@9.2.1) - Sprite Library for ethnicity swapping
- ParticleImage (com.kiddopia.particleimage) - Custom particle rendering

**Testing:**
- Unity Test Framework (com.unity.test-framework@1.1.33) - Unit tests at `Assets/Tests/Editor/`

**Build/Dev:**
- Asset Bundle Browser (com.unity.assetbundlebrowser) - Asset bundle management
- Unity Recorder (com.unity.recorder@4.0.3) - Video/screenshot capture
- Device Simulator (com.unity.device-simulator.devices@1.0.0) - Mobile device simulation

## Key Dependencies

**Critical:**
- pblib (com.paperboatapps.pblib) - Kiddopia internal framework: `PBAssetBundleManager` (bundle loading), `PBSceneManager` (scene management), `PBPlayerPrefs` (PlayerPrefs wrapper), `PBLocalizationManager` (locale), analytics, Kiddopia platform integration
- VContainer 1.17.0 - Dependency injection (43 [Inject] fields across 14 files)
- Spine Unity - Skeletal animation (BFDPopupBarbie, BFDCurtains)
- DOTween - Tweening engine (camera zoom, UI animations, sticker transforms)

**Infrastructure:**
- SerializedDictionary (ayellowpaper.serialized-dictionary) - Inspector-friendly dictionaries for ScriptableObjects (`BFDClothingDataSO`, `BFDGameDataSO`, `BFDColorDatabaseSO`)
- Unity Localization (com.unity.localization@1.5.4) - Multi-language support (8 locales: English, Chinese, German, French, Japanese, Spanish, Portuguese, Arabic)
- TextMeshPro (com.unity.textmeshpro@3.0.9) - Advanced text rendering
- Timeline (com.unity.timeline@1.7.7) - Cinematic sequencing

**Kiddopia Packages (Private GitHub):**
- `git@github.com:Kiddopia/pblib_unity_src.git` - pblib core
- `git@github.com:Kiddopia/unity_packages.git` - Spine, ParticleImage, DOTween
- `git@github.com:Kiddopia/SerializedDictionary.git` - Serialized dictionary fork

**Optional:**
- Unity MCP (com.coplaydev.unity-mcp) - Model Context Protocol integration (dev/AI tooling)

## Configuration

**Environment:**
- No `.env` files detected - configuration via Unity PlayerSettings, StreamingAssets JSON, and Kiddopia platform (conditional `#if KIDDOPIA`)
- Config files: `Assets/StreamingAssets/bfd_timing_config.json` (22 timing constants), `bfd_gameplay_config.json` (randomOutfit chances, UI pool sizes, sticker/scrapbook counts)
- Fallback configs: `Assets/Resources/bfd_timing_config.json`, `bfd_gameplay_config.json` (Android StreamingAssets workaround)
- Save data: `Application.persistentDataPath/bfd_save.json` (deferred write via `BFDJsonPersistence`)
- Scrapbook images: `Application.persistentDataPath/BarbieFashionDesigner_Scrapbook/` (direct file I/O)

**Build:**
- `ProjectSettings/ProjectSettings.asset` - Unity build settings (company: Kiddopia, product: BarbieFashionDesigner, orientation: portrait, platforms: iOS/Android)
- `ProjectSettings/EditorBuildSettings.asset` - Scene build order (7 production scenes)
- `Assets/com.paperboatapps.barbiefashiondesigner/BarbieFashionDesigner.asmdef` - Single assembly definition, namespace: `BarbieFashionDesigner`, references: pblib, Spine, DOTween, ParticleImage, Unity.2D.Animation, VContainer

**Conditional Compilation:**
- `#if KIDDOPIA` - Kiddopia platform features (User.Instance.IsMember, ThemeManager, ContentManager, PBLocalizationManager, analytics)
- `#if UNITY_EDITOR` - Editor-only debugging, tools (15 editor scripts in `Assets/Editor/`)

## Platform Requirements

**Development:**
- macOS, Windows, or Linux with Unity 2022.3.67f2
- Git with SSH keys for Kiddopia private repos
- ImageMagick CLI (`brew install imagemagick`) for AI Content Pipeline editor tool

**Production:**
- iOS: Minimum iOS version per Unity 2022.3 defaults (iOS 12+)
- Android: Target architecture ARM64 (AndroidTargetArchitectures: 1)
- Asset bundles: Built separately for iOS/Android in `AssetBundles/iOS/`, `AssetBundles/Android/`

**External Tools:**
- Spine Editor (for skeletal animation authoring)
- Photoshop/PSD tools (AI Content Pipeline extracts PSD layers)

---

*Stack analysis: 2026-02-13*
