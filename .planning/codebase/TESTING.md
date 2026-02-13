# Testing Patterns

**Analysis Date:** 2026-02-13

## Test Framework

**Runner:**
- Unity Test Runner (NUnit 3.5.0 framework)
- Config: `Assets/Tests/Editor/BFD.Tests.Editor.asmdef`

**Assertion Library:**
- NUnit `Assert` class (e.g., `Assert.AreEqual()`, `Assert.IsTrue()`, `Assert.IsNull()`)
- Unity `LogAssert` for log verification (e.g., `LogAssert.Expect(LogType.Error, "message")`)

**Run Commands:**
```bash
# Unity Test Runner GUI (in Editor)
Window > General > Test Runner

# Command line (if CI/CD existed)
unity -runTests -testPlatform EditMode -projectPath <path>
```

## Test File Organization

**Location:**
- Co-located in dedicated test directory: `Assets/Tests/Editor/`
- NOT co-located with production code (separate assembly)

**Naming:**
- Pattern: `{ClassName}Tests.cs` (e.g., `BFDPlayerPrefManagerTests.cs`, `BFDClothingHandlerTests.cs`)
- Test class name matches file name exactly
- Namespace: `BarbieFashionDesigner.Tests` (defined in asmdef `rootNamespace`)

**Structure:**
```
Assets/Tests/Editor/
├── BFD.Tests.Editor.asmdef         # Test assembly definition
├── BFDPlayerPrefManagerTests.cs    # Persistence tests (171 lines)
├── BFDClothingHandlerTests.cs      # Statistical probability tests (144 lines)
├── BFDItemLockManagerTests.cs      # UI lock manager tests (256 lines)
├── BFDImageProviderTests.cs        # Image I/O tests (180 lines)
├── BFDCharacterProviderTests.cs    # DI provider tests
├── BFDGameStateTests.cs            # State facade tests
├── BFDJsonPersistenceTests.cs      # JSON backend tests
└── BFDConstantsTests.cs            # Constants/enum tests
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
            // Reset state before each test
            BFDPlayerPrefManager.ResetForTesting();
        }

        [TearDown]
        public void TearDown()
        {
            // Cleanup after each test
            BFDPlayerPrefManager.ResetForTesting();
        }

        #region Int Tests

        [Test]
        public void SetInt_GetInt_RoundTrips()
        {
            BFDPlayerPrefManager.SetInt("testKey", 42);
            Assert.AreEqual(42, BFDPlayerPrefManager.GetInt("testKey"));
        }

        #endregion
    }
}
```

**Patterns:**
- `[TestFixture]` attribute on test class
- `[SetUp]` runs before each test (state reset, temp directory creation)
- `[TearDown]` runs after each test (cleanup, file deletion)
- `#region` blocks group related tests (e.g., `#region Int Tests`, `#region Migration Tests`)
- Descriptive test names follow pattern: `MethodName_Scenario_ExpectedBehavior` (e.g., `GetInt_DefaultValue_WhenKeyMissing()`)

## Mocking

**Framework:** Reflection-based testing (no mocking library)

**Patterns:**
```csharp
// Reflection to access private fields
private void SetDefaultPictures(Texture2D[] textures)
{
    FieldInfo field = typeof(BFDImageProvider).GetField("defaultPictures",
        BindingFlags.NonPublic | BindingFlags.Instance);
    Assert.IsNotNull(field, "defaultPictures field should exist");
    field.SetValue(_provider, textures);
}

// Manual GameObject creation for Unity components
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

**What to Mock:**
- ScriptableObjects: created via `new Texture2D(1, 1)` for minimal test fixtures
- GameObjects: manually constructed hierarchies for component testing (e.g., Button + BFDUIButton + children)
- Private fields: set via reflection when no public setter exists
- File I/O: use `Path.GetTempPath()` for isolated test directories

**What NOT to Mock:**
- Static utility classes (e.g., `BFDPlayerPrefManager`, `BFDItemLockManager`) — test actual implementation
- Unity MonoBehaviour lifecycle — test within Unity Test Runner context
- File system — use temp directories for real file operations

## Fixtures and Factories

**Test Data:**
```csharp
// Minimal valid PNG file (1x1 white pixel)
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

// GameObject factory with Button hierarchy
private GameObject CreateSingleChildButtonHierarchy()
{
    var parent = new GameObject("Button");
    parent.AddComponent<Button>();
    parent.AddComponent<BFDUIButton>();

    var child0 = new GameObject("LockIcon");
    child0.transform.SetParent(parent.transform);

    return parent;
}
```

**Location:**
- Fixtures defined as private helper methods within test class
- Setup logic in `[SetUp]` method (temp directories, state reset)
- No shared fixture files (each test suite is self-contained)

## Coverage

**Requirements:** None enforced (no coverage threshold)

**View Coverage:**
- Unity Test Runner shows pass/fail only (no built-in coverage tool)
- Manual inspection of critical paths tested:
  - BFDPlayerPrefManager: int/string/float getters/setters, migration, DeleteAll, tutorial flags, launch count
  - BFDClothingHandler: statistical probability distribution tests (10,000 sample runs)
  - BFDItemLockManager: all 6 `ToggleLock_*` methods (locked/unlocked states)
  - BFDImageProvider: file I/O, sprite loading, default image checks, AddImage

**Current Coverage (8 test files, 80+ test cases):**
- Persistence layer: ✅ BFDPlayerPrefManager, BFDJsonPersistence
- Core gameplay: ✅ BFDClothingHandler (statistical), ✅ BFDItemLockManager
- Image handling: ✅ BFDImageProvider
- Infrastructure: ✅ BFDGameState, BFDCharacterProvider, BFDConstants

## Test Types

**Unit Tests:**
- Scope: Single class or static utility method
- Approach: Isolated testing with minimal dependencies (e.g., `BFDPlayerPrefManagerTests` tests static methods directly)
- Example: `SetInt_GetInt_RoundTrips()` verifies round-trip int storage without touching file system (in-memory until `FlushToDisk()`)

**Integration Tests:**
- Scope: Multiple classes interacting (e.g., BFDPlayerPrefManager → BFDJsonPersistence → File I/O)
- Approach: Test with real Unity components (MonoBehaviour, GameObject, Texture2D)
- Example: `SetInt_WritesToJsonFile()` tests BFDPlayerPrefManager → BFDJsonPersistence → actual file creation
- Example: `BFDImageProviderTests.GetSprite_FromPath_ValidFile_ReturnsSprite()` tests real PNG file I/O

**E2E Tests:**
- Not used (no UI automation framework)
- Manual QA for scene-to-scene flow (Home → Ethnicity → BodyType → GamePlayMain → Studio → ScrapBook)

## Common Patterns

**Async Testing:**
```csharp
// Unity coroutines not tested in EditMode tests (PlayMode would be required)
// Tests use synchronous Unity APIs only
[Test]
public void AddImage_IncrementsTotalCount()
{
    SetDefaultPictures(new Texture2D[0]);

    int initialCount = _provider.totalPicturesCount;
    var tex = new Texture2D(1, 1);
    string imagePath = Path.Combine(_tempDir, "newImage.png");

    _provider.AddImage("newImage", imagePath, tex);

    Assert.AreEqual(initialCount + 1, _provider.totalPicturesCount);

    Object.DestroyImmediate(tex);
}
```

**Error Testing:**
```csharp
// Unity LogAssert for expected error logs
[Test]
public void AddImage_NullTexture_ReturnsEarly()
{
    SetDefaultPictures(new Texture2D[0]);

    int initialCount = _provider.totalPicturesCount;

    // Calling AddImage with null texture should log an error and return early
    LogAssert.Expect(LogType.Error, "Texture is null. Cannot add image.");
    _provider.AddImage("nullImg", "somePath", null);

    Assert.AreEqual(initialCount, _provider.totalPicturesCount,
        "Total count should not change when texture is null");
}
```

**Statistical Testing:**
```csharp
// BFDClothingHandlerTests uses large sample sizes for probability verification
[Test]
public void RandomValue_StatisticalDistribution_HatProbability()
{
    // Hat: Random.value < 0.8f → 80% chance of wearing
    int trueCount = 0;
    for (int i = 0; i < SAMPLE_SIZE; i++) // SAMPLE_SIZE = 10000
    {
        if (Random.value < 0.8f) trueCount++;
    }

    float ratio = (float)trueCount / SAMPLE_SIZE;
    Assert.AreEqual(0.8f, ratio, TOLERANCE, // TOLERANCE = 0.03f (±3%)
        $"Hat probability should be ~80%, got {ratio * 100:F1}%");
}
```

**Reflection-Based Testing:**
```csharp
// When full scene setup is impractical, verify code structure via reflection
[Test]
public void WearRandomCloths_CodePattern_HatHasRandomGuard()
{
    MethodInfo method = typeof(BFDClothingHandler).GetMethod("WearRandomCloths",
        BindingFlags.Public | BindingFlags.Instance);
    Assert.IsNotNull(method, "WearRandomCloths should be a public instance method");
    Assert.AreEqual(typeof(void), method.ReturnType, "WearRandomCloths should return void");
    Assert.AreEqual(0, method.GetParameters().Length, "WearRandomCloths should take no parameters");
}
```

**Cleanup Pattern:**
```csharp
[TearDown]
public void TearDown()
{
    // Always destroy created Unity Objects to prevent memory leaks
    Object.DestroyImmediate(_providerGO);

    // Clean up temp files/directories
    if (Directory.Exists(_tempDir))
    {
        Directory.Delete(_tempDir, true);
    }
}
```

**State Reset Pattern:**
```csharp
[SetUp]
public void SetUp()
{
    // Reset the static persistence instance so each test gets a fresh start
    BFDPlayerPrefManager.ResetForTesting();

    // Clean up any leftover JSON file from previous test runs
    string jsonPath = Path.Combine(Application.persistentDataPath, "bfd_save.json");
    if (File.Exists(jsonPath))
        File.Delete(jsonPath);

    // Clear PlayerPrefs to ensure clean migration state
    PlayerPrefs.DeleteAll();
}
```

**Migration Testing Pattern:**
```csharp
[Test]
public void Migration_OnlyRunsOnce()
{
    // Pre-populate PlayerPrefs (simulating pre-migration build)
    string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_LaunchCount;
    PlayerPrefs.SetInt(fullKey, 5);
    PlayerPrefs.Save();

    // First access triggers migration
    BFDPlayerPrefManager.GetLaunchCount();

    // Modify PlayerPrefs after migration
    PlayerPrefs.SetInt(fullKey, 999);
    PlayerPrefs.Save();

    // Reset instance (simulates app restart) — should reload from JSON, not re-migrate
    BFDPlayerPrefManager.ResetForTesting();
    int launchCount = BFDPlayerPrefManager.GetLaunchCount();
    Assert.AreEqual(5, launchCount, "Should read from JSON (5), not re-migrate from PlayerPrefs (999)");
}
```

## Test Assembly Configuration

**`Assets/Tests/Editor/BFD.Tests.Editor.asmdef`:**
```json
{
    "name": "BFD.Tests.Editor",
    "rootNamespace": "BarbieFashionDesigner.Tests",
    "references": [
        "BarbieFashionDesigner",
        "UnityEngine.TestRunner",
        "UnityEditor.TestRunner"
    ],
    "includePlatforms": [
        "Editor"
    ],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": true,
    "precompiledReferences": [
        "nunit.framework.dll"
    ],
    "autoReferenced": false,
    "defineConstraints": [
        "UNITY_INCLUDE_TESTS"
    ],
    "versionDefines": [],
    "noEngineReferences": false
}
```

**Key Settings:**
- `includePlatforms: ["Editor"]` — tests run in Unity Editor only (EditMode tests)
- `references: ["BarbieFashionDesigner"]` — access to production assembly
- `precompiledReferences: ["nunit.framework.dll"]` — NUnit framework
- `defineConstraints: ["UNITY_INCLUDE_TESTS"]` — conditional compilation for test-only code

## Testing Anti-Patterns to Avoid

**Singleton Dependency Hell:**
- Problem: Tests that rely on complex singleton setup fail when singleton Instance is null
- Solution: Tests use static utility classes directly (e.g., `BFDPlayerPrefManager` has no Instance property)
- Solution: Tests inject public `ResetForTesting()` methods to reset static state

**Shared State Between Tests:**
- Problem: Tests fail when run in different order due to static state pollution
- Solution: `[SetUp]` resets ALL state (static singletons, PlayerPrefs, file system)
- Solution: Each test creates isolated temp directories (`Path.GetTempPath() + Guid.NewGuid()`)

**Testing Implementation Instead of Behavior:**
- Problem: Statistical tests for `WearRandomCloths()` would require full scene setup (singletons, ScriptableObjects, character instances)
- Solution: Test the probability distribution of `Random.value < threshold` instead of the full method
- Solution: Use reflection to verify method signatures exist without full execution

**Leaking Unity Objects:**
- Problem: Created GameObjects/Textures persist between tests, causing "Leaked X allocations" warnings
- Solution: Always call `Object.DestroyImmediate()` in `[TearDown]` for all created Unity objects

---

*Testing analysis: 2026-02-13*
