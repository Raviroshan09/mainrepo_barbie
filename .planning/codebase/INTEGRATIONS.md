# External Integrations

**Analysis Date:** 2026-02-06

## APIs & External Services

**Kiddopia Parent App Integration:**
- User membership/subscription status via `User.Instance.IsMember` - Determines free vs paid content access
- Theme management via `ThemeManager.GetCurrentTheme()` - Returns active seasonal theme (Default, Halloween, Christmas, Easter, Candy, Summer, USIndependance, BackToSchool)
- Language detection via `PBLocalizationManager.Instance.GetCurrentLanguageCODE()` - Returns locale code (en, zh, de, fr, ja, es)
- Analytics tracking via pblib framework
- Monetization prompts via `GameInfoPopup` (pblib) - Triggered when locked items accessed by free users

**Implementation Files:**
- Conditional compilation: `#if KIDDOPIA` blocks in `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSplashScript.cs` (lines 38-52)
- User state cached in `BFDConstants.isFreeUser` (set at splash screen)
- Theme and language cached in `BFDConstants` static variables

## Data Storage

**Databases:**
- None (no backend database)

**Local Storage:**
- PlayerPrefs via `BFDPlayerPrefManager` wrapper
  - Prefix: `BarbieFashionDesigner_` (enforced through wrapper)
  - Stores: Player launch count, character selections, last theme index, theme item new-flag states
  - Location: OS-standard PlayerPrefs storage (Android SharedPreferences, iOS UserDefaults)
  - Key locations: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDPlayerPrefManager.cs`

**File Storage:**
- Scrapbook images stored locally on device
  - Path: `Application.persistentDataPath/BarbieFashionDesigner_Scrapbook/`
  - Format: PNG/JPG texture files
  - Handler: `BFDImageProvider` (singleton)
  - File I/O: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDImageProvider.cs`
  - Features: Lazy-loading of images on scroll, initial load limit configurable (default 10)

**Asset Bundle Storage:**
- StreamingAssets location for bundled content
  - Path: `Assets/StreamingAssets/`
  - Bundles: Theme-specific clothing assets, audio clips, fonts
  - Loading method: PBAssetBundleManager from StreamingAssets (synchronous base bundle, async theme/audio)

**Fonts:**
- Platform-specific fonts stored in StreamingAssets
  - iOS fonts: `Assets/StreamingAssets/Fonts/iOS/fonts/`
  - Android fonts: `Assets/StreamingAssets/Fonts/Android/`

**Caching:**
- None persistent (in-memory only during gameplay)
- Asset bundles cached by Unity's AssetBundleManager (memory-based)

## Authentication & Identity

**Auth Provider:**
- Kiddopia (parent app) - Child account system
- No direct auth; relies on parent app session

**Implementation:**
- Membership determined by `User.Instance.IsMember` at splash screen (`BFDSplashScript`)
- Free user flag: `BFDConstants.isFreeUser` boolean
- No login/logout flow (handled by parent app)
- Content gating via `BFDItemLockManager` - UI state managed by item lock status

## Monitoring & Observability

**Error Tracking:**
- Not detected (no Sentry, Crashlytics, or similar)

**Logs:**
- `PBLogger.log()` from pblib - Logs to debug console
- Usage: Asset bundle loading status, scene transitions, bundle load failures
- Examples in `BFDAssetBundleLoader.cs` line 16, `BFDSplashScript.cs` throughout

**Debug Features:**
- Testing mode flag: `BFDConstants.isTestingMode`
- Debug character spawning via test ethnicity/body type override in `BFDGameManager` (editor-only)
- Reporter GameObject for debug output (disabled in KIDDOPIA builds, shown if testing enabled)

## CI/CD & Deployment

**Hosting:**
- Apple App Store (iOS)
- Google Play Store (Android)
- No documented automated deployment pipeline

**CI Pipeline:**
- Not detected (no GitHub Actions, Jenkins, or build scripts)

**Build Process:**
- Manual via Unity Editor: File > Build Settings
- Custom editor tool: `Assets/Editor/ExecuteSetBundleNameWindow.cs` - Bulk-assigns bundle names to wearable SOs before build
- Asset bundle generation: Via Editor tools or Unity's built-in bundle builder

## Environment Configuration

**Required Variables (PlayerPrefs):**
- `BarbieFashionDesigner_LaunchCount` - Incremented each session
- `BarbieFashionDesigner_pref_lastThemeIndex` - Tracks theme for new item detection
- Theme-specific item click prefs (auto-generated per theme)

**Secrets Location:**
- No secrets required (free-to-play game, no API keys needed)
- Membership determined by parent app runtime state, not configuration

**Build Configuration:**
- Asset bundle names: Assigned via editor tool `ExecuteSetBundleNameWindow` before build
- Wearable SO paths: Saved via `WearablePathSaver` editor tool
- Thumbnails: Auto-assigned via `WearableThumbnailAssigner` editor tool

## Asset Bundle Configuration

**Bundle System:**
- Framework: Unity AssetBundleManager (com.unity.modules.assetbundle)
- Loader: PBAssetBundleManager from pblib
- Content delivery coordinator: ContentManager (pblib/ContentDelivery)

**Bundle Names & Organization:**

| Bundle Name | Contents | Load Trigger | Type |
|-------------|----------|--------------|------|
| `barbiefashiondesigner` | Free default clothing items (all ethnicities/body types) | Splash scene (synchronous) | Base |
| `bfd_default_free` | Default theme free items | Home scene (async) | Theme |
| `bfd_halloween_free` | Halloween theme free items | On theme selection | Theme |
| `bfd_halloween_paid` | Halloween theme paid items | On theme selection (if user paid) | Theme |
| `bfd_christmas_free` | Christmas theme free items | On theme selection | Theme |
| `bfd_christmas_paid` | Christmas theme paid items | On theme selection (if user paid) | Theme |
| `bfd_easter_free` | Easter theme free items | On theme selection | Theme |
| `bfd_easter_paid` | Easter theme paid items | On theme selection (if user paid) | Theme |
| `bfd_candy_free` | Candy theme free items | On theme selection | Theme |
| `bfd_candy_paid` | Candy theme paid items | On theme selection (if user paid) | Theme |
| `bfd_summer_free` | Summer theme free items | On theme selection | Theme |
| `bfd_summer_paid` | Summer theme paid items | On theme selection (if user paid) | Theme |
| `bfd_usindependance_free` | US Independence theme free items | On theme selection | Theme |
| `bfd_usindependance_paid` | US Independence theme paid items | On theme selection (if user paid) | Theme |
| `bfd_backtoschool_free` | Back to School theme free items | On theme selection | Theme |
| `bfd_backtoschool_paid` | Back to School theme paid items | On theme selection (if user paid) | Theme |
| `barbiefashiondesigner_paid` | Global paid-only items (all themes) | First time free user tries paid item | Paid |
| `bfd_english_audio` | Voice-over clips (English) | Splash scene (async) | Audio |
| `bfd_chinese_audio` | Voice-over clips (Chinese) | On language selection | Audio |
| `bfd_german_audio` | Voice-over clips (German) | On language selection | Audio |
| `bfd_french_audio` | Voice-over clips (French) | On language selection | Audio |
| `bfd_japanese_audio` | Voice-over clips (Japanese) | On language selection | Audio |
| `bfd_spanish_audio` | Voice-over clips (Spanish) | On language selection | Audio |
| `Fonts` | Platform-specific fonts (iOS/Android) | Home scene | Utility |

**Lazy Loading Pattern:**
- Wearable textures loaded on-demand from bundles when SO accessed
- Method: `BFDWearableBaseSO.LoadAssetsFromPath()`
- For clothing items (Top, Bottom, Jacket, Shoes, Hat, Glasses): Each SO contains 4 texture layers (highlight, shadow, pattern, base)
- Path structure: Asset paths stored in SO and resolved at runtime via `LoadAssetAtPath()`

**Bundle Assignment Process:**
- Editor tool: `Assets/Editor/ExecuteSetBundleNameWindow.cs` bulk-assigns bundle names to wearables before build
- Method: `SetBundleName()` in each wearable SO (e.g., `BFDBottom_SO.SetBundleName()` line 201+)
- Logic: Theme + item type → bundle name (e.g., Halloween + Free → `bfd_halloween_free`)

**Loading Code Patterns:**
- Base bundle: `PBAssetBundleManager._Instance.LoadBundleFromStreamingAsset()` (`BFDAssetBundleLoader.cs`)
- Theme/Audio bundles: `ContentManager.Instance.LoadBundle()` with callback (`BFDSplashScript.cs` lines 61, 64, 69)
- Voice bundles: Loaded in `BFDVOManager.LoadAll_AudioClips()` after bundle load completes

## Webhooks & Callbacks

**Incoming:**
- None detected

**Outgoing:**
- None detected

**Event System (Internal):**
- `BFDEventManager` - Custom event dispatcher for in-game events (character customization, item selection, UI state changes)
- Usage: Decouples managers from direct dependencies

---

*Integration audit: 2026-02-06*
