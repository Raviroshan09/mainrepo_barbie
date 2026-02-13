# Coding Conventions

**Analysis Date:** 2026-02-13

## Naming Patterns

**Files:**
- C# classes: `BFD` prefix + PascalCase (e.g., `BFDGameManager.cs`, `BFDClothingHandler.cs`)
- ScriptableObjects: `BFD` prefix + descriptor + `_SO` suffix (e.g., `BFDWearableBaseSO.cs`, `BFDTop_SO.cs`, `BFDTopPattern_SO.cs`)
- Editor tools: descriptive PascalCase (e.g., `ExecuteSetBundleNameWindow.cs`, `WearableThumbnailAssigner.cs`)
- Interfaces: `IBFD` prefix + service/behavior name (e.g., `IBFDSoundService`, `IBFDClothingHandler`, `IBFDGameState`)
- Tests: class name + `Tests` suffix (e.g., `BFDPlayerPrefManagerTests.cs`, `BFDClothingHandlerTests.cs`)

**Functions:**
- Public methods: PascalCase (e.g., `WearRandomCloths()`, `Customize_ItemFn()`, `BackToCategory()`)
- Private methods: PascalCase (e.g., `SetupCameraZoom_Initial()`, `UpdateZoomInfo_Dict()`, `AddThemeContent()`)
- Unity callbacks: PascalCase (e.g., `Awake()`, `Start()`, `Update()`, `OnDestroy()`)
- Underscores for category separation in button handlers: `Customize_Hat()`, `Customize_Glasses()`, `ToggleLock_Cloths()`
- Private helper methods often use underscore prefix for DI-injected fields: `_popupBarbie`, `_cameraScript`

**Variables:**
- Public fields: camelCase (e.g., `isCustomizing`, `crrItemEnum`, `totalPicturesCount`)
- Private fields: camelCase with `[SerializeField]` attribute (e.g., `[SerializeField] private GameObject categoryPanel`)
- Injected fields: camelCase with underscore prefix `_` + `[Inject]` (e.g., `[Inject] private BFDPopupBarbie _popupBarbie`)
- Constants: SCREAMING_SNAKE_CASE for static public (e.g., `CURRENT_ETHNICITY`, `CURRENT_BODY_TYPE`)
- String constants: PascalCase with `Scene_` prefix (e.g., `Scene_Home`, `Scene_GamePlayMain`)
- Const string prefixes: camelCase (e.g., `prefPrefix = "BarbieFashionDesigner_"`, `gameName = "BarbieFashionDesigner"`)
- Static singleton fields: lowercase `instance` (BFDVOManager) or PascalCase `Instance` (all other managers)

**Types:**
- Enums: PascalCase with `Enum` suffix (e.g., `CustomizableItemsEnum`, `SortingOrderEnum`, `ThemesEnum`, `BodyLayerType`)
- Enum values: PascalCase (e.g., `Ethnicity.American`, `BodyType.Curvy`, `ThemesEnum.Halloween`)
- Classes: `BFD` prefix + PascalCase (e.g., `BFDGameManager`, `BFDClothingHandler`, `BFDCharacter`)
- Structs: camelCase for local, PascalCase if serialized (e.g., `zoomOffset` struct in `BFDClothingHandler`)
- Interfaces: `IBFD` prefix (e.g., `IBFDSoundService`, `IBFDVOService`, `IBFDPersistenceService`)

## Code Style

**Formatting:**
- No .editorconfig or .prettierrc in project root (only in Unity Package Cache)
- Standard Unity/C# conventions observed
- Opening braces on new line for methods/classes
- 4-space indentation (inferred from code samples)
- Single-line `if` statements without braces for simple returns or guards
- Multi-line `if/else` with braces

**Linting:**
- No ESLint (JavaScript project tool)
- `#pragma warning disable CS0612` used extensively to suppress obsolete API warnings during DI migration
- `#pragma warning restore CS0612` to re-enable warnings after obsolete code sections
- `[System.Obsolete]` attribute marks deprecated APIs with migration guidance (e.g., `"Phase 6: Use [Inject] BFDGameManager via VContainer. Instance retained for dynamic prefab components."`)

## Import Organization

**Order:**
1. System namespaces (`System`, `System.Collections`, `System.IO`, `System.Linq`, `System.Reflection`)
2. Unity namespaces (`UnityEngine`, `UnityEngine.UI`, `UnityEngine.SceneManagement`)
3. Third-party packages (`AYellowpaper.SerializedCollections`, `VContainer`, `TMPro`, `Spine.Unity`)
4. Internal packages (`pblib`, `ContentDelivery`)
5. Project namespace (`BarbieFashionDesigner` implied, rarely explicit)

**Example from `BFDClothingHandler.cs`:**
```csharp
using System.Collections;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using TMPro;
using UnityEngine;
using System;
using System.Linq;
using pblib;
using JetBrains.Annotations;
using VContainer;

namespace BarbieFashionDesigner
{
    public class BFDClothingHandler : MonoBehaviour, IBFDClothingHandler, IBFDClothingData
```

**Path Aliases:**
- No TypeScript-style path aliases
- Assembly references via `.asmdef` files (`BarbieFashionDesigner.asmdef`, `BFD.Tests.Editor.asmdef`)

## Error Handling

**Patterns:**
- Early returns with null checks (e.g., `if (character == null) { Debug.LogWarning("..."); return; }`)
- Debug logging for non-critical failures: `Debug.Log()`, `Debug.LogWarning()`, `Debug.LogError()`
- No try/catch blocks observed in core gameplay code (Unity MonoBehaviour lifecycle handles exceptions)
- Null-coalescing for dual-access fallback pattern: `_injected ?? FallbackSingleton.Instance`
- Unity null checks for destroyed objects: `if (obj != null)` (Unity's overloaded equality operator)
- Interface null checks require cast to `UnityEngine.Object` (e.g., `ch is UnityEngine.Object obj && obj != null`)

**Example from `BFDClothingHandler.cs`:**
```csharp
var character = Character;
if (character == null)
{
    Debug.LogWarning("Customize_ItemFn: Character not ready yet, ignoring.");
    return;
}
```

**Dual-Access Pattern (VContainer migration):**
```csharp
[Inject] private BFDPopupBarbie _popupBarbie;
private BFDPopupBarbie PopupBarbie => _popupBarbie != null ? _popupBarbie : BFDPopupBarbie.Instance;
```

## Logging

**Framework:** Unity `Debug` class + `print()` shorthand

**Patterns:**
- `Debug.Log()` for informational messages (e.g., `"Customization Begin"`, `"Using iPhone zoom dictionary"`)
- `Debug.LogWarning()` for recoverable issues (e.g., missing animation clips, unsupported enum values)
- `Debug.LogError()` for critical failures (e.g., missing components, asset loading failures)
- `print()` shorthand for debugging (mostly commented out in production code)
- Commented-out `//print()` statements left in for debugging (e.g., `BFDBarbieAnimation.cs` has 10+ commented logs)

**When to Log:**
- Character spawn/destroy lifecycle events
- Asset bundle loading
- Missing components or null references
- Unsupported enum/switch cases
- Configuration errors

**Example from `BFDGameManager.cs`:**
```csharp
print("Deleting all child objects of player holder");
// ...
if (GameState.CurrentBodyType == BFDConstants.BodyType.Curvy)
{
    print("Spawning Curvy Barbie");
    player = Instantiate(gameDataSO.barbie_Curvy, playerHolder);
}
```

## Comments

**When to Comment:**
- Complex logic explanations (e.g., dual-access pattern for DI migration)
- Temporal migration notes (e.g., `#pragma warning disable CS0612 // Awake runs before VContainer injection`)
- Asset bundle path calculations
- Region separators (`#region Helpers`, `#region IBFDClothingData`)
- TODO/FIXME for deferred work (minimal in codebase)

**JSDoc/TSDoc:**
- XML documentation comments (`///`) used for public APIs in infrastructure code
- Example from `BFDGameEvents.cs`:
```csharp
/// <summary>
/// Central event hub for decoupled communication between systems.
/// Uses C# events (not UnityEvents) for zero-allocation, type-safe pub/sub.
///
/// Usage pattern:
///   Publisher:  BFDGameEvents.RaiseSFX(clip);
///   Subscriber: BFDGameEvents.OnSFXRequested += HandleSFX;  (in Awake/OnEnable)
/// </summary>
```
- Minimal XML docs in MonoBehaviour game code (self-documenting method names preferred)
- Test methods use descriptive names instead of comments (e.g., `GetInt_DefaultValue_WhenKeyMissing()`)

## Function Design

**Size:**
- MonoBehaviour lifecycle methods: 10-50 lines typical
- Complex gameplay methods (e.g., `WearRandomCloths()`) can reach 70+ lines with sequential item selection
- Helper methods: 5-20 lines
- Property getters with dual-access fallback: 1-3 lines

**Parameters:**
- Favor enums over magic numbers (e.g., `BFDConstants.CustomizableItemsEnum itemsEnum`)
- Boolean flags for lock/unlock state (e.g., `ToggleLock_Cloths(GameObject btn, bool isLocked)`)
- Optional parameters with defaults (e.g., `GetRandomSO_Cloths(itemEnum, int themeIndex = -1)`)
- ScriptableObject references for data-driven behavior (e.g., `WearCloths(itemEnum, ScriptableObject so)`)

**Return Values:**
- `void` for Unity callbacks and event handlers
- Boolean for checks (e.g., `CheckIfDefaultImage(string imageName)`)
- Nullable objects for optional data (e.g., `GetSprite_FromPath()` returns `Sprite` or `null`)
- Tuples for multi-value returns (e.g., `(Texture mask, Vector2 offset) GetTopMaskAndOffset()`)
- Property getters return non-null via fallback pattern: `Property => _injected ?? Singleton.Instance`

## Module Design

**Exports:**
- Public classes/interfaces in `namespace BarbieFashionDesigner`
- Assembly boundary defined by `BarbieFashionDesigner.asmdef`
- Test assembly references main assembly via `"references": ["BarbieFashionDesigner"]`

**Barrel Files:**
- Not used (C#/.NET concept, not relevant to Unity C#)
- Namespace imports serve similar purpose

## Conditional Compilation

**Defines:**
- `#if KIDDOPIA` — Production builds with Kiddopia SDK integration (monetization, analytics)
- `#if UNITY_EDITOR` — Editor-only debugging features (e.g., spacebar for random outfit, debug reporter)
- `#if !KIDDOPIA` — Standalone builds without Kiddopia backend

**Example from `BFDGameManager.cs`:**
```csharp
#if UNITY_EDITOR
    if (BFDConstants.isTestingMode)
    {
        BFDConstants.CURRENT_ETHNICITY = testEthnicity;
        BFDConstants.CURRENT_BODY_TYPE = testBodyType;
    }
#endif

#if KIDDOPIA
    if(reporter!=null)Destroy(reporter);
#elif !KIDDOPIA
    if (reporter != null) reporter.SetActive(BFDConstants.isTestingMode);
#endif
```

## VContainer DI Patterns (feature/ai-compatible branch)

**Injection:**
- Constructor injection NOT used (Unity MonoBehaviours don't support it)
- Field injection via `[Inject]` attribute: `[Inject] private BFDPopupBarbie _popupBarbie;`
- Underscore prefix for injected fields: `_popupBarbie`, `_cameraScript`, `_gameState`

**Dual-Access Fallback:**
- Property getter checks injected field first, falls back to singleton: `private BFDPopupBarbie PopupBarbie => _popupBarbie != null ? _popupBarbie : BFDPopupBarbie.Instance;`
- Suppresses obsolete warnings with `#pragma warning disable CS0612` around fallback usage

**Obsolete Markers:**
- `[System.Obsolete("Phase 6: Use [Inject] BFDGameManager via VContainer. Instance retained for dynamic prefab components.")]`
- 8 managers marked obsolete: BFDGameManager, BFDUIManager, BFDStudioManager, BFDTutorialManager, BFDCameraScript, BFDClothingHandler, BFDCharacter, BFDVOManager
- BFDSoundManager.Instance NOT marked obsolete (23+ AudioClip field accesses for `BFDGameEvents.RaiseSFX(clip)`)

**Scopes:**
- `BFDProjectScope` (DontDestroyOnLoad) — audio, persistence, config services
- `BFDGamePlayScope` — gameplay managers (spawned in GamePlayMain scene)
- `BFDStudioScope` — photo studio managers
- `BFDScrapbookScope` — scrapbook scene context

## Unity-Specific Conventions

**Serialization:**
- `[SerializeField]` for private fields exposed in Inspector (e.g., `[SerializeField] private GameObject categoryPanel`)
- `[HideInInspector]` for public fields not shown in Inspector (e.g., asset paths set by editor tools)
- `[Header("Section")]` for Inspector organization (e.g., `[Header("Particle Effects")]`)
- `[Space]` for visual separation in Inspector
- SerializedDictionary from `AYellowpaper.SerializedCollections` for Inspector-editable dictionaries

**DontDestroyOnLoad:**
- Applied in singleton `Awake()` for persistent managers: `DontDestroyOnLoad(gameObject);`
- BFDCharacter applies to parent holder: `DontDestroyOnLoad(parentHolder);` (non-standard pattern)

**Coroutines:**
- `IEnumerator` return type for coroutines
- `yield return null` for single-frame wait
- `yield return new WaitForSeconds()` for timed delays
- `StartCoroutine()` to launch, `StopCoroutine()` to cancel

---

*Convention analysis: 2026-02-13*
