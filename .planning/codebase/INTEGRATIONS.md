# External Integrations

**Analysis Date:** 2026-02-13

## APIs & External Services

**Kiddopia Platform (Conditional #if KIDDOPIA):**
- User Service - Membership status via `User.Instance.IsMember` (determines free vs paid user)
  - SDK/Client: pblib (com.paperboatapps.pblib)
  - Auth: Managed by Kiddopia platform (no env vars in game code)
  - Integration: `BFDSplashScript.cs` line 50: `GameState.IsFreeUser = !User.Instance.IsMember`

- Theme Service - Seasonal theme management via `ThemeManager.GetCurrentTheme()`
  - SDK/Client: pblib
  - Integration: `BFDSplashScript.cs` line 53-54: loads theme-specific asset bundles

- Localization Service - Language selection via `PBLocalizationManager.Instance.GetCurrentLanguageCODE()`
  - SDK/Client: pblib
  - Integration: `BFDSplashScript.cs` line 57-58: loads locale audio bundles

- Analytics - Event tracking (assumed via pblib integration, exact API not visible in reviewed code)

**Content Delivery Network (Kiddopia):**
- ContentManager - Asset bundle delivery via `ContentManager.Instance.LoadBundle(gameName, bundleName, callback)`
  - Used for theme bundles, audio bundles, paid content
  - Integration: `BFDSplashScript.cs` lines 72-80, `Home.cs` lines 56-61

## Data Storage

**Databases:**
- None - No external database connections detected

**File Storage:**
- Local filesystem only - `Application.persistentDataPath` for all persistent data
  - Save data: `bfd_save.json` (~300 bytes of player prefs)
  - Scrapbook images: `BarbieFashionDesigner_Scrapbook/` subdirectory (PNG screenshots)
  - Location: `~/Library/Application Support/Kiddopia/BarbieFashionDesigner/` on macOS

**Caching:**
- Unity asset bundle cache (managed by `PBAssetBundleManager._Instance`)
- No external caching service (Redis, etc.)

## Authentication & Identity

**Auth Provider:**
- Kiddopia platform SSO (single sign-on via Kiddopia app)
  - Implementation: Handled externally by pblib, not in game code
  - Game receives membership status via `User.Instance.IsMember`
  - No authentication code in game scripts (parent Kiddopia app handles login)

## Monitoring & Observability

**Error Tracking:**
- Unity Debug.Log/LogError (no external crash reporting detected in reviewed code)

**Logs:**
- Unity console logging via `Debug.Log()`, `Debug.LogError()`, `print()`
- No structured logging service integration visible

**Analytics:**
- Kiddopia analytics (via pblib, exact implementation not in game scripts)
- Integration points: `BFDSplashScript.cs` line 91: `submitAnalytics: 1` in ProjectSettings

## CI/CD & Deployment

**Hosting:**
- Asset bundles: Kiddopia CDN (accessed via ContentManager, exact URL not in code)
- App distribution: iOS App Store, Google Play Store (Kiddopia publisher account)

**CI Pipeline:**
- None detected in repository
- Manual Unity builds via File > Build Settings

**Build Artifacts:**
- Asset bundles: Built to `AssetBundles/iOS/`, `AssetBundles/Android/`
- Bundle naming: `barbiefashiondesigner_free`, `barbiefashiondesigner_paid`, `bfd_[theme]_free`, `bfd_[theme]_paid`, `bfd_[locale]_audio`

## Environment Configuration

**Required env vars:**
- None - Game uses Unity PlayerSettings and Kiddopia platform configuration
- Config loaded from JSON files, not environment variables

**Secrets location:**
- Managed by Kiddopia platform (pblib handles auth tokens internally)
- No secrets stored in game code or JSON configs

## Webhooks & Callbacks

**Incoming:**
- None detected

**Outgoing:**
- None detected
- Monetization popup: `GameInfoPopup.Create(gameName.ToLower(), config, callback)` in `BFDConstants.cs` line 240-242 (pblib UI, not network webhook)

## Asset Bundle System (Internal Content Delivery)

**Bundle Loading:**
- Framework: `PBAssetBundleManager._Instance` (pblib)
- Load sources:
  - StreamingAssets: `PBAssetBundleManager._Instance.LoadBundleFromStreamingAsset(gameName, bundleName, callback)` - Used in `BFDAssetBundleLoader.cs` line 14 for base app bundle
  - CDN Path: `ContentManager.Instance.LoadBundle(gameName, bundleName, callback)` - Used for theme/locale bundles (Kiddopia CDN)
  - File Path: `PBAssetBundleManager._Instance.LoadBundleFromPath(path, gameName, bundleName, callback)` - Used in `Home.cs` line 48 for font bundle

**Base Bundles (StreamingAssets):**
- `barbiefashiondesigner_free` - Default free wearables
- `barbiefashiondesigner_paid` - Default paid wearables
- `Fonts` - Font assets

**Theme Bundles (CDN via ContentManager):**
- `bfd_halloween_free` / `bfd_halloween_paid`
- `bfd_christmas_free` / `bfd_christmas_paid`
- `bfd_easter_free` / `bfd_easter_paid` (assumed, not explicitly seen)
- `bfd_candy_free` / `bfd_candy_paid` (assumed)
- `bfd_summer_free` / `bfd_summer_paid` (assumed)
- `bfd_usindependance_free` / `bfd_usindependance_paid` (assumed)
- `bfd_backtoschool_free` / `bfd_backtoschool_paid` (assumed)

**Audio Bundles (CDN via ContentManager):**
- `bfd_english_audio`, `bfd_chinese_audio`, `bfd_german_audio`, `bfd_french_audio`, `bfd_japanese_audio`, `bfd_spanish_audio`, `bfd_portuguese_audio`, `bfd_arabic_audio`
- Voice-over loading: `BFDVOManager.cs` lines 296-314 (uses `PBAssetBundleManager._Instance.GetBundleFromLoadedList()`)

**Lazy Loading:**
- Wearable textures loaded on-demand via `PBAssetBundleManager._Instance.LoadAsset<T>(gameName, bundleName, assetPath)`
- Examples: `BFDTop_SO.cs` lines 103-127, `BFDHat_SO.cs` lines 48-55

**Bundle Platforms:**
- iOS: `AssetBundles/iOS/` (27 bundles detected)
- Android: `AssetBundles/Android/` (assumed parallel structure)

## Monetization Integration

**Free vs Paid Content:**
- Gate: `BFDConstants.isFreeUser` (set from `User.Instance.IsMember` on Kiddopia platform)
- Lock UI: `BFDItemLockManager` static methods toggle lock icons and button interactability
- Purchase prompt: `GameInfoPopup.Create()` from pblib (shows Kiddopia subscription upsell)
- Paid bundle loading: `BFDSplashScript.cs` lines 73-76 (loads `_paid` bundles only if `!GameState.IsFreeUser`)

**Item Types:**
- `BFDConstants.ItemType.Free` - Available to all users
- `BFDConstants.ItemType.Paid` - Requires Kiddopia membership
- Lock behavior: `BFDUIButton.showLockPopupOnClick` triggers `GameInfoPopup` when tapped

## Third-Party SDKs

**Spine:**
- Purpose: Skeletal animation for popup Barbie character, curtains
- Integration: `BFDPopupBarbie.cs`, `BFDCurtains.cs` (via `Spine.Unity` namespace)
- Asset format: Spine JSON skeleton data in asset bundles

**DOTween:**
- Purpose: Animation tweening (camera zoom, UI transitions, sticker handles)
- Integration: `BFDCameraScript.cs`, `BFDUILongPressController.cs`, `BFDStickersHandle.cs`, `BFDScrapbook.cs`, `BFDStickerThemeIcon.cs`
- No external service (local animation library)

**VContainer:**
- Purpose: Dependency injection framework
- Integration: 4 LifetimeScope classes (`BFDProjectScope`, `BFDGamePlayScope`, `BFDStudioScope`, `BFDScrapbookScope`)
- 43 `[Inject]` fields across 14 consumer classes
- No external service (local DI container)

---

*Integration audit: 2026-02-13*
