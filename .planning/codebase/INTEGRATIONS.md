# External Integrations

**Analysis Date:** 2026-02-12

## APIs & External Services

**Analytics & Telemetry (pblib):**
- `PBAnalytics` - Kiddopia internal analytics service
  - SDK/Client: `com.paperboatapps.pblib` (private GitHub package)
  - Events tracked: `GAME_SELECTED_EVENT`, `GAME_EXITED_EVENT`, `SUB_GAME_SELECTED_EVENT`, `SUB_GAME_EXITED_EVENT`
  - Conditional: Only when `PBAnalytics.Instance != null` (Kiddopia builds)
  - Implementation: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDEthnicitySelection.cs` (ethnicity selection tracking)

**Logging:**
- `PBLogger` - Kiddopia internal logging service
  - Client: `com.paperboatapps.pblib`
  - Usage: Asset bundle load status, scene transitions (`BFDAssetBundleLoader.cs`)

**Scene Management:**
- `PBSceneManager` - Kiddopia internal scene loading service
  - Client: `com.paperboatapps.pblib`
  - Methods: `Push()`, `PopSceneWithTransition()`, `ReplaceScene()`
  - Implementation: Wraps Unity scene loading with transitions and stack management

**Player Preferences (legacy):**
- `PBPlayerPrefs` - Kiddopia wrapper around Unity PlayerPrefs
  - Client: `com.paperboatapps.pblib`
  - Status: Legacy (migrated to `BFDJsonPersistence` in Phase 3, only one usage remains in `BFDSplashScript.cs:141` for music setting check)

## Data Storage

**Databases:**
- None (no SQL/NoSQL databases)

**File Storage:**
- Local filesystem only (`Application.persistentDataPath`)
  - Persistence: `bfd_save.json` (300 bytes, player preferences)
  - Scrapbook: `BarbieFashionDesigner_Scrapbook/*.png` (user-captured photos)
- StreamingAssets (read-only, bundled with app)
  - Asset bundles: `barbiefashiondesigner`, `bfd_[theme]_free`, `bfd_[theme]_paid`
  - Config JSON: `bfd_timing_config.json`, `bfd_gameplay_config.json`

**Caching:**
- Unity asset bundle cache (managed by `PBAssetBundleManager`)
- Resources cache (for config JSON fallback on Android)

## Authentication & Identity

**Auth Provider:**
- None (single-player offline app, no user accounts)

**Monetization:**
- In-app purchase gating via `BFDConstants.isFreeUser` boolean
  - UI: `GameInfoPopup` (pblib) shows monetization prompt when locked items clicked
  - Lock state: `BFDItemLockManager.ToggleLock_*()` methods gate UI buttons
  - Content: `BFDWearableBaseSO.itemType` (Free/Paid enum)

## Monitoring & Observability

**Error Tracking:**
- None (no crash reporting service like Sentry/Crashlytics integrated)

**Logs:**
- Unity debug logs (`Debug.Log`, `Debug.LogError`, `Debug.LogWarning`)
- `PBLogger.log()` for pblib-integrated logging (Kiddopia builds only)

## CI/CD & Deployment

**Hosting:**
- Apple App Store (iOS distribution)
- Google Play Store (Android distribution - pending bundle ID finalization)

**CI Pipeline:**
- None (manual builds via Unity Editor **File > Build Settings**)

## Environment Configuration

**Required env vars:**
- None (no environment variables used)

**Secrets location:**
- No secrets (offline single-player app)
- App Store/Play Store signing certificates managed outside codebase

## Webhooks & Callbacks

**Incoming:**
- None

**Outgoing:**
- None

## Asset Bundle System (Internal)

**Asset Bundle Provider:**
- `PBAssetBundleManager` (pblib internal service)
  - Load path: `Application.streamingAssetsPath` (bundled with app)
  - Bundles: Base (`barbiefashiondesigner`), theme bundles (`bfd_halloween_free`, `bfd_christmas_paid`, etc.)
  - Lazy loading: Wearable textures loaded on-demand via `BFDWearableBaseSO.LoadAssetsFromPath()`
  - Implementation: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDAssetBundleLoader.cs`

## Localization System (Internal)

**Localization Provider:**
- Unity Localization Package 1.5.4 with Addressables backend
  - Supported locales: English, Chinese, German, French, Japanese, Spanish (`BFDConstants.CustomLocale` enum)
  - Voice-over bundles: Per-locale asset bundles loaded by `BFDVOManager`
  - String tables: Managed via Unity Localization editor workflow

## Platform Services (Conditional)

**Kiddopia Platform Integration:**
- Conditional compilation: `#if KIDDOPIA` gates pblib features
  - Analytics events (PBAnalytics)
  - Scene management (PBSceneManager)
  - Asset bundle loading (PBAssetBundleManager)
  - Monetization prompts (GameInfoPopup)
- Standalone builds: These services are no-op or replaced with Unity native equivalents

**Unity Services:**
- Unity Analytics (module enabled but not actively used - `com.unity.modules.unityanalytics`)
- Unity Notifications (Android/iOS push notifications - `com.unity.mobile.notifications` 2.4.2, not currently used)

---

*Integration audit: 2026-02-12*
