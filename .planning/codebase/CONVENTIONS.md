# Coding Conventions

**Analysis Date:** 2026-02-06

## Naming Patterns

**Files:**
- `BFD` prefix required on all game script files: `BFDGameManager.cs`, `BFDUIManager.cs`, `BFDClothingHandler.cs`
- ScriptableObject files inherit from base: `BFDWearableBaseSO.cs` with typed variants `BFDTop_SO.cs`, `BFDBottom_SO.cs`, `BFDJacket_SO.cs`, `BFDShoes_SO.cs`, `BFDHat_SO.cs`, `BFDGlasses_SO.cs`
- Data classes follow the SO pattern: `BFDClothingDataSO.cs`, `BFDGameDataSO.cs`, `BFDColorDatabaseSO.cs`
- Manager files in: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/`
- Editor tools in `Assets/Editor/` with no BFD prefix required (separate assembly)

**Functions:**
- Private methods: `private void MethodName()` (camelCase with capital first letter in method names)
- Public methods: `public void MethodName()`
- Coroutines: `private IEnumerator MethodName_Ienum()` - suffix `_Ienum` marks coroutines in `BFDGameManager.cs`
- Getter methods: `Get_PropertyName()` (e.g., `Get_Thumbnail_Sprite()`, `GetClothData()`, `Get_VoiceOver_Length()`)
- Setter methods: `Set_PropertyName()` (e.g., `Set_Thumbnail_Sprite()`, `Set_CanAnimate()`)
- Validation methods: `Is*()` or `Can*()` return bool (e.g., `IsBodyMaskRequired()`, `CanApplyComboClr()`, `IsDefaultImageDeleted()`)
- Action methods often use verb prefixes: `Play_*()`, `Show_*()`, `Change_*()`, `Update_*()`

**Variables:**
- camelCase for local variables: `itemZoom_Dict`, `clothingDataSO`, `playerHolder`
- SerializeField privates: `[SerializeField] private BFDConstants.Ethnicity testEthnicity`
- Static properties for singletons: `public static BFDGameManager Instance { get; private set; }`
- Dictionary variables suffix `_Dict`: `itemZoom_Dict_iPad`, `clothData_Dict`, `themeSticker_Dict`
- Animation variables suffix convention: `ScaleAnimationEnum` for storing IEnumerator references
- Prefab/reference variables follow domain naming: `playerHolder`, `pointA`, `pointB`, `topsHolder`
- Structs for data: `public struct zoomOffset { public float zoomValue; public float zoomOffsetY; }`

**Types:**
- Enums in `BFDConstants.cs`: `Ethnicity`, `BodyType`, `CustomizableItemsEnum`, `ThemesEnum`, `CustomLocale`, `ItemType`, `BodyLayerType`, `SortingOrderEnum`, `SingleClickPref`
- Serializable classes: `[Serializable] public class ClothLayerData` in `BFDWearableBaseSO.cs`
- Serializable structs: `[Serializable] public struct ClothingData` in `BFDClothingDataSO.cs`

## Code Style

**Formatting:**
- No explicit linter config detected. Manual conventions observed:
- Brace style: Opening braces on same line for namespaces, classes, methods: `public class BFDGameManager : MonoBehaviour {`
- Indentation: 4 spaces (standard Unity)
- Max line length: No strict limit observed; lines up to ~100-120 chars common
- SerializeField on new line before type: `[SerializeField] private GameObject categoryPanel;`
- Header organization with `[Header("Section Name")]` to group related fields in Inspector

**Linting:**
- No .eslintrc or prettier config in project
- Code style appears manually maintained
- Consistent use of null checks: `if (Instance == null)`, `if (mButton == null)`

## Import Organization

**Order:**
1. System namespaces: `using System.Collections;`, `using System;`, `using System.Linq;`
2. UnityEngine namespaces: `using UnityEngine;`, `using UnityEngine.UI;`, `using UnityEngine.SceneManagement;`
3. Third-party namespaces: `using AYellowpaper.SerializedCollections;`, `using pblib;`, `using JetBrains.Annotations;`
4. Game namespace: `using BarbieFashionDesigner;` (or implicit when in-namespace)

**Path Aliases:**
- No path aliases used. Direct references to full namespaces.

**Assembly Definition:**
- Single assembly: `BarbieFashionDesigner.asmdef` in `Assets/com.paperboatapps.barbiefashiondesigner/`
- All runtime scripts compile to namespace `BarbieFashionDesigner`
- References external packages: pblib, serialized-collections, spine-unity, DOTween, etc.

## Error Handling

**Patterns:**
- Null checks and early returns: `if (mButton == null) { Debug.LogError("..."); return; }` in `BFDUIButton.cs`
- Null coalescing in property checks: `if (Instance == null) { Instance = this; } else { Destroy(gameObject); }`
- TryGetValue for safe dictionary access: `if (customizationParticles.TryGetValue(item, out ParticleSystem customizationCompleteEffect))` in `BFDGameManager.cs`
- Conditional initialization: `if (!clothData_Dict.ContainsKey(bodyType)) { clothData_Dict[bodyType] = new List<ClothLayerData>(); }`
- Time guards for effects: `if (Time.timeSinceLevelLoad < .5f) return;` in `BFDGameManager.cs`
- No try-catch blocks observed; relies on Debug logging for errors

## Logging

**Framework:** `Debug` class (standard Unity)

**Patterns:**
- Info logs: `Debug.Log("message")` for standard flow (e.g., `print("Deleting all child objects")`)
- Error logs: `Debug.LogError("message")` for validation failures and null checks (e.g., `Debug.LogError("BFDUIButton requires a Button component.")`)
- Warning logs: `Debug.LogWarning("message")` for non-critical issues (e.g., `Debug.LogWarning("Animation clip not found")`)
- Contextual logs: `Debug.Log($"Playing customization complete effect at " + position)`

**Logging Usage by File Type:**
- Manager: Logs on initialization, asset loading, effect playback
- SO classes: Logs in LoadAssetsFromPath/SaveAssetsPath for asset bundle debugging
- UI: Logs component validation failures
- Handlers: Logs state changes (e.g., `Debug.Log("Customization Begin")`)

**Debug-Only Logging:**
- Conditional compilation: `#if UNITY_EDITOR` guards test features in `BFDGameManager.cs` (e.g., `if (Input.GetKeyDown(KeyCode.P))`)
- PlayerPref logging in debug: `Debug.Log("SET--->" + BFDConstants.prefPrefix + key)` in `BFDPlayerPrefManager.cs` always logs

## Comments

**When to Comment:**
- Method summaries with `/// <summary>` for complex logic: `/// <summary> Does this top require a mask for the Arm Pits... </summary>` in `BFDTop_SO.cs`
- Section markers: `#region Variables`, `#region Enums`, `#region Input Methods` organize code blocks
- TODO and FIXME: Project uses `//` comments for disabled code (`// Turn on testing in BFDGameDataSO to use this`)
- Inline notes for non-obvious logic: `//free assets should be auto included in the bundle, not forcefully` in `BFDWearableBaseSO.cs`

**JSDoc/TSDoc:**
- Standard C# `/// <summary>` style used for public members in SOs and managers
- Not rigidly enforced; many public methods lack summaries
- Parameter documentation rare; return type comments missing

## Function Design

**Size:**
- Small functions common (10-20 lines typical)
- Large managers split into logical sections via `#region`
- Coroutines isolated: `IEnumerator ShowTutorial_ClickOnRandomOutfit_Ienum()` is separate from caller

**Parameters:**
- Enum-heavy: `Play_ObjectPoofEffect(Vector3 position, BFDConstants.CustomizableItemsEnum item)`
- SO references: `public BFDClothingDataSO clothingDataSO;` injected in Inspector
- No LINQ or functional patterns; imperative loops dominate (e.g., `for (int i = 0; i < totalEnums; i++)`)

**Return Values:**
- Tuple returns from SO queries: `public (Texture, Vector2) GetTopMaskAndOffset()` in `BFDClothingDataSO.cs`
- Void returns for side-effect methods (effects, UI updates)
- Bool returns for validation: `public bool IsBodyMaskRequired()`
- List/Array returns for collections: `public List<ClothLayerData> GetClothData(BFDConstants.BodyType bodyType)`

## Module Design

**Exports:**
- Public classes as MonoBehaviours (managers): `public class BFDGameManager : MonoBehaviour`
- Public ScriptableObject classes for data: `public class BFDClothingDataSO : ScriptableObject`
- Static managers exposed via `Instance` property (not as static methods)
- Private implementation of internal logic; public API for cross-manager calls

**Barrel Files:**
- Not used. Single namespace `BarbieFashionDesigner` contains all types.
- No index.cs or __init__.cs style exports.
- Direct class-to-class dependency injection via Inspector serialization

## Singleton Pattern

**Standard Implementation:**
All core systems use singleton with `DontDestroyOnLoad`:
```csharp
public static BFDGameManager Instance { get; private set; }

void Awake()
{
    if (Instance == null)
    {
        Instance = this;
    }
    else
    {
        Destroy(gameObject);
    }
}
```

Observed in: `BFDGameManager.cs`, `BFDUIManager.cs`, `BFDClothingHandler.cs`, `BFDCharacter.cs`, `BFDVOManager.cs`, `BFDSoundManager.cs`, `BFDStudioManager.cs`, `BFDPopupBarbie.cs`, `BFDItemLockManager.cs`, `BFDStickersManager.cs`

## ScriptableObject Hierarchy

**Base Class:**
`BFDWearableBaseSO` (abstract) in `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/SO/BFDWearableBaseSO.cs`
- Implements: `Get_Thumbnail_Sprite()`, `Set_Thumbnail_Sprite()`, `SaveAssetsPath()`, `LoadAssetsFromPath()`, `GetBundleName()`
- Stores: theme, itemType (Free/Paid), id, thumbnail path for bundle loading

**Derived Wearable Classes:**
- `BFDTop_SO` - Contains `SerializedDictionary<BodyType, List<ClothLayerData>>` for per-body-type layer data
- `BFDBottom_SO`, `BFDJacket_SO`, `BFDShoes_SO`, `BFDHat_SO`, `BFDGlasses_SO`
- Each overrides `LoadAssetsFromPath()` and `SaveAssetsPath()` to handle textures

**Data Classes:**
- `BFDClothingDataSO` - Aggregates all wearables per theme via `ClothingData[]` struct array with `SerializedDictionary<CustomizableItemsEnum, BFDWearableBaseSO[]>`
- `BFDGameDataSO` - Character prefab references per ethnicity/body type
- `BFDColorDatabaseSO` - Color palettes for customization
- `BFDSortingOrderConfig` - Sorting layer configuration

**Asset Bundle Integration:**
- SO classes determine bundle names via `GetBundleName()`: `barbiefashiondesigner_free`, `bfd_[theme]_free`, `bfd_[theme]_paid`
- Texture paths stored in SO and lazy-loaded via `PBAssetBundleManager._Instance.LoadAsset<T>()`

## PlayerPrefs Wrapper

**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDPlayerPrefManager.cs`

**Pattern:**
- Static class wrapping `pblib.PBPlayerPrefs`
- All keys prefixed with `BFDConstants.prefPrefix` ("BarbieFashionDesigner_")
- Constants defined for each key: `public const string pref_ClickOnTop = "BFDPref_ClickOnTop"`
- Typed setters/getters: `SetInt()`, `GetInt()`, `SetString()`, `GetString()`, `SetFloat()`, `GetFloat()`
- Specialized methods: `Get_IsTutorialShown()`, `Set_IsTutorialShown_True()`, `IncrementLaunchCount()`
- All accesses logged to Debug: `Debug.Log("SET--->" + key)`, `Debug.Log("GET--->" + key)`

## Serialization Patterns

**SerializeField:**
- Inspector exposure via `[SerializeField] private Type fieldName;` for private runtime configuration
- Example: `[SerializeField] private Button patternBtn_Prefab;` in `BFDUIManager.cs`

**SerializedDictionary:**
- Third-party package `AYellowpaper.SerializedCollections.SerializedDictionary<K, V>`
- Inspector-friendly dictionaries: `[SerializedDictionary("key label", "value label")] public SerializedDictionary<EnumType, ValueType> dict;`
- Used throughout for enum-keyed data: `itemZoom_Dict`, `clothData_Dict`, `topsPattern_Dict`, `themeSticker_Dict`

**CreateAssetMenu:**
- `[CreateAssetMenu(fileName = "Top", menuName = "Barbie Fashion Designer/Clothing/Top")]` on SO classes
- Enables right-click asset creation in Unity Editor

## Coroutine Patterns

**Invocation:**
- Time-delayed invocation: `Invoke(nameof(ShowTutorial_ClickOnRandomOutfit), .5f)` in `BFDGameManager.cs`
- Direct StartCoroutine: `StartCoroutine(ShowTutorial_ClickOnRandomOutfit_Ienum())`
- Yield patterns: `yield return null`, `yield return new WaitForSeconds(voLength)`

**Naming:**
- Coroutine methods suffixed `_Ienum`: `ShowTutorial_ClickOnRandomOutfit_Ienum()`
- Stored as field for cancellation: `private IEnumerator ScaleAnimationEnum;` in `BFDUIButton.cs` with `StopCoroutine(ScaleAnimationEnum)` to cancel

## Animation Patterns

**Reference Management:**
- Animator component cached: `Animator anim;` in test scripts
- Animation state queries: `animator.runtimeAnimatorController.animationClips`
- State playback: `animator.Play(stateName, 0, 0f)` with immediate update

**Tween Integration:**
- DOTween animations used for camera/UI: `DOTween` package integrated
- AnimationCurve evaluation: `float eval = curve.Evaluate(t)` for smooth transitions

---

*Convention analysis: 2026-02-06*
