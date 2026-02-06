# Testing Patterns

**Analysis Date:** 2026-02-06

## Test Framework

**Status:** No automated test suite implemented

**Note:** Unity project includes standard test framework support (package references in manifest) but no tests are currently written or executed. The `Testing/` folder contains debug/development utilities, not test cases.

**Framework Setup:**
- Unity Test Framework (UTF) available but not configured
- NUnit support built into Unity but not used
- No test runner execution scripts or CI/CD pipeline

## Testing Folder Contents

**Location:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Testing/`

**Files:**
- `TestScript.cs` - Manual animation and texture debugging utility
- `CircularUILayout.cs` - Debug UI layout for testing circular motion
- `CharacterAnimatorSequence.cs` - Animation sequence player for debugging character animations

**Purpose:**
These are **development/debug scripts** (not unit tests). They run in-game during editor testing to validate animation playback, texture loading, and UI behavior without formal test cases.

### TestScript.cs

**Location:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Testing/TestScript.cs`

**Purpose:** Manual texture and animation iteration tool for character preview

**Pattern:**
```csharp
public class TestScript : MonoBehaviour
{
    public SpriteRenderer[] allRenderer;
    public Texture[] allTextures;
    public int texturePointer = 0;
    public Camera cam;
    public Slider slider;
    public Animator anim;
    private List<string> currentAnimations = new List<string>();
    int currentAnimationIndex;
}
```

**Key Methods:**
- `Start()` - Initializes texture array and populates available animations from `runtimeAnimatorController.animationClips`
- `Update()` - Keyboard shortcuts:
  - Space: `ChangeTexture_Next()` - cycles through texture array
  - Left Arrow: `PlayPreviousAnimation()` - cycles backward through animations
  - Right Arrow: `PlayNextAnimation()` - cycles forward through animations
- `PlayCurrentAnimation()` - Forces animation playback with `animator.Play(stateName, 0, 0f)` and immediate `animator.Update(0f)`
- Camera zoom driven by `Slider.value`: `cam.orthographicSize = Mathf.Lerp(zoom1, zoom2, slider.value)`

**Usage Pattern:**
- Drag into a test scene
- Assign SpriteRenderer array from character GameObject
- Assign texture array from character materials
- Assign Animator from character
- Press Space/Arrows in editor play mode to preview

### CircularUILayout.cs

**Location:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Testing/CircularUILayout.cs`

**Purpose:** Debug circular motion and inertia calculations for UI element layout

**Key Fields:**
```csharp
public float radius = 100f;
public float targetAngle = 0f;
public float currentAngle = 0f;
public float angularVelocity = 0f;
public float friction = 0.95f;
public float inertiaAmount = 20f;
```

**Patterns:**
- Angle interpolation: `currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * 10f)`
- Velocity damping: `angularVelocity *= friction`
- Debug logging: `Debug.Log("Velocity: " + velocity)` for motion inspection

### CharacterAnimatorSequence.cs

**Location:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Testing/CharacterAnimatorSequence.cs`

**Purpose:** Play character animation sequences for testing multi-clip animations

**Pattern:**
- Manages animation queue and playback state
- Useful for testing character response animations during customization

## Code Structure for Testing Support

While no formal tests exist, the codebase includes patterns that support testability:

### Dependency Injection via Inspector

**Pattern:** Manager classes accept SerializeField dependencies:
```csharp
public class BFDClothingHandler : MonoBehaviour
{
    public BFDClothingDataSO clothingDataSO;
    [SerializeField] SerializedDictionary<BFDConstants.CustomizableItemsEnum, zoomOffset> itemZoom_Dict_iPad;
    [SerializeField] SerializedDictionary<BFDConstants.CustomizableItemsEnum, zoomOffset> itemZoom_Dict_iPhone;
}
```

Allows assignment of test data SOs in test scenes.

### Singleton Isolation

**Pattern:** All managers expose `Instance` property, enabling scene-based testing:
```csharp
if (BFDCharacter.Instance != null)
    BFDCharacter.Instance.GetBFDBarbieAnimation().StartGameplayAnimation();
```

Test scenes can instantiate manager prefabs individually without full scene setup.

### Debug-Only Code

**Pattern:** Conditional compilation guards test logic:
```csharp
#if UNITY_EDITOR
    if (Input.GetKeyDown(KeyCode.Space))
    {
        WearRandomCloths();
    }
#endif
```

Enables keyboard shortcuts for manual testing without affecting builds.

### Manual Validation in SO Classes

**Pattern:** Editor-only methods in ScriptableObjects:
```csharp
#if UNITY_EDITOR
    public void SetBundleName()
    {
        // Asset bundle configuration
    }
    private void SetBundle(Texture tex, string bundleName)
    {
        // Texture bundle assignment
    }
#endif
```

Separates asset configuration logic from runtime code.

## Testing Best Practices Observed

### Null Checking

Defensive programming enables early failure detection:
```csharp
if (mButton == null)
{
    Debug.LogError("BFDUIButton requires a Button component.");
}

if (BFDCharacter.Instance != null)
    BFDCharacter.Instance.GetBFDBarbieAnimation().StartGameplayAnimation();
else
    Debug.Log("XXXXXXX. BFDCharacter Instance is null in BFDClothingHandler");
```

### Safe Dictionary Access

TryGetValue pattern prevents runtime errors:
```csharp
if (customizationParticles.TryGetValue(item, out ParticleSystem customizationCompleteEffect))
{
    if (customizationCompleteEffect != null)
    {
        customizationCompleteEffect.Play();
    }
}
```

### Conditional Initialization Checks

```csharp
if (!clothData_Dict.ContainsKey(bodyType))
{
    clothData_Dict[bodyType] = new List<ClothLayerData>();
}
```

## Where Tests Should Be Written

If adding automated test suite (not currently planned):

**Test Locations:**
- `Assets/Tests/Editor/` - Editor-only logic tests (EditorTests)
- `Assets/Tests/PlayMode/` - Runtime behavior tests (PlayModeTests)
- Test naming: `BFDClothingHandler_Tests.cs`, `BFDCharacter_Tests.cs`

**What to Test:**
1. **Manager Initialization**: Singleton creation and DontDestroyOnLoad behavior
2. **Data Loading**: SO asset bundle loading and null state handling
3. **Customization Logic**: Item selection, pattern application, theme switching
4. **UI State**: Panel visibility transitions, button interaction tracking
5. **Persistence**: PlayerPrefs read/write with proper key prefixes
6. **Effect Playback**: Particle system triggering at correct positions/times

**Testing Challenges:**
- Heavy MonoBehaviour dependency (managers require scene context)
- Singleton pattern prevents easy mocking (would need refactor to interfaces)
- Asset bundle loading requires runtime assets (mock bundles needed)
- Visual state testing (textures, animations) requires visual regression framework

## Manual Testing Checklist

Without automated tests, manual validation patterns:

**Character Customization:**
- [ ] Spawn Curvy and Original body types correctly
- [ ] Item selection updates character rendering
- [ ] Pattern application renders on all body parts
- [ ] Camera zoom adjusts per item type (hat, top, bottom, shoes)
- [ ] Random outfit generation uses theme mix rules

**Persistence:**
- [ ] Tutorial status saved to PlayerPrefs with correct keys
- [ ] Launch count increments on app restart
- [ ] Theme selection persists across scenes
- [ ] Scrapbook images written to persistentDataPath

**Asset Loading:**
- [ ] Default bundle loads without errors
- [ ] Theme bundles load on theme selection
- [ ] Paid bundle gates content correctly
- [ ] Bundle unloading doesn't break customization

**UI Responsiveness:**
- [ ] Button scale animations complete smoothly
- [ ] Long-press detection triggers correctly
- [ ] Panel transitions use correct sorting layers
- [ ] Lock popups show for paid items when user is free

---

*Testing analysis: 2026-02-06*

**Note:** Automate these manual checks if adding test framework. Use PlayMode tests with custom test assets.
