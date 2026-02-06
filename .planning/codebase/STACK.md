# Technology Stack

**Analysis Date:** 2026-02-06

## Languages

**Primary:**
- C# (latest .NET framework) - Game scripts, managers, UI controllers
- YAML - Asset serialization (Unity .asset files, build settings)

**Tertiary:**
- GLSL/ShaderLab - Shader graphs (com.unity.shadergraph)

## Runtime

**Environment:**
- Unity 2022.3.67f2 (LTS - Required)
- Targets: iOS (Apple) and Android (Google Play)

**Platform Details:**
- Default screen orientation: Portrait (targetDevice: 2)
- Supports both 32-bit display and standard bit depth
- Multi-threaded rendering (m_MTRendering: 1)
- 60 FPS target frame rate

## Frameworks

**Core:**
- Unity 2022.3 (Full feature set with 2D, UI, Animation, Scripting)
- DOTween (com.paperboatapps.dotween) - UI and camera animations

**Graphics & Animation:**
- Spine (com.esotericsoftware.spine.spine-unity) - Skeletal animation for popup Barbie character
- Unity 2D Animation (com.unity.2d.animation) - Sprite Library system for ethnicity-based sprite swapping
- ParticleImage (com.kiddopia.particleimage) - Custom particle rendering for effects

**UI & Localization:**
- Unity UI (com.unity.ugui) - Button controls, panels, layouts
- TextMesh Pro (com.unity.textmeshpro 3.0.9) - Advanced text rendering
- Unity Localization (com.unity.localization 1.5.4) - Multi-language support (English, Chinese, German, French, Japanese, Spanish)

**Data Serialization:**
- SerializedDictionary (ayellowpaper.serialized-dictionary) - Inspector-friendly dictionary support for ScriptableObject data

**Scene Management & Asset Bundles:**
- Unity Asset Bundle System (com.unity.modules.assetbundle) - Content delivery
- Asset Bundle Browser (com.unity.assetbundlebrowser) - Editor tool for bundle management

**Development Tools:**
- Unity Recorder (com.unity.recorder 4.0.3) - Recording playback
- IDE Support: Rider (3.0.37), Visual Studio (2.0.22), VS Code (1.2.5)

**Testing Infrastructure (not actively used):**
- Unity Test Framework (com.unity.test-framework 1.1.33) - Framework available but no tests written

## Key Dependencies

**Critical - Kiddopia Proprietary:**
- `com.paperboatapps.pblib` (git@github.com:Kiddopia/pblib_unity_src.git) - Core framework providing:
  - PBSceneManager - Scene management via stacks
  - PBAssetBundleManager - Asset bundle loading with streaming support
  - PBLocalizationManager - Language code detection
  - PBPlayerPrefs - Wrapped PlayerPrefs with key prefixing
  - PBLogger - Logging utility
  - User/ThemeManager - User membership and theme detection
  - Analytics integration
  - GameInfoPopup - Monetization UI prompts

**Animation & Rendering:**
- `com.esotericsoftware.spine.spine-unity` - Spine runtime (SkeletonGraphic component for popup character)
- `com.kiddopia.particleimage` - Custom particle system for effect rendering

**UI Enhancement:**
- `com.paperboatapps.dotween` - Animation tweening (DOTween wrapper)
- `ayellowpaper.serialized-dictionary` - SerializedDictionary<K,V> for inspector editing

**Developer Tools:**
- `com.unity.assetbundlebrowser` - Editor-only bundle inspection and organization

## Configuration

**Environment:**
- Unity Version: Hardcoded at 2022.3.67f2 (LTS)
- Build Profiles: iOS (Apple) and Android (Google Play) configured in ProjectSettings
- Portrait orientation locked with specific rotation preferences
- AudioMixer configured for music volume control (key: "music_volume")

**Conditional Compilation:**
- `#if KIDDOPIA` - Kiddopia integration (user membership, theme system, localization from parent app)
- `#if UNITY_EDITOR` - Testing mode and debug features
- `#if !KIDDOPIA` - Standalone mode (testing without Kiddopia framework)

**Build Configuration Files:**
- `ProjectSettings/ProjectSettings.asset` - Player settings (orientation, build targets, splash screen)
- `Assets/com.paperboatapps.barbiefashiondesigner/BarbieFashionDesigner.asmdef` - Assembly definition (namespace: "BarbieFashionDesigner")

## Platform Requirements

**Development:**
- Unity Editor 2022.3.x (patch version flexibility)
- Minimum 4GB RAM recommended
- IDE: Rider, Visual Studio, or VS Code compatible

**Production:**
- iOS 11+ (Apple App Store)
- Android 5.0+ (Google Play)
- 500MB+ free storage for asset bundle downloads
- Mobile device with GPU support for Spine skeletal animation

## Asset Delivery

**Asset Bundle Strategy:**
- Base bundle: `barbiefashiondesigner` (free default items) - Loaded from StreamingAssets
- Theme bundles: `bfd_[theme]_free`, `bfd_[theme]_paid` - Theme-specific clothing items
- Audio bundles: `bfd_[locale]_audio` - Per-language voice-over clips (English, Chinese, German, French, Japanese, Spanish)
- Paid bundle: `barbiefashiondesigner_paid` - Premium-only items

**Loading Pattern:**
- Synchronous base bundle load via PBAssetBundleManager from StreamingAssets at splash screen
- Asynchronous theme and audio bundles via ContentManager
- Lazy-loading of wearable textures from bundles via `BFDWearableBaseSO.LoadAssetsFromPath()`

---

*Stack analysis: 2026-02-06*
