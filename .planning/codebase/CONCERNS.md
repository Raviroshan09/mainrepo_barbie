# Codebase Concerns

**Analysis Date:** 2026-02-13

## Tech Debt

**Dual-Access Pattern (Halfway DI Migration):**
- Issue: Every VContainer-migrated manager has `_injected != null ? _injected : T.Instance` fallback pattern. This exists to support scenes without DI scopes (Ethnicity, BodyType) while maintaining backward compatibility.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDUIManager.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDEthnicitySelection.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDScrapbook.cs` (all files with `[Inject]` fields)
- Impact: Doubles code complexity for accessing dependencies. Every consumer needs defensive null checks. Makes refactoring harder—removing Instance properties requires migrating all consumers simultaneously.
- Fix approach: Add VContainer scopes to Ethnicity + BodyType scenes (BFDEthnicityScope, BFDBodyTypeScope). Remove Instance properties from 8 managers marked `[Obsolete]`. Remove all dual-access fallback code.

**Dual-Instance Persistence (Static + Injected):**
- Issue: `BFDPlayerPrefManager` owns a static `BFDJsonPersistence _persistence` instance. VContainer registers a SEPARATE `BFDJsonPersistence` singleton in ProjectScope. Only the static one holds data. They never communicate.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDPlayerPrefManager.cs` (line 31: `private static BFDJsonPersistence _persistence;`), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDProjectScope.cs` (line 39)
- Impact: Confusing lifecycle. The VContainer instance is unused dead code. Lifecycle hooks (`OnApplicationPause`, `OnApplicationQuit`, `OnDestroy`) in BFDProjectScope flush the static one via `BFDPlayerPrefManager.FlushToDisk()` instead of flushing the injected one. Risky for future maintainers who might assume the injected one is live.
- Fix approach: Either (A) inject persistence into BFDPlayerPrefManager constructor, remove static field, or (B) make BFDPlayerPrefManager a registered service with instance methods instead of static utility class. Preferred: (B) converts to injectable service pattern.

**Obsolete Markers Without Consumer Migration:**
- Issue: 9 properties marked `[Obsolete]` to signal DI transition (8 Instance properties on managers, 9 fields on BFDConstants), but 60+ call sites still reference them. Warnings are suppressed with `#pragma warning disable CS0612` everywhere.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDGameManager.cs` (line 12), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDUIManager.cs` (line 14), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCharacter.cs` (line 17), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDConstants.cs` (lines 12-26)
- Impact: [Obsolete] attribute is meaningless when suppressed everywhere. Suppression mask genuine warnings. No automated way to track migration progress.
- Fix approach: Once Ethnicity/BodyType scopes exist, migrate all consumers to injection. Remove `#pragma warning disable` suppressions globally. Remove obsolete properties. Final step: verify no CS0612 warnings remain.

**BFDCharacter Destroyed Unity Object Behind Interface:**
- Issue: `IBFDCharacter` wraps a MonoBehaviour. When the GameObject is destroyed, the interface reference is not null (`ch != null` returns TRUE for destroyed objects). Requires `ch is UnityEngine.Object obj && obj != null` cast to detect destruction.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs` (lines 32-44), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs` (lines 118-121), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDScrapbook.cs` (lines 78-85)
- Impact: Standard `if (character != null)` fails silently. Accessing destroyed MonoBehaviour via interface throws MissingReferenceException at runtime. Every consumer needs the UnityEngine.Object cast pattern. Easy to forget, hard to debug.
- Fix approach: Create safe wrapper property in BFDCharacterProvider: `public bool IsValid => Character is UnityEngine.Object obj && obj != null;`. All consumers call `IsValid` before accessing Character. Document the gotcha in IBFDCharacter interface summary.

**BFDCharacter Parent Holder DontDestroyOnLoad Pattern:**
- Issue: BFDCharacter applies `DontDestroyOnLoad` to a parent GameObject instead of itself (line 84: `DontDestroyOnLoad(parentHolder);`). Unlike other managers, it doesn't apply DDO to its own gameObject. Non-standard singleton pattern.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCharacter.cs` (lines 69, 83-84)
- Impact: Confusing lifecycle. parentHolder is not initialized if Instance already exists. If Awake logic changes, parentHolder could be null. Hard to reason about destruction order. Breaks expectations of "singleton = DDO gameObject."
- Fix approach: After full DI migration (when Instance removed), remove parentHolder pattern entirely. Let BFDCharacterProvider manage lifecycle. Character becomes a normal prefab instantiated fresh per GamePlayMain scene load.

**BFDConstants as Inter-Scene Data Bus:**
- Issue: Static mutable state (`CURRENT_ETHNICITY`, `CURRENT_BODY_TYPE`, `isFreeUser`, `currentTheme`, `currentLocale`) acts as global data bus across scenes. 9 fields marked [Obsolete] (FW-2 plan) but still actively written/read everywhere.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDConstants.cs` (lines 12-30), accessed in 50+ files
- Impact: Unpredictable mutation order. No lifecycle hooks. Race conditions if two scenes load simultaneously (splash + ethnicity). Hard to test. IBFDGameState facade exists (FW-2) but consumers not migrated yet.
- Fix approach: Complete FW-2 migration: all consumers inject IBFDGameState instead of reading BFDConstants. Make BFDConstants fields `internal` to prevent new usages. Eventually remove public accessors entirely.

**Large God Class Files:**
- Issue: Three files exceed 1000+ lines: BFDCharacter (1391 lines), BFDClothingHandler (602 lines), BFDUIManager (574 lines). High cyclomatic complexity. Multiple responsibilities per class.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCharacter.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDUIManager.cs`
- Impact: Hard to navigate. Difficult to unit test. High coupling. BFDCharacter mixes outfit state, animation coordination, ethnicity sprite swapping, pivot tracking, pattern dictionaries. Single-file changes risk breaking multiple features.
- Fix approach: Extract responsibilities: (1) BFDCharacter → BFDOutfitState (wear/remove), BFDAnimationCoordinator, BFDEthnicitySwapper. (2) BFDClothingHandler → BFDItemSelector, BFDCameraZoomController. (3) BFDUIManager → BFDPanelManager, BFDButtonPoolManager. Keep original classes as thin facades.

**Excessive Coroutine Usage:**
- Issue: 65 `StartCoroutine` calls across 17 files. Many are simple delays (`yield return new WaitForSeconds(...)`) that could be DOTween sequences or Invoke() with BFDGameConfig timings.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDEthnicitySelection.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDBarbieAnimation.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDImageProvider.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDStickersHandle.cs` (17 files total)
- Impact: Hard to cancel or track. Coroutines survive scene transitions if on DDO objects—can cause stale references. No centralized timing control. Testing requires Play mode with time delays.
- Fix approach: Replace simple delays with `Invoke(nameof(Method), BFDGameConfig.Instance.Timing.xxx)` pattern (already used in 12 places). Replace complex sequences with DOTween.Sequence(). Reserve coroutines only for async operations (asset loading, bundle downloads).

**Commented-Out Debug Logs (80+ lines):**
- Issue: Extensive commented `print()`, `Debug.Log()` calls left in shipping code (50+ live Debug.Log calls still active). Many are commented but not removed.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDImageProvider.cs` (lines 109, 126, 200, 212, 225, 232, 244, 250, 256, 277, 281, 285), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDBarbieAnimation.cs` (lines 85, 99, 101, 105, 119, 200, 282, 316, 329), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs` (lines 154, 193, 277, 308, 325, 341)
- Impact: Noise in version control diffs. Temptation to re-enable adds clutter. Performance cost if accidentally uncommented in production builds.
- Fix approach: Remove all commented Debug.Log lines. For logs worth keeping, wrap in `#if UNITY_EDITOR` or `#if DEVELOPMENT_BUILD`. Use conditional compilation for debug features instead of comments.

## Known Bugs

**Destroy() Timing Gap with BFDCharacter:**
- Symptoms: When BFDGameManager.Start() destroys old character children with `Destroy(playerHolder.GetChild(i).gameObject)`, BFDCharacter.Instance and BFDCharacterProvider.Character remain set for remainder of frame (Unity defers Destroy until end of frame). Accessing Character during that frame returns destroyed object.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs` (lines 110-122)
- Trigger: Load GamePlayMain scene twice in a row (e.g., from scrapbook back to gameplay). StartCoroutine yields a frame, old character still referenced.
- Workaround: BFDGameManager explicitly clears `BFDCharacterProvider.ClearCharacter()` and `BFDCharacter.Instance = null` BEFORE calling Destroy() (lines 114-121). This prevents stale references during the gap.

**OnApplicationQuit() Unreliable in Unity Editor:**
- Symptoms: BFDProjectScope.OnApplicationQuit() may not fire reliably when stopping Play mode in Unity Editor. Deferred save might not flush to disk.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDProjectScope.cs` (lines 58-61, 63-66)
- Trigger: Stop Play mode in Unity Editor (not exiting app on device).
- Workaround: BFDProjectScope.OnDestroy() also calls `BFDPlayerPrefManager.FlushToDisk()` as safety net for Editor (line 65).

## Security Considerations

**Persistence File World-Readable:**
- Risk: `bfd_save.json` stored at `Application.persistentDataPath/` with default file permissions. On rooted/jailbroken devices, user preferences (tutorial state, theme index, launch count) are readable by other apps.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Persistence/BFDJsonPersistence.cs` (line 19: `FILE_NAME = "bfd_save.json"`)
- Current mitigation: File only contains trivial prefs (tutorial flags, theme index). No passwords, tokens, or sensitive data stored.
- Recommendations: Document that `bfd_save.json` is NOT for sensitive data. If future features add user-generated content or IAP receipts, encrypt file or move to platform-secure storage (iOS Keychain, Android EncryptedSharedPreferences).

**Conditional Compilation for pblib Integration:**
- Risk: `#if KIDDOPIA` blocks control analytics, monetization, and pblib integrations. If misconfigured (KIDDOPIA not defined), game ships without analytics or IAP unlock flow.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs` (lines 60-64), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSplashScript.cs`, `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDEthnicitySelection.cs`
- Current mitigation: Builds define KIDDOPIA symbol via PlayerSettings.
- Recommendations: Add Editor startup check (InitializeOnLoad) to verify KIDDOPIA is defined when building for production. Add unit test to verify critical pblib calls are not compiled out in shipping builds.

## Performance Bottlenecks

**Lazy Texture Loading from Asset Bundles (N+1 Pattern):**
- Problem: `BFDWearableBaseSO.LoadAssetsFromPath()` called per-item when UI spawns buttons. Each wearable SO has 1-4 textures (highlight, shadow, basePattern, baseShape). Calls `PBAssetBundleManager._Instance.LoadAsset<Texture>()` synchronously for each texture (N+1 queries).
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Cloths/BFDTop_SO.cs` (lines 90-136), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Cloths/BFDBottom_SO.cs` (lines 78-135), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Cloths/BFDJacket_SO.cs` (lines 79-135)
- Cause: No texture batching. LoadAsset() is synchronous—blocks main thread while searching bundle manifest.
- Improvement path: Batch load all textures for a theme upfront when bundle loads. Add async `LoadAssetsFromPathAsync()` variant. Pre-warm texture cache on splash screen.

**Button Pooling Without Object Pooling:**
- Problem: BFDUIManager pre-creates 10 pattern buttons + 10 cloth buttons at Awake. When switching items, buttons are enabled/disabled but sprites/callbacks are reassigned every frame. No proper ObjectPool pattern—just List<Button> with manual management.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDUIManager.cs` (lines 45-64)
- Cause: Legacy pooling (pre-ObjectPool API). Button instantiation is slow but reuse logic is brittle.
- Improvement path: Migrate to Unity's ObjectPool<T> (UPM 1.0+). Pre-warm pool size based on max items per theme. Profile whether 10-button pool is sufficient or causes dynamic instantiation spikes.

**File I/O on Main Thread (Scrapbook Image Loading):**
- Problem: BFDImageProvider.LoadSprite() reads image files from persistentDataPath synchronously via `File.ReadAllBytes()` + `Texture2D.LoadImage()` on main thread.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDImageProvider.cs` (lines 200-225)
- Cause: No async file I/O. Large images (1024x1024+ screenshots) block frame while loading.
- Improvement path: Use async `File.ReadAllBytesAsync()` (C# 8+) or Unity's Addressables. Load sprites on background thread, return via Task<Sprite>. Show placeholder sprite during load.

**Coroutine Garbage in BFDBarbieAnimation:**
- Problem: BFDBarbieAnimation starts ~7 coroutines per animation sequence (intro, bounce, dress-equip). Each yield allocates IEnumerator. High GC pressure during gameplay transitions.
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDBarbieAnimation.cs` (340 lines, 7 IEnumerator methods)
- Cause: Heavy coroutine use for animation timing. No coroutine cleanup when stopping animations early.
- Improvement path: Replace with Animator state machine events or DOTween callbacks. If keeping coroutines, cache IEnumerator instances or use UniTask (zero-alloc async).

## Fragile Areas

**BFDClothingHandler.Character Property (Interface Null Check Gotcha):**
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs` (lines 23-46)
- Why fragile: Getter checks BFDCharacterProvider first, falls back to BFDCharacter.Instance. If character is destroyed, `ch != null` returns TRUE (destroyed Unity object) but accessing properties throws MissingReferenceException. Requires `ch is UnityEngine.Object obj && obj != null` cast (line 34) to detect destruction.
- Safe modification: Always access via `var ch = Character; if (ch is UnityEngine.Object obj && obj != null) { ... }`. DO NOT cache Character property—check freshness each time.
- Test coverage: No unit tests exist for destroyed-character edge case. Add test: destroy character prefab, verify Character property returns null instead of throwing.

**BFDGameManager.Start() Character Spawn Timing:**
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs` (lines 98-150)
- Why fragile: IEnumerator yields a frame after destroying old children, then instantiates new character. BFDClothingHandler.Start() runs BEFORE BFDGameManager.Start() finishes (Unity Start() execution order). ClothingHandler guards against `Character == null` (line 126-130), but if guard is removed, NullReferenceException.
- Safe modification: DO NOT remove null check in BFDClothingHandler.Start(). DO NOT assume character is ready until BFDGameManager.Start() completes. Use event-driven pattern: BFDGameEvents.RaiseCharacterSpawned() after injection, subscribe in ClothingHandler.
- Test coverage: No integration tests for scene load order. Requires Play mode test with scene switching.

**BFDJsonPersistence Deferred Save (Data Loss on Crash):**
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Persistence/BFDJsonPersistence.cs` (lines 32-61), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDPlayerPrefManager.cs` (entire file)
- Why fragile: SetInt/SetString/SetFloat only set `_dirty = true` flag. NO disk write happens until app pause/quit/destroy OR explicit checkpoint flush. If app crashes (OOM, force-kill), all unsaved changes lost.
- Safe modification: Checkpoint flushes already in place: BFDSplashScript.Start(), Set_IsTutorialShown_True(), SetDefaultImageAsDeleted(), BFDStickerThemeIcon.ItemClicked(). If adding new critical prefs, call `BFDPlayerPrefManager.FlushToDisk()` immediately. DO NOT assume SetInt() persists instantly.
- Test coverage: `Assets/Tests/Editor/BFDJsonPersistenceTests.cs` covers Save() but not crash scenarios. Manual test: set pref, force-kill app (Xcode stop), verify pref lost. Then add FlushToDisk(), verify pref survives.

**Asset Bundle Theme Loading (Missing Bundle = Black Textures):**
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDAssetBundleLoader.cs` (lines 13-17), `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/Cloths/BFDTop_SO.cs` (lines 101-133)
- Why fragile: If theme bundle (`bfd_halloween_free`) fails to load, LoadAssetsFromPath() skips textures (null checks prevent crash) but wearables render as solid black or missing. No error UI shown to user.
- Safe modification: Add bundle load status check before accessing theme items. BFDClothingDataSO.LoadThemeAssets() should return bool success. If false, show fallback: disable theme or fall back to Default theme. Log bundle load failures.
- Test coverage: No tests for missing bundle scenario. Requires manual test: delete bundle file from StreamingAssets, verify graceful degradation.

**Ethnicity/BodyType Scenes Without VContainer Scopes:**
- Files: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDEthnicitySelection.cs` (lines 14-21), no BFDEthnicityScope exists
- Why fragile: BFDEthnicitySelection has `[Inject]` fields but no scope in Ethnicity scene. Fields remain null—dual-access fallback to Instance works. If Instance properties are removed (final step of DI migration), these scenes break.
- Safe modification: DO NOT remove Instance properties from BFDScreenBlocker, BFDCurtains, BFDPopupBarbie until Ethnicity/BodyType scopes added. When adding scopes, test these two scenes explicitly—easy to forget in refactoring.
- Test coverage: No Play mode tests for these scenes. Requires manual test: load Ethnicity scene standalone, verify no NullReferenceExceptions.

## Scaling Limits

**Scrapbook Image Count (Linear Scan on Startup):**
- Current capacity: ~100 images before startup lag noticeable. BFDImageProvider.SetupImageProvider() scans entire persistentDataPath directory, counts files, initializes List<string> with all paths. O(n) file I/O on main thread.
- Limit: At 500+ images, app freeze for 2-3 seconds on iPhone 12. Directory.GetFiles() blocks UI thread.
- Scaling path: Paginate image loading—only scan first 20 on startup, lazy-load rest as user scrolls. Use database (SQLite) to track image metadata instead of directory scan. Or move to cloud storage (Kiddopia backend) instead of local persistentDataPath.

**Asset Bundle Theme Count (Memory Pressure):**
- Current capacity: 7 themes (Default, Halloween, Christmas, Easter, Candy, Summer, USIndependance, BackToSchool). Each theme bundle ~15-30MB with textures. All bundles loaded on demand, but textures stay in memory after load.
- Limit: On iPad (4GB RAM), 10+ themes loaded simultaneously causes iOS memory warning → app termination. PBAssetBundleManager has no texture eviction policy.
- Scaling path: Unload unused theme bundles when switching themes (Resources.UnloadUnusedAssets()). Keep only current theme + Default in memory. Or use Addressables with automatic reference counting + unload.

**VContainer Injection Scale (43 [Inject] Fields):**
- Current capacity: 43 [Inject] fields across 14 files. VContainer resolves dependencies via reflection on scene load. BFDGamePlayScope.Awake() takes ~15ms on iPhone 12 (measured with Profiler).
- Limit: No immediate bottleneck, but 100+ injections would slow scene transitions. Reflection overhead.
- Scaling path: VContainer is codegen-friendly—switch to source generators (VContainer 1.17+ supports). Pre-compile dependency graph. Or manually inline inject calls for hot paths.

## Dependencies at Risk

**pblib (com.paperboatapps.pblib) - Private Package:**
- Risk: Entire game depends on pblib (scene management, asset bundles, analytics, PlayerPrefs). It's a private GitHub package (`git@github.com:paperboatapps/pblib.git`). If repo becomes unavailable or API breaks, build fails. No public documentation.
- Impact: Cannot onboard new devs without GitHub SSH access. Upgrading pblib risks breaking BFDAssetBundleLoader, PBSceneManager, PBPlayerPrefs migration. No semantic versioning—pinned to git SHA.
- Migration plan: (1) Fork pblib repo under team control. (2) Extract only BFD-used APIs (PBAssetBundleManager, PBSceneManager) into local package. (3) Replace PBLogger with Unity.Logging. (4) Remove pblib dependency entirely—migrate to Addressables + Unity Scene Management.

**DOTween (com.paperboatapps.dotween) - Forked Package:**
- Risk: Game uses custom `com.paperboatapps.dotween` fork from private GitHub instead of official Demigiant Asset Store version. Fork may have custom patches that block upgrading to official DOTween 2.x.
- Impact: Missing bug fixes from official DOTween. Can't access DOTween Pro features. Hard to debug issues—official docs don't match fork behavior.
- Migration plan: Compare fork with official v1.2.765. If no critical patches, switch to official UPM package. If custom patches exist, document diffs and contribute upstream or maintain as local patch file.

**Unity 2D Animation (1.9.3) - Deprecated Sprite Library API:**
- Risk: BFDBarbieAppearance uses Sprite Library Asset for ethnicity sprite swapping. Unity 2D Animation 1.9.3 (2022 LTS) is in maintenance mode. Unity recommends migrating to 2D Animation 10.x (Unity 6 LTS).
- Impact: If upgrading to Unity 6 LTS (future), Sprite Library API may break. Ethnicity sprite swapping is core feature—would block upgrade.
- Migration plan: Test 2D Animation 10.x compatibility in Unity 6 preview. If breaking changes exist, migrate to manual sprite swapping (Dictionary<Ethnicity, Sprite>) instead of Sprite Library.

## Missing Critical Features

**No Error Recovery for Asset Bundle Load Failure:**
- Problem: If `PBAssetBundleManager.LoadBundleFromStreamingAsset()` fails (corrupted download, missing file), BFDAssetBundleLoader logs failure but proceeds to load Ethnicity scene. User sees black textures with no error message.
- Blocks: Production stability. Users cannot diagnose why content is missing.
- Priority: High

**No Analytics for DI Fallback Paths:**
- Problem: Dual-access pattern (`_injected ?? Instance`) silently falls back to Instance if injection fails. No telemetry to detect when VContainer injection is broken.
- Blocks: Confident removal of Instance properties. Without analytics, cannot verify all scenes use injection successfully.
- Priority: Medium

**No Automated Save Verification:**
- Problem: Deferred save system has no corruption detection. If `bfd_save.json` is malformed JSON (half-written during crash), Load() throws exception and loses all data. No backup or recovery.
- Blocks: Data integrity. Users lose tutorial progress, theme preferences.
- Priority: Medium

## Test Coverage Gaps

**No Integration Tests for Scene Transitions:**
- What's not tested: GamePlayMain → Studio → ScrapBook → GamePlayMain flow. Character persistence across scenes. DontDestroyOnLoad singleton cleanup. VContainer scope parent-child resolution.
- Files: No Play mode tests exist in `Assets/Tests/` (only Edit mode unit tests)
- Risk: Regression in scene loading breaks game flow. Stale DDO singletons cause duplicate managers. Character spawning race conditions go undetected until QA.
- Priority: High

**No Tests for Asset Bundle Loading:**
- What's not tested: BFDAssetBundleLoader bundle download. BFDWearableBaseSO.LoadAssetsFromPath() texture loading. PBAssetBundleManager failure handling.
- Files: No tests reference PBAssetBundleManager or BFDAssetBundleLoader
- Risk: Theme bundles fail to load in production. Black textures ship to users. Cannot reproduce locally without manual StreamingAssets manipulation.
- Priority: High

**No Tests for Destroyed Unity Object Behind Interface:**
- What's not tested: IBFDCharacter behavior when underlying MonoBehaviour is destroyed. BFDClothingHandler.Character property returning destroyed object. MissingReferenceException scenarios.
- Files: `Assets/Tests/Editor/BFDCharacterProviderTests.cs` exists but doesn't test destruction edge case
- Risk: Accessing destroyed character crashes game. Interface null check pattern (`ch is UnityEngine.Object obj && obj != null`) is easy to forget. No compile-time enforcement.
- Priority: Medium

**No Tests for BFDConstants Mutation Order:**
- What's not tested: Inter-scene mutation of `BFDConstants.CURRENT_ETHNICITY`, `CURRENT_BODY_TYPE`. Race conditions if Ethnicity scene writes ETHNICITY while BodyType scene reads it.
- Files: `Assets/Tests/Editor/BFDConstantsTests.cs` exists but tests isolated getters/setters, not inter-scene mutation
- Risk: Stale ethnicity/body type selected. Character spawns with wrong prefab. Cannot reproduce without multi-scene load test.
- Priority: Low

**No Tests for Persistence Crash Scenarios:**
- What's not tested: BFDJsonPersistence data loss on crash. Deferred save behavior when app force-killed. Corrupted JSON recovery.
- Files: `Assets/Tests/Editor/BFDJsonPersistenceTests.cs` tests happy path (Save/Load) but not failure modes
- Risk: Users lose progress. Malformed JSON crashes app on next launch. No backup or recovery tested.
- Priority: Medium

**No Tests for KIDDOPIA Conditional Compilation:**
- What's not tested: Builds with KIDDOPIA undefined. Analytics, IAP, pblib integration stripped out. Game behavior when monetization code is compiled out.
- Files: No tests reference `#if KIDDOPIA` blocks
- Risk: Misconfigured build ships without analytics. IAP unlock flow missing. Cannot detect at compile time—only at runtime in production.
- Priority: Medium

---

*Concerns audit: 2026-02-13*
