# Testing Patterns

**Analysis Date:** 2026-02-12

## Test Framework

**Runner:**
- NUnit 3.x (Unity Test Framework built-in)
- Config: `Assets/Tests/Editor/BFD.Tests.Editor.asmdef`

**Assertion Library:**
- NUnit classic assertions: `Assert.AreEqual`, `Assert.IsTrue`, `Assert.IsNotNull`, `Assert.IsFalse`

**Run Commands:**
```bash
# Unity Editor: Window > General > Test Runner
# CLI (Unity Batch Mode):
unity -runTests -batchmode -projectPath . -testResults results.xml
```

## Test File Organization

**Location:**
- Editor tests: `Assets/Tests/Editor/`
- No PlayMode tests detected

**Naming:**
- Test files: `BFD*Tests.cs` (e.g., `BFDPlayerPrefManagerTests.cs`, `BFDClothingHandlerTests.cs`)
- Test classes: `[TestFixture] public class BFD*Tests`

**Structure:**
```
Assets/Tests/Editor/
├── BFD.Tests.Editor.asmdef
├── BFDPlayerPrefManagerTests.cs       (11k, 304 lines)
├── BFDClothingHandlerTests.cs         (5.8k, 144 lines)
├── BFDItemLockManagerTests.cs         (11k, 256 lines)
├── BFDImageProviderTests.cs           (5.6k, 180 lines)
├── BFDConstantsTests.cs               (6.1k)
├── BFDJsonPersistenceTests.cs         (6.2k)
├── BFDGameStateTests.cs               (4.9k)
└── BFDCharacterProviderTests.cs       (5.5k)
```

**Assembly Definition:**
```json
{
    "name": "BFD.Tests.Editor",
    "rootNamespace": "BarbieFashionDesigner.Tests",
    "references": [
        "BarbieFashionDesigner",
        "UnityEngine.TestRunner",
        "UnityEditor.TestRunner"
    ],
    "includePlatforms": ["Editor"],
    "precompiledReferences": ["nunit.framework.dll"],
    "defineConstraints": ["UNITY_INCLUDE_TESTS"]
}
```

## Test Structure

**Suite Organization:**
```csharp
using NUnit.Framework;
using UnityEngine;

namespace BarbieFashionDesigner.Tests
{
    [TestFixture]
    public class BFDPlayerPrefManagerTests
    {
        [SetUp]
        public void SetUp()
        {
            BFDPlayerPrefManager.ResetForTesting();
            PlayerPrefs.DeleteAll();
        }

        [TearDown]
        public void TearDown()
        {
            BFDPlayerPrefManager.ResetForTesting();
            PlayerPrefs.DeleteAll();
        }

        [Test]
        public void SetInt_GetInt_RoundTrips()
        {
            BFDPlayerPrefManager.SetInt("testKey", 42);
            Assert.AreEqual(42, BFDPlayerPrefManager.GetInt("testKey"));
        }
    }
}
```

**Patterns:**
- `#region` sections organize test groups: `#region Int Tests`, `#region String Tests`, `#region Migration Tests`
- Descriptive test names: `SetInt_GetInt_RoundTrips`, `GetInt_DefaultValue_WhenKeyMissing`, `Migration_OnlyRunsOnce`
- One assertion per test (mostly)
- AAA pattern (Arrange-Act-Assert) implicit in short tests

## Mocking

**Framework:** Manual mocks (no Moq or NSubstitute)

**Patterns:**
```csharp
// Manual interface implementation
private class MockCharacter : IBFDCharacter
{
    public string GetName() => "MockCharacter";
    public BFDBarbieAnimation GetBFDBarbieAnimation() => null;
    // ... other interface members
}

// Usage in test
[Test]
public void SetCharacter_StoresCharacter()
{
    var mock = new MockCharacter();
    _provider.SetCharacter(mock);
    Assert.AreSame(mock, _provider.Character);
}
```

**What to Mock:**
- Interfaces: `IBFDCharacter`, `IBFDPersistenceService`
- Pure C# classes: `BFDCharacterProvider`, `BFDJsonPersistence`, `BFDGameState`

**What NOT to Mock:**
- MonoBehaviours: create actual GameObject instances (e.g., `BFDImageProvider`, `BFDClothingHandler`)
- Static managers: access directly or use reflection to reset
- ScriptableObjects: not tested in current suite

## Fixtures and Factories

**Test Data:**
```csharp
// Temporary file creation for file I/O tests
private string CreateTempPng(string fileName)
{
    Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
    tex.SetPixel(0, 0, Color.white);
    tex.Apply();
    byte[] pngData = tex.EncodeToPNG();
    Object.DestroyImmediate(tex);

    string filePath = Path.Combine(_tempDir, fileName);
    File.WriteAllBytes(filePath, pngData);
    return filePath;
}

// GameObject hierarchy creation for UI tests
private GameObject CreateClothButtonHierarchy()
{
    var parent = new GameObject("ClothButton");
    parent.AddComponent<Button>();
    parent.AddComponent<BFDUIButton>();

    var child0 = new GameObject("ThemeIcon");
    child0.transform.SetParent(parent.transform);

    var child1 = new GameObject("LockIcon");
    child1.transform.SetParent(parent.transform);

    return parent;
}
```

**Location:**
- Private helper methods in test classes
- No shared test utilities or base test classes detected

## Coverage

**Requirements:** None enforced

**Coverage by System:**
- ✅ `BFDPlayerPrefManager` — 11k lines, 13 tests (persistence, migration, tutorial flags, launch count)
- ✅ `BFDJsonPersistence` — 6.2k lines (int/string/float round-trips, save/load, migration)
- ✅ `BFDItemLockManager` — 11k lines, 14 tests (toggle lock for cloths/patterns/random outfit/stickers/changeBG)
- ✅ `BFDImageProvider` — 5.6k lines, 8 tests (default image check, sprite loading, image add)
- ✅ `BFDClothingHandler` — 5.8k lines, 7 tests (probability distribution, method existence via reflection)
- ✅ `BFDConstants` — 6.1k lines (theme, locale, ethnicity, body type properties)
- ✅ `BFDGameState` — 4.9k lines (facade delegation to BFDConstants)
- ✅ `BFDCharacterProvider` — 5.5k lines (set/clear character, null handling)

**Not Covered:**
- UI components: `BFDUIManager`, `BFDStudioManager`, `BFDUIButton`
- Managers: `BFDGameManager`, `BFDVOManager`, `BFDSoundManager`, `BFDTutorialManager`
- ScriptableObjects: `BFDWearableBaseSO`, `BFDClothingDataSO`, `BFDGameDataSO`
- Asset loading: `BFDAssetBundleLoader`, lazy texture loading
- Animation: `BFDBarbieAnimation`, `BFDCharacterBody`

**View Coverage:**
No coverage reporting configured. Manual inspection only.

## Test Types

**Unit Tests:**
- Scope: Pure C# logic (persistence, state, item locking)
- Approach: Isolated class instantiation, reflection for private field access
- Examples: `BFDPlayerPrefManagerTests`, `BFDJsonPersistenceTests`, `BFDGameStateTests`

**Integration Tests:**
- Scope: MonoBehaviour interaction with dependencies
- Approach: Create GameObject, add component, inject test data
- Examples: `BFDImageProviderTests` (file I/O + component lifecycle), `BFDItemLockManagerTests` (Button + BFDUIButton hierarchy)

**Statistical Tests:**
- Scope: Probability distribution validation for random outfit generation
- Approach: Run 10,000 iterations of Random.value checks, assert distribution within ±3%
- Example: `BFDClothingHandlerTests.RandomValue_StatisticalDistribution_HatProbability()`

**E2E Tests:**
- Not used. No scene loading or full gameplay flow tests.

## Common Patterns

**Round-Trip Tests:**
```csharp
[Test]
public void SetInt_GetInt_RoundTrips()
{
    _persistence.SetInt("key", 42);
    Assert.AreEqual(42, _persistence.GetInt("key"));
}
```

**Default Value Tests:**
```csharp
[Test]
public void GetInt_DefaultValue_WhenMissing()
{
    Assert.AreEqual(99, _persistence.GetInt("missing", 99));
}
```

**State Persistence Tests:**
```csharp
[Test]
public void Data_SurvivesResetAndReload()
{
    BFDPlayerPrefManager.SetInt("persistKey", 77);
    BFDPlayerPrefManager.FlushToDisk();

    BFDPlayerPrefManager.ResetForTesting(); // Simulate app restart

    Assert.AreEqual(77, BFDPlayerPrefManager.GetInt("persistKey"));
}
```

**Reflection-Based Testing:**
```csharp
// Access private fields for test setup
private void SetDefaultPictures(Texture2D[] textures)
{
    FieldInfo field = typeof(BFDImageProvider).GetField("defaultPictures",
        BindingFlags.NonPublic | BindingFlags.Instance);
    Assert.IsNotNull(field, "defaultPictures field should exist");
    field.SetValue(_provider, textures);
}

// Verify method existence without executing (when full execution requires scene context)
[Test]
public void WearRandomCloths_MandatoryItems_AlwaysSelected()
{
    MethodInfo method = typeof(BFDClothingHandler).GetMethod("WearRandomCloths",
        BindingFlags.Public | BindingFlags.Instance);
    Assert.IsNotNull(method, "WearRandomCloths method should exist");
}
```

**Async Testing:**
No async/await patterns. Coroutines not tested (Unity Test Framework supports `[UnityTest]` but not used).

**Error Testing:**
```csharp
[Test]
public void AddImage_NullTexture_ReturnsEarly()
{
    int initialCount = _provider.totalPicturesCount;

    LogAssert.Expect(LogType.Error, "Texture is null. Cannot add image.");
    _provider.AddImage("nullImg", "somePath", null);

    Assert.AreEqual(initialCount, _provider.totalPicturesCount);
}
```

**Statistical Testing:**
```csharp
[Test]
public void RandomValue_StatisticalDistribution_HatProbability()
{
    const int SAMPLE_SIZE = 10000;
    const float TOLERANCE = 0.03f; // ±3%

    int trueCount = 0;
    for (int i = 0; i < SAMPLE_SIZE; i++)
    {
        if (Random.value < 0.8f) trueCount++;
    }

    float ratio = (float)trueCount / SAMPLE_SIZE;
    Assert.AreEqual(0.8f, ratio, TOLERANCE,
        $"Hat probability should be ~80%, got {ratio * 100:F1}%");
}
```

## Setup/Teardown Patterns

**SetUp:**
- Reset static state: `BFDPlayerPrefManager.ResetForTesting()`
- Clear Unity PlayerPrefs: `PlayerPrefs.DeleteAll()`
- Create temp directories: `_tempDir = Path.Combine(Path.GetTempPath(), "BFD..." + Guid.NewGuid())`
- Instantiate test GameObjects: `_providerGO = new GameObject("ImageProvider")`

**TearDown:**
- Destroy GameObjects: `Object.DestroyImmediate(_providerGO)`
- Delete temp files/directories: `Directory.Delete(_tempDir, true)`
- Clear PlayerPrefs: `PlayerPrefs.DeleteAll()`
- Reset static persistence: `BFDPlayerPrefManager.ResetForTesting()`

**Pattern:**
```csharp
[SetUp]
public void SetUp()
{
    _providerGO = new GameObject("ImageProvider");
    _provider = _providerGO.AddComponent<BFDImageProvider>();
    _tempDir = Path.Combine(Path.GetTempPath(), "BFDImageProviderTests_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(_tempDir);
}

[TearDown]
public void TearDown()
{
    Object.DestroyImmediate(_providerGO);
    if (Directory.Exists(_tempDir))
        Directory.Delete(_tempDir, true);
}
```

## Test Naming Conventions

**Pattern:** `MethodName_StateUnderTest_ExpectedBehavior`

**Examples:**
- `SetInt_GetInt_RoundTrips`
- `GetInt_DefaultValue_WhenKeyMissing`
- `Migration_OnlyRunsOnce`
- `ToggleLock_Cloths_Locked_SetsLockIconActive`
- `AddImage_NullTexture_ReturnsEarly`
- `SetCharacter_Null_ClearsCharacter`

## InternalsVisibleTo Pattern

**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDPlayerPrefManager.cs`

```csharp
#if UNITY_EDITOR
[assembly: InternalsVisibleTo("BFD.Tests.Editor")]
#endif

namespace BarbieFashionDesigner
{
    public static class BFDPlayerPrefManager
    {
        // Exposes internal/private methods for testing
        internal static void ResetForTesting()
        {
            _persistence = null;
        }
    }
}
```

Allows tests to access `ResetForTesting()` without making it public API.

## Testing Challenges

**Singleton Dependencies:**
- Tests must reset static state between runs: `BFDPlayerPrefManager.ResetForTesting()`
- Global state leakage requires explicit cleanup in `TearDown`

**MonoBehaviour Lifecycle:**
- Creating GameObjects for MonoBehaviour components: `new GameObject().AddComponent<T>()`
- Must manually call lifecycle methods (Awake not auto-invoked in EditMode tests)
- Cleanup: `Object.DestroyImmediate(go)` required to prevent scene pollution

**File I/O:**
- Temp directories for scrapbook image tests
- Manual file creation: `File.WriteAllBytes(path, Texture2D.EncodeToPNG())`
- Cleanup critical to avoid test artifacts in temp directory

**Unity PlayerPrefs:**
- `PlayerPrefs.DeleteAll()` in SetUp/TearDown to ensure clean state
- Migration tests pre-populate PlayerPrefs, then verify JSON migration

**Reflection for Private Access:**
- Used when full execution requires complex scene setup
- Verifies field existence, method signatures, and internal state

## Where to Add New Tests

**Pure Logic (Unit):**
- `Assets/Tests/Editor/` with pattern `BFD*Tests.cs`
- Test static managers, facades, persistence, state

**MonoBehaviour Components (Integration):**
- Same location, but create GameObject in SetUp
- Test lifecycle interaction, Inspector field access

**ScriptableObjects (Not Covered):**
- Would require: load SOs from test resources, validate data, test LoadAssetsFromPath mocking

**PlayMode (Not Used):**
- Would go in `Assets/Tests/PlayMode/` (not yet created)
- Needed for: coroutines, animation state, scene loading, asset bundle loading

## Manual Testing (Dev Tools)

**Location:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Testing/`

These are **NOT** automated tests. They are debug utilities:

**TestScript.cs:**
- Keyboard-driven texture/animation preview tool
- Space: cycle textures, Arrow keys: cycle animations
- Used in-editor for manual character validation

**CircularUILayout.cs:**
- Debug UI circular motion and inertia calculations
- Logs velocity for motion inspection

**CharacterAnimatorSequence.cs:**
- Play character animation sequences
- Useful for testing multi-clip animations

---

*Testing analysis: 2026-02-12*
