# Technology Stack

**Analysis Date:** 2026-02-12

## Languages

**Primary:**
- C# (Unity scripting) - All game logic, managers, UI, and systems
- ShaderLab - Unity shaders for graphics rendering

**Secondary:**
- JSON - Configuration files (`StreamingAssets/bfd_timing_config.json`, `bfd_gameplay_config.json`) and persistence (`persistentDataPath/bfd_save.json`)

## Runtime

**Environment:**
- Unity 2022.3.67f2 (LTS)
- .NET Framework 4.x equivalent (Unity scripting backend)

**Package Manager:**
- Unity Package Manager (manifest.json)
- Lockfile: `Packages/packages-lock.json` (present)

**Platform Targets:**
- iOS 12.0+ (primary - bundle ID: `com.kiddopia.barbiefashiondesigner`)
- Android API 22+ (minimum SDK)

## Frameworks

**Core:**
- Unity 2D Feature Set 2.0.1 - 2D animation, sprite management, tilemap
- VContainer 1.17.0 (jp.hadashikick.vcontainer) - Dependency injection framework with scoped lifetimes

**Testing:**
- Unity Test Framework 1.1.33 - Editor-mode unit tests
- NUnit 1.0.6 - Assertion library for test cases

**Build/Dev:**
- Unity Recorder 4.0.3 - Gameplay recording for development
- Unity Asset Bundle Browser (git@github.com:Unity-Technologies/AssetBundles-Browser.git) - Asset bundle management and debugging
- Unity Collab Proxy 2.9.3 - Version control integration

## Key Dependencies

**Critical:**
- `com.paperboatapps.pblib` (git@github.com:Kiddopia/pblib_unity_src.git) - Kiddopia internal framework for scene management (`PBSceneManager`), asset bundle loading (`PBAssetBundleManager`), analytics (`PBAnalytics`), logging (`PBLogger`)
- `jp.hadashikick.vcontainer` 1.17.0 - DI container for service registration and injection across scopes (ProjectScope, GamePlayScope, StudioScope, ScrapbookScope)
- `com.unity.localization` 1.5.4 - Multi-locale support (English, Chinese, German, French, Japanese, Spanish) with Addressables backend

**Infrastructure:**
- `com.paperboatapps.dotween` (git@github.com:Kiddopia/unity_packages.git) - Camera animations, UI tweens, scene transitions
- `com.esotericsoftware.spine.spine-unity` (git@github.com:Kiddopia/unity_packages.git) - Skeletal animation for popup Barbie character
- `ayellowpaper.serialized-dictionary` (git@github.com:Kiddopia/SerializedDictionary.git) - Inspector-friendly dictionaries for ScriptableObject data (`BFDClothingDataSO`)
- `com.kiddopia.particleimage` (git@github.com:Kiddopia/unity_packages.git) - Custom particle system for VFX effects
- `com.unity.2d.animation` 9.2.1 - Sprite Library for ethnicity-based character sprite swapping
- `com.unity.textmeshpro` 3.0.9 - Advanced text rendering
- `com.unity.addressables` 1.27.0 - Addressable asset system (used by localization)

**Development:**
- `com.coplaydev.unity-mcp` (https://github.com/CoplayDev/unity-mcp.git) - Unity MCP integration (development/AI tooling)
- `com.unity.nuget.newtonsoft-json` 3.2.1 - JSON serialization (transitive dependency via localization/MCP)

**Editor Tools:**
- ImageMagick CLI (`/usr/local/bin/magick` or `/opt/homebrew/bin/magick`) - Required for AI Content Pipeline PSD layer extraction

## Configuration

**Environment:**
- No .env files or external environment configuration
- Conditional compilation: `#if KIDDOPIA` for Kiddopia-specific features (monetization, analytics)
- Free vs. paid user state: `BFDConstants.isFreeUser` (runtime boolean, no env var)

**Build:**
- Assembly definitions: `Assets/com.paperboatapps.barbiefashiondesigner/BarbieFashionDesigner.asmdef` (main game), `Assets/Tests/Editor/BFD.Tests.Editor.asmdef` (unit tests)
- Build settings: `ProjectSettings/EditorBuildSettings.asset` (7 production scenes)
- Asset bundles: Configured via custom editor tool **Tools > Execute Set Bundle Name** (`Assets/Editor/ExecuteSetBundleNameWindow.cs`)

**Game Configuration:**
- `Assets/StreamingAssets/bfd_timing_config.json` - Animation delays, wait times, duration values
- `Assets/StreamingAssets/bfd_gameplay_config.json` - Probabilities (random outfit chances), pool sizes (UI button pools), gameplay counts
- Loaded once at startup via `BFDGameConfig.Instance` with Resources fallback for Android APK

**Persistence:**
- `Application.persistentDataPath/bfd_save.json` - Player preferences (deferred save pattern via `BFDJsonPersistence`)
- `Application.persistentDataPath/BarbieFashionDesigner_Scrapbook/` - Scrapbook photos (PNG files via `File.WriteAllBytes`)

## Platform Requirements

**Development:**
- Unity 2022.3.67f2 (exact version required)
- macOS, Windows, or Linux with Unity Editor
- Git with SSH access to Kiddopia private repos (github.com:Kiddopia/*)
- ImageMagick CLI (for AI content pipeline - optional, Hat MVP only)

**Production:**
- iOS 12.0+ (Xcode build for App Store)
- Android API 22+ (APK/AAB build)
- No server-side dependencies (standalone mobile app)

---

*Stack analysis: 2026-02-12*
