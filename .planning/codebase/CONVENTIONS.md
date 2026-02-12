# Coding Conventions

**Analysis Date:** 2026-02-12

## Naming Patterns

**Files:**
- All C# scripts use `BFD` prefix followed by PascalCase: `BFDGameManager.cs`, `BFDClothingHandler.cs`, `BFDPlayerPrefManager.cs`
- ScriptableObject suffixes: `*_SO.cs` (e.g., `BFDTop_SO.cs`, `BFDWearableBaseSO.cs`)
- Interface prefix: `IBFD*` (e.g., `IBFDSoundService.cs`, `IBFDClothingHandler.cs`)
- Test files: `BFD*Tests.cs` (e.g., `BFDPlayerPrefManagerTests.cs`) in `Assets/Tests/Editor/`
- Manager files in: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/`
- Editor tools in `Assets/Editor/` with no BFD prefix required (separate assembly)

**Classes:**
- Prefix all classes with `BFD`: `BFDGameManager`, `BFDUIManager`, `BFDClothingHandler`
- Interfaces: `IBFDSoundService`, `IBFDPersistenceService`, `IBFDGameState`
- ScriptableObjects: `BFDWearableBaseSO`, `BFDTop_SO`, `BFDClothingDataSO`
- Static utility classes: `BFDPlayerPrefManager`, `BFDConstants`, `BFDItemLockManager`, `BFDGameEvents`

**Functions:**
- Public methods: PascalCase (`SetupCharacter()`, `WearRandomCloths()`, `GetClothData()`)
- Private methods: PascalCase (`MigrateFromPlayerPrefs()`, `EnsureInitialized()`)
- Event handlers: PascalCase with descriptive names (`ImageDeleted()`, `Play_RandomOutfitChangeEffect()`)
- Getter methods: `Get_PropertyName()` (e.g., `Get_Thumbnail_Sprite()`, `GetClothData()`)
- Setter methods: `Set_PropertyName()` (e.g., `Set_IsTutorialShown_True()`)
- Validation methods: `Is*()` or `Can*()` return bool (e.g., `IsBodyMaskRequired()`, `CanApplyComboClr()`)
- Coroutines: suffix `_Ienum` marks coroutines in `BFDGameManager.cs` (e.g., `ShowTutorial_ClickOnRandomOutfit_Ienum()`)

**Variables:**
- Public fields: camelCase (`isCustomizing`, `crrItemEnum`, `totalPicturesCount`)
- Private fields: underscore prefix (`_persistence`, `_dirty`, `_uiManager`, `_injected`)
- Serialized fields: camelCase (`defaultPictures`, `soundManager`, `voManager`)
- Static singleton fields: PascalCase `Instance` property — EXCEPT `BFDVOManager` uses lowercase `instance`
- Dictionary variables suffix `_Dict`: `itemZoom_Dict`, `clothData_Dict`, `themeSticker_Dict`
- Structs for data: `public struct zoomOffset { public float zoomValue; public float zoomOffsetY; }`

**Constants:**
- UPPER_CASE or PascalCase depending on context
  - Unity scene names: `Scene_GamePlayMain`, `Scene_Studio` (in `BFDConstants.cs`)
  - Pref keys: `pref_ClickOnTop`, `pref_LaunchCount` (in `BFDPlayerPrefManager.cs`)
  - General constants: `prefPrefix`, `ScrapbookFolder`, `gameName` (in `BFDConstants.cs`)

**Enums:**
- Enum type names: PascalCase (`CustomizableItemsEnum`, `ThemesEnum`, `BodyType`, `Ethnicity`)
- Enum values: PascalCase (`American`, `African`, `Hat`, `Glasses`, `Default`, `Halloween`)

**Types:**
- Serializable classes: `[Serializable] public class ClothLayerData` in `BFDWearableBaseSO.cs`
- Serializable structs: `[Serializable] public struct zoomOffset`

## Code Style

**Formatting:**
- No automated formatter detected (.editorconfig, .prettierrc not present)
- Standard Unity/C# conventions observed in codebase
- Indentation: 4 spaces (tabs)
- Braces: opening brace on same line for short blocks, new line for classes/methods
- `[Header("Section Name")]` to group related fields in Inspector

**Linting:**
- No .eslintrc or similar linting config detected
- Uses Unity-native warnings
- Compiler warnings for `[Obsolete]` suppressed via `#pragma warning disable CS0612` during DI migration

**Comments:**
- XML documentation (triple-slash `///`) used extensively for public APIs
- Summary tags present on ~80 occurrences across 33 files (interfaces, managers, events)
- Example from `BFDGameEvents.cs`:
```csharp
/// <summary>
/// Central event hub for decoupled communication between systems.
/// Uses C# events (not UnityEvents) for zero-allocation, type-safe pub/sub.
///
/// Usage pattern:
///   Publisher:  BFDGameEvents.RaiseSFX(clip);
///   Subscriber: BFDGameEvents.OnSFXRequested += HandleSFX;
/// </summary>
```
- Inline comments: Double-slash `//` for logic explanations, single-line notes
- Section markers: `#region Variables`, `#region Enums`, `#region Input Methods` organize code blocks
- TODO/FIXME: No formal convention, but comments like `// Testing` or `// VFX event subscriptions` are common

## Import Organization

**Order:**
1. System namespaces (`System`, `System.Collections`, `System.IO`, `System.Reflection`)
2. Unity namespaces (`UnityEngine`, `UnityEditor`)
3. Third-party packages (`pblib`, `AYellowpaper.SerializedCollections`, `VContainer`, `VContainer.Unity`)
4. No path aliases detected

**Namespace:**
- All game code uses `namespace BarbieFashionDesigner` (defined in `BarbieFashionDesigner.asmdef`)
- Test code uses `namespace BarbieFashionDesigner.Tests` (defined in `BFD.Tests.Editor.asmdef`)

**Common imports:**
```csharp
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using pblib;
using AYellowpaper.SerializedCollections;
```

**Assembly Definition:**
- Single assembly: `BarbieFashionDesigner.asmdef` in `Assets/com.paperboatapps.barbiefashiondesigner/`
- References external packages: pblib, serialized-collections, spine-unity, DOTween, VContainer
- Test assembly: `BFD.Tests.Editor.asmdef` in `Assets/Tests/Editor/` with `rootNamespace: BarbieFashionDesigner.Tests`

## Conditional Compilation

**Directives:**
- `#if KIDDOPIA` — Kiddopia-specific features (monetization, analytics). Used in 2 files: `BFDGameManager.cs`, `BFDSplashScript.cs`
- `#if UNITY_EDITOR` — Editor-only tools, debug features. Widely used for OnValidate, SaveAssetsPath, LoadAssetsFromPath, SetBundleName
- `#elif !KIDDOPIA` — Fallback for non-Kiddopia builds

**Pattern:**
```csharp
#if KIDDOPIA
    if(reporter!=null)Destroy(reporter);
#elif !KIDDOPIA
    if (reporter != null) reporter.SetActive(BFDConstants.isTestingMode);
#endif
```

## Error Handling

**Logging:**
- Framework: Unity's `Debug.Log`, `Debug.LogError`, `Debug.LogWarning`
- 20+ occurrences across codebase (sample):
  - `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDBarbieAppearance.cs:157`: `Debug.LogError("Face prefab is null. Please assign a valid face prefab.");`
  - `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs:176`: `Debug.LogError($"Zoom value not found for {itemsEnum}, please check the 'itemZoom_Dict'");`
  - `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDImageProvider.cs:277`: `Debug.LogError("Texture is null. Cannot add image.");`

**Null Checks:**
- Early returns for null parameters:
```csharp
if (texture == null)
{
    Debug.LogError("Texture is null. Cannot add image.");
    return;
}
```
- Null-conditional operator: `?.` used frequently (`OnSFXRequested?.Invoke(clip)`)
- Unity null check pattern for destroyed MonoBehaviours:
```csharp
if (instance != null) // Unity's == null catches destroyed objects
    return instance;
```

**Try-Catch:**
- Used sparingly, primarily for migration logic:
```csharp
try
{
    MigrateFromPlayerPrefs();
}
catch (Exception e)
{
    Debug.LogError($"Migration failed: {e.Message}");
    _persistence.SetMigrated(); // Prevent re-attempts
}
```

**Unity-Specific Gotchas:**
- Interface null checks on destroyed MonoBehaviours require casting:
```csharp
// WRONG: ch != null returns TRUE for destroyed objects
// RIGHT:
if (ch is UnityEngine.Object obj && obj != null)
    return ch;
```

## Dependency Injection (VContainer)

**Injection Pattern:**
- `[Inject]` attribute on private fields (52 occurrences across 15 files)
- Dual-access fallback pattern for backward compatibility:
```csharp
[Inject] private IBFDVOService _voService;
private IBFDVOService VOService => _voService ?? (IBFDVOService)BFDVOManager.instance;
```

**Obsolete Singleton Migration:**
- 7 managers marked `[Obsolete]` on `Instance` property during DI migration:
  - `BFDGameManager`, `BFDUIManager`, `BFDStudioManager`, `BFDTutorialManager`, `BFDCameraScript`, `BFDClothingHandler`, `BFDCharacter`
- `BFDSoundManager.Instance` intentionally NOT marked obsolete (23+ consumers access AudioClip fields)
- Obsolete warnings suppressed with `#pragma warning disable CS0612` during transition

**Scopes:**
- `BFDProjectScope` (DontDestroyOnLoad) — registers `IBFDSoundService`, `IBFDVOService`, `IBFDPersistenceService`, `IBFDImageService`, `IBFDGameState`, `BFDCharacterProvider`
- `BFDGamePlayScope` — scene-specific gameplay managers
- `BFDStudioScope` — photo studio managers
- `BFDScrapbookScope` — scrapbook-specific components

**LifetimeScope Pattern:**
```csharp
protected override void Configure(IContainerBuilder builder)
{
    builder.Register<BFDJsonPersistence>(Lifetime.Singleton).As<IBFDPersistenceService>();
    builder.RegisterComponent(soundManager).As<IBFDSoundService>();
}
```

## Constants & Static State

**BFDConstants.cs:**
- Static class holding enums and cross-scene state
- `[System.Obsolete]` on fields being migrated to `IBFDGameState` facade (FW-2 work):
  - `isTestingMode`, `isFreeUser`, `CURRENT_ETHNICITY`, `CURRENT_BODY_TYPE`
- Scene name constants: `Scene_Home`, `Scene_Splash`, `Scene_Ethnicity`, etc.
- Pref prefix: `prefPrefix = "BarbieFashionDesigner_"`

**BFDPlayerPrefManager.cs:**
- Static class with persistence methods
- Key constants: `pref_ClickOnTop`, `pref_LaunchCount`, etc.
- Internal static `_persistence` field for JSON backend

## Events & Messaging

**BFDGameEvents.cs:**
- Static C# events (not UnityEvents) for zero-allocation pub/sub
- Pattern: `public static event Action<T> OnEventName;`
- Raise methods: `public static void RaiseEventName(T param) => OnEventName?.Invoke(param);`
- Cleanup: `[RuntimeInitializeOnLoadMethod]` to reset static events on domain reload
- Categories: Audio (SFX, VO), VFX (particles), Gameplay (customization open/close, item equip/remove)

**Subscription Pattern:**
```csharp
void Awake()
{
    if (Instance == null)
    {
        Instance = this;
        BFDGameEvents.OnSFXRequested += Play_SFX;
    }
}

void OnDestroy()
{
    if (Instance == this)
    {
        BFDGameEvents.OnSFXRequested -= Play_SFX;
    }
}
```

## ScriptableObject Patterns

**Inheritance:**
- Abstract base: `BFDWearableBaseSO` → concrete types: `BFDTop_SO`, `BFDBottom_SO`, `BFDJacket_SO`, `BFDShoes_SO`, `BFDHat_SO`, `BFDGlasses_SO`
- `[CreateAssetMenu]` attribute on concrete types: `[CreateAssetMenu(fileName = "Top", menuName = "Barbie Fashion Designer/Clothing/Top")]`

**Data Structure:**
- `SerializedDictionary` from `AYellowpaper.SerializedCollections` for inspector-friendly dictionaries:
```csharp
public SerializedDictionary<BFDConstants.BodyType, List<ClothLayerData>> clothData_Dict;
```

**Asset Bundle Integration:**
- `SaveAssetsPath()` — editor-only method to store asset paths in `[HideInInspector]` fields
- `LoadAssetsFromPath()` — runtime lazy-loading from asset bundles via `PBAssetBundleManager`
- `SetBundleName()` — bulk-assign bundle names via AssetImporter (editor-only)

## Unity Lifecycle

**Awake:**
- Singleton self-assignment: `Instance = this;`
- `DontDestroyOnLoad(gameObject)` for persistent managers
- VContainer scope setup: `base.Awake()` in LifetimeScope classes
- Event subscriptions (inside singleton guard to prevent duplicates)

**Start:**
- Scene-specific initialization
- Often uses `IEnumerator Start()` coroutines for async operations (character spawning, asset loading)

**OnDestroy:**
- Event unsubscription (inside `if (Instance == this)` guard)
- Static cleanup (e.g., `BFDPlayerPrefManager.FlushToDisk()`)

**OnValidate (Editor):**
- Guarded by `#if UNITY_EDITOR`
- Auto-sync data across body types: `CopyOriginalDataToAll()`

**OnApplicationPause/Quit:**
- Deferred persistence flush: `BFDPlayerPrefManager.FlushToDisk()` in `BFDProjectScope.OnApplicationPause(true)` and `OnApplicationQuit()`

## Special Conventions

**InternalsVisibleTo:**
- `BFDPlayerPrefManager.cs` uses `[assembly: InternalsVisibleTo("BFD.Tests.Editor")]` to expose internal methods for testing

**Deferred Persistence:**
- `BFDJsonPersistence` writes are in-memory only (set `_dirty` flag)
- Disk flush on `OnApplicationPause(true)`, `OnApplicationQuit()`, `OnDestroy()`
- Checkpoint flushes: `BFDPlayerPrefManager.FlushToDisk()` called at key moments (splash, tutorial complete, image delete, theme icon dismiss)

**BFDVOManager Naming Anomaly:**
- Uses lowercase `instance` instead of `Instance` for historical reasons (only manager with this pattern)

**Coroutine Patterns:**
- Invocation: `Invoke(nameof(ShowTutorial), .5f)` or `StartCoroutine(ShowTutorial_Ienum())`
- Naming: suffix `_Ienum` for coroutine methods
- Stored as field for cancellation: `private IEnumerator ScaleAnimationEnum;` with `StopCoroutine(ScaleAnimationEnum)`
- Yield patterns: `yield return null`, `yield return new WaitForSeconds(voLength)`

---

*Convention analysis: 2026-02-12*
