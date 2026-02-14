# Phase 3: Persistence Migration — Execution Plan

## Phase Goal
Replace PlayerPrefs with JSON file persistence including data migration. All player data persists in a JSON file instead of PlayerPrefs, with seamless migration of existing data on upgrade, so the persistence layer is testable, inspectable, and AI-agent-friendly. After this phase, BFDPlayerPrefManager's public API is unchanged but all reads/writes go through BFDJsonPersistence, and raw `PlayerPrefs.DeleteAll()` calls are routed through the manager.

## Requirements Covered
- **PERSIST-01**: BFDJsonPersistence reads/writes bfd_save.json at Application.persistentDataPath *(already implemented in Phase 0)*
- **PERSIST-02**: BFDPlayerPrefManager internals redirected to IBFDPersistenceService (static API surface unchanged)
- **PERSIST-03**: Data migration logic reads existing PlayerPrefs values on first launch → writes to JSON → sets migrated flag
- **PERSIST-04**: Raw PlayerPrefs.DeleteAll() calls in Home.cs and BFDTutorialManager.cs replaced with BFDPlayerPrefManager.DeleteAll()
- **PERSIST-05**: Tutorial flags persist correctly (show on first launch, don't repeat on second launch)
- **PERSIST-06**: Launch count increments correctly across relaunches
- **PERSIST-07**: Scrapbook photo deletion flags persist correctly across relaunches
- **PERSIST-08**: Theme selection persists correctly across relaunches
- **QUALITY-01**: Zero new Unity console errors or warnings
- **QUALITY-02**: All 7 scenes play identically
- **QUALITY-05**: Phase 1 unit tests still pass with zero failures (after updating for JSON backend)

## Branch Strategy
- Branch: `feature/ai-compatible-refactor-phase-3-persistence` off `feature/ai-compatible`
- Merge back to `feature/ai-compatible` after all verification passes

---

## PlayerPrefs Key Inventory

### Known Static Keys (via BFDPlayerPrefManager constants)

All keys are stored with the prefix `BarbieFashionDesigner_` prepended by BFDPlayerPrefManager before calling PBPlayerPrefs. The full key as stored in PlayerPrefs is shown below.

| # | Full PlayerPrefs Key | Type | Purpose | Source Constant |
|---|---------------------|------|---------|-----------------|
| 1 | `BarbieFashionDesigner_BFDPref_ClickOnTop` | int (0/1) | Tutorial: clicked on tops category | `pref_ClickOnTop` |
| 2 | `BarbieFashionDesigner_BFDPref_ClickOnColorPellet` | int (0/1) | Tutorial: clicked on color palette | `pref_ClickOnColorPellet` |
| 3 | `BarbieFashionDesigner_BFDPref_ClickOnPattern` | int (0/1) | Tutorial: clicked on pattern | `pref_ClickOnPattern` |
| 4 | `BarbieFashionDesigner_BFDPref_ClickOnChangeBGInStudio` | int (0/1) | Tutorial: clicked change BG in studio | `pref_ClickOnChangeBGInStudio` |
| 5 | `BarbieFashionDesigner_BFDPref_DontForgotToSave_Studio` | int (0/1) | Tutorial: save reminder in studio | `pref_DontForgotToSave_Studio` |
| 6 | `BarbieFashionDesigner_BFDPref_ClickOnRandomOutfit` | int (0/1) | Tutorial: clicked random outfit (2nd launch) | `pref_ClickOnRandomOutfit` |
| 7 | `BarbieFashionDesigner_BFDPref_LaunchCount` | int | App launch counter | `pref_LaunchCount` |
| 8 | `BarbieFashionDesigner_BFDPref_lastThemeIndex` | int | Last active theme index | `pref_lastThemeIndex` |

### Dynamic Keys (constructed at runtime)

| Pattern | Full PlayerPrefs Key | Type | Purpose | Callers |
|---------|---------------------|------|---------|---------|
| Image deletion | `BarbieFashionDesigner_BFDPref_IsDefaultImageDeleted{imageName}` | int (0/1) | Per-image deletion flag | BFDImageProvider.cs:155 (read), BFDScrapbook.cs:213 (write) |
| SingleClickPref enum | `BarbieFashionDesigner_{enumName}` where enumName is one of: `Hat_SingleClick`, `Glasses_SingleClick`, `Top_SingleClick`, `Jacket_SingleClick`, `Bottom_SingleClick`, `Shoes_SingleClick` | int (0/1) | Theme item click tracking | BFDStickerThemeIcon.cs:45 (write), BFDPlayerPrefManager.ActivateThemeItemClickPrefs() (write) |

### Keys NOT to Migrate (pblib framework)

| Key | Location | Reason |
|-----|----------|--------|
| `PBSetting.MusicOn` | BFDSplashScript.cs:126 | pblib framework audio setting — accessed via `PBPlayerPrefs.GetBool()`, NOT through BFDPlayerPrefManager. This is NOT a BFD game preference and must stay in PlayerPrefs. |

---

## Plan 03-01: Redirect BFDPlayerPrefManager Internals to BFDJsonPersistence

### Goal
Replace all `PBPlayerPrefs.SetInt/GetInt/SetString/GetString/SetFloat/GetFloat` calls inside BFDPlayerPrefManager with calls to a static `BFDJsonPersistence` instance. Add a `DeleteAll()` method. Add migration logic that runs on first access. The public API of BFDPlayerPrefManager remains identical — all 20+ callers are unaffected.

### Dependencies
- Phase 0 complete (BFDJsonPersistence.cs and IBFDPersistenceService.cs exist) ✓

### Design Decisions

**1. Static BFDJsonPersistence reference (not DI)**
BFDPlayerPrefManager is a static class — it cannot use `[Inject]` or constructor injection. We add a `private static BFDJsonPersistence _persistence` field, lazy-initialized on first access via a static `EnsureInitialized()` helper. This is the simplest approach that works with the existing static API.

**2. Key storage: WITH full prefix**
Currently BFDPlayerPrefManager prepends `BFDConstants.prefPrefix` ("BarbieFashionDesigner_") before calling PBPlayerPrefs. In the JSON backend, we store keys WITH the full prefix (`BarbieFashionDesigner_BFDPref_LaunchCount`). This keeps migration as a simple 1:1 copy and ensures any code that uses the full key directly (like `Get_IsTutorialShown` and `Set_IsTutorialShown_True` which hardcode the prefix) works correctly.

**3. Migration strategy: enumerate known keys + SingleClickPref enum**
On first access, if `IsMigrated()` is false:
- Read all 8 known static keys from PBPlayerPrefs
- Read all 6 SingleClickPref enum keys from PBPlayerPrefs
- Dynamic image deletion keys (`BFDPref_IsDefaultImageDeleted{imageName}`) CANNOT be enumerated from PlayerPrefs (Unity provides no key enumeration API). These keys are only set going forward — existing image deletion state may be lost on migration. This is acceptable because image deletion flags are cosmetic (they hide default placeholder images that are already saved) and loss of this data means default images reappear briefly.
- Write all values to JSON, call `SetMigrated()`, call `Save()`

**4. Get_IsTutorialShown and Set_IsTutorialShown_True**
These methods currently bypass `SetInt`/`GetInt` and call `PBPlayerPrefs` directly with the prefix. They must be redirected to use the internal persistence instance via the same `SetInt`/`GetInt` path to keep things consistent.

**5. Remove Debug.Log from SetInt/GetInt**
The existing `Debug.Log("SET--->" + ...)` and `Debug.Log("GET--->" + ...)` calls in SetInt/GetInt are debugging leftovers. We keep them as-is to avoid scope creep — they do not affect correctness.

### File to Modify
`Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDPlayerPrefManager.cs`

### Exact Changes

#### Before (full file):
```csharp
using System.Collections;
using System.Collections.Generic;
using pblib;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public static class BFDPlayerPrefManager
    {

        public const string pref_ClickOnTop = "BFDPref_ClickOnTop";
        public const string pref_ClickOnColorPellet = "BFDPref_ClickOnColorPellet";
        public const string pref_ClickOnPattern = "BFDPref_ClickOnPattern";
        public const string pref_ClickOnChangeBGInStudio = "BFDPref_ClickOnChangeBGInStudio";
        public const string pref_DontForgotToSave_Studio = "BFDPref_DontForgotToSave_Studio";
        public const string pref_ClickOnRandomOutfit = "BFDPref_ClickOnRandomOutfit";
        public const string pref_LaunchCount = "BFDPref_LaunchCount";
        public const string pref_IsDefaultImageDeleted = "BFDPref_IsDefaultImageDeleted";



        public const string pref_lastThemeIndex = "BFDPref_lastThemeIndex";


        //Int
        public static void SetInt(string key, int value)
        {
            Debug.Log("SET--->" + BFDConstants.prefPrefix + key);

            PBPlayerPrefs.SetInt(BFDConstants.prefPrefix + key, value);
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            Debug.Log("GET--->" + BFDConstants.prefPrefix + key);
            return PBPlayerPrefs.GetInt(BFDConstants.prefPrefix + key, defaultValue);
        }


        //String
        public static void SetString(string key, string value)
        {
            PBPlayerPrefs.SetString(BFDConstants.prefPrefix + key, value);
        }

        public static string GetString(string key, string defaultValue = "")
        {
            return PBPlayerPrefs.GetString(BFDConstants.prefPrefix + key, defaultValue);
        }


        //Float
        public static void SetFloat(string key, float value)
        {
            PBPlayerPrefs.SetFloat(BFDConstants.prefPrefix + key, value);
        }

        public static float GetFloat(string key, float defaultValue = 0f)
        {
            return PBPlayerPrefs.GetFloat(BFDConstants.prefPrefix + key, defaultValue);
        }


        //Check tutorial
        public static bool Get_IsTutorialShown(string key)
        {
            if (PBPlayerPrefs.GetInt(BFDConstants.prefPrefix + key, 0) == 1)
            {
                return true;
            }
            return false;
        }
        public static void Set_IsTutorialShown_True(string key)
        {
            PBPlayerPrefs.SetInt(BFDConstants.prefPrefix + key, 1);
        }


        //Launch count
        public static void IncrementLaunchCount()
        {
            int count = GetInt(pref_LaunchCount, 0);
            count++;
            SetInt(pref_LaunchCount, count);
        }

        public static int GetLaunchCount()
        {
            return GetInt(pref_LaunchCount, 0);
        }


        //Default Image Delete Logic
        public static bool IsDefaultImageDeleted(string imageName)
        {
            return GetInt(pref_IsDefaultImageDeleted + imageName) == 1;//1 means deleted
        }

        public static void SetDefaultImageAsDeleted(string imageName)
        {
            SetInt(pref_IsDefaultImageDeleted + imageName, 1);
        }




        /// <summary>
        /// Basically whenever new theme is set in the game, then we have to show some theme icon on category items
        /// Those will be single click , once user click on it then it will be disappear
        /// enums are actually the PlayerPref keys
        /// </summary>
        public static void ActivateThemeItemClickPrefs()//Simply telling user to click on items and get rid of those theme icons
        {
            int totalEnums = System.Enum.GetNames(typeof(BFDConstants.SingleClickPref)).Length;

            for (int i = 0; i < totalEnums; i++)
            {
                BFDConstants.SingleClickPref item = (BFDConstants.SingleClickPref)i;
                SetInt(item.ToString(), 1);//1 means not clicked yet
            }
        }

    }
}
```

#### After (full file):
```csharp
using System;
using System.Collections;
using System.Collections.Generic;
using pblib;
using UnityEngine;

namespace BarbieFashionDesigner
{
    public static class BFDPlayerPrefManager
    {

        public const string pref_ClickOnTop = "BFDPref_ClickOnTop";
        public const string pref_ClickOnColorPellet = "BFDPref_ClickOnColorPellet";
        public const string pref_ClickOnPattern = "BFDPref_ClickOnPattern";
        public const string pref_ClickOnChangeBGInStudio = "BFDPref_ClickOnChangeBGInStudio";
        public const string pref_DontForgotToSave_Studio = "BFDPref_DontForgotToSave_Studio";
        public const string pref_ClickOnRandomOutfit = "BFDPref_ClickOnRandomOutfit";
        public const string pref_LaunchCount = "BFDPref_LaunchCount";
        public const string pref_IsDefaultImageDeleted = "BFDPref_IsDefaultImageDeleted";



        public const string pref_lastThemeIndex = "BFDPref_lastThemeIndex";


        private static BFDJsonPersistence _persistence;

        private static void EnsureInitialized()
        {
            if (_persistence != null) return;

            _persistence = new BFDJsonPersistence();

            if (!_persistence.IsMigrated())
            {
                MigrateFromPlayerPrefs();
            }
        }

        private static void MigrateFromPlayerPrefs()
        {
            try
            {
                // Migrate all known static keys
                string[] staticKeys = new string[]
                {
                    pref_ClickOnTop,
                    pref_ClickOnColorPellet,
                    pref_ClickOnPattern,
                    pref_ClickOnChangeBGInStudio,
                    pref_DontForgotToSave_Studio,
                    pref_ClickOnRandomOutfit,
                    pref_LaunchCount,
                    pref_lastThemeIndex
                };

                foreach (string key in staticKeys)
                {
                    string fullKey = BFDConstants.prefPrefix + key;
                    if (PBPlayerPrefs.HasKey(fullKey))
                    {
                        int value = PBPlayerPrefs.GetInt(fullKey, 0);
                        _persistence.SetInt(fullKey, value);
                    }
                }

                // Migrate SingleClickPref enum keys
                int totalEnums = Enum.GetNames(typeof(BFDConstants.SingleClickPref)).Length;
                for (int i = 0; i < totalEnums; i++)
                {
                    BFDConstants.SingleClickPref item = (BFDConstants.SingleClickPref)i;
                    string fullKey = BFDConstants.prefPrefix + item.ToString();
                    if (PBPlayerPrefs.HasKey(fullKey))
                    {
                        int value = PBPlayerPrefs.GetInt(fullKey, 0);
                        _persistence.SetInt(fullKey, value);
                    }
                }

                // Note: BFDPref_IsDefaultImageDeleted{imageName} keys cannot be enumerated
                // from PlayerPrefs (no key iteration API). These dynamic keys will be set
                // going forward via the JSON backend. Existing image deletion flags may be
                // lost, which is acceptable — default images will reappear and can be
                // re-deleted by the user.

                _persistence.SetMigrated();
                Debug.Log("[BFDPlayerPrefManager] Migration from PlayerPrefs to JSON complete.");
            }
            catch (Exception e)
            {
                Debug.LogError($"[BFDPlayerPrefManager] Migration failed: {e.Message}. Continuing with empty JSON store.");
                _persistence.SetMigrated(); // Prevent re-attempts
            }
        }


        //Int
        public static void SetInt(string key, int value)
        {
            EnsureInitialized();
            Debug.Log("SET--->" + BFDConstants.prefPrefix + key);

            _persistence.SetInt(BFDConstants.prefPrefix + key, value);
        }

        public static int GetInt(string key, int defaultValue = 0)
        {
            EnsureInitialized();
            Debug.Log("GET--->" + BFDConstants.prefPrefix + key);
            return _persistence.GetInt(BFDConstants.prefPrefix + key, defaultValue);
        }


        //String
        public static void SetString(string key, string value)
        {
            EnsureInitialized();
            _persistence.SetString(BFDConstants.prefPrefix + key, value);
        }

        public static string GetString(string key, string defaultValue = "")
        {
            EnsureInitialized();
            return _persistence.GetString(BFDConstants.prefPrefix + key, defaultValue);
        }


        //Float
        public static void SetFloat(string key, float value)
        {
            EnsureInitialized();
            _persistence.SetFloat(BFDConstants.prefPrefix + key, value);
        }

        public static float GetFloat(string key, float defaultValue = 0f)
        {
            EnsureInitialized();
            return _persistence.GetFloat(BFDConstants.prefPrefix + key, defaultValue);
        }


        //Check tutorial
        public static bool Get_IsTutorialShown(string key)
        {
            EnsureInitialized();
            return _persistence.GetInt(BFDConstants.prefPrefix + key, 0) == 1;
        }
        public static void Set_IsTutorialShown_True(string key)
        {
            EnsureInitialized();
            _persistence.SetInt(BFDConstants.prefPrefix + key, 1);
        }


        //Launch count
        public static void IncrementLaunchCount()
        {
            int count = GetInt(pref_LaunchCount, 0);
            count++;
            SetInt(pref_LaunchCount, count);
        }

        public static int GetLaunchCount()
        {
            return GetInt(pref_LaunchCount, 0);
        }


        //Default Image Delete Logic
        public static bool IsDefaultImageDeleted(string imageName)
        {
            return GetInt(pref_IsDefaultImageDeleted + imageName) == 1;//1 means deleted
        }

        public static void SetDefaultImageAsDeleted(string imageName)
        {
            SetInt(pref_IsDefaultImageDeleted + imageName, 1);
        }


        //Delete all BFD game data
        public static void DeleteAll()
        {
            EnsureInitialized();
            _persistence.DeleteAll();
        }


        /// <summary>
        /// Basically whenever new theme is set in the game, then we have to show some theme icon on category items
        /// Those will be single click , once user click on it then it will be disappear
        /// enums are actually the PlayerPref keys
        /// </summary>
        public static void ActivateThemeItemClickPrefs()//Simply telling user to click on items and get rid of those theme icons
        {
            int totalEnums = System.Enum.GetNames(typeof(BFDConstants.SingleClickPref)).Length;

            for (int i = 0; i < totalEnums; i++)
            {
                BFDConstants.SingleClickPref item = (BFDConstants.SingleClickPref)i;
                SetInt(item.ToString(), 1);//1 means not clicked yet
            }
        }

        /// <summary>
        /// Resets the static persistence reference. Used by unit tests to ensure
        /// a fresh BFDJsonPersistence instance is created between test runs.
        /// </summary>
        internal static void ResetForTesting()
        {
            _persistence = null;
        }

    }
}
```

### Change Summary

| Change | Details |
|--------|---------|
| Add `using System;` | Needed for `Enum.GetNames()` and `Exception` |
| Add `private static BFDJsonPersistence _persistence` | Static field for JSON backend |
| Add `EnsureInitialized()` | Lazy init + migration trigger |
| Add `MigrateFromPlayerPrefs()` | One-time migration of 8 static keys + 6 SingleClickPref enum keys |
| Redirect `SetInt`/`GetInt` | `PBPlayerPrefs.SetInt(...)` → `_persistence.SetInt(...)` with `EnsureInitialized()` call |
| Redirect `SetString`/`GetString` | Same pattern |
| Redirect `SetFloat`/`GetFloat` | Same pattern |
| Redirect `Get_IsTutorialShown` | `PBPlayerPrefs.GetInt(...)` → `_persistence.GetInt(...)` |
| Redirect `Set_IsTutorialShown_True` | `PBPlayerPrefs.SetInt(...)` → `_persistence.SetInt(...)` |
| Add `DeleteAll()` | New static method delegating to `_persistence.DeleteAll()` |
| Add `ResetForTesting()` | Internal method to null out `_persistence` for test isolation |
| Keep `using pblib;` | Still needed for `PBPlayerPrefs` reference in migration |

### Methods Unchanged (no code changes needed)
- `IncrementLaunchCount()` — already delegates to `SetInt`/`GetInt` which are now redirected
- `GetLaunchCount()` — same
- `IsDefaultImageDeleted()` — same
- `SetDefaultImageAsDeleted()` — same
- `ActivateThemeItemClickPrefs()` — same (delegates to `SetInt`)
- All `public const string` declarations — unchanged

### Critical Considerations

1. **Thread safety**: Unity is single-threaded. `EnsureInitialized()` will only ever be called from the main thread. No locking needed.

2. **Lazy init timing**: `EnsureInitialized()` is called at the start of every public method. The first call triggers migration. This means migration happens on the first `BFDPlayerPrefManager` call, which is `IncrementLaunchCount()` in `BFDSplashScript.Awake()` — early enough in the app lifecycle.

3. **PBPlayerPrefs.HasKey() availability**: We assume `PBPlayerPrefs` wraps `PlayerPrefs` and has a `HasKey()` method. If `PBPlayerPrefs` does not expose `HasKey()`, we can use `PlayerPrefs.HasKey()` directly with the full prefixed key instead, since PBPlayerPrefs ultimately writes to the same PlayerPrefs store.

4. **Migration failure handling**: If migration throws, we log the error, mark as migrated (to prevent infinite retry loops), and continue with an empty JSON store. This means data loss on migration failure, but it's better than crashing the app.

5. **`using pblib` retained**: Even after redirection, we keep the pblib import because migration code reads from `PBPlayerPrefs`. This import can be removed in a future phase when migration is no longer needed.

6. **Key prefix preserved**: Keys are stored in JSON with the full prefix (e.g., `BarbieFashionDesigner_BFDPref_LaunchCount`). This is intentional for 1:1 migration compatibility and consistency.

### Verification Criteria
- [ ] BFDPlayerPrefManager compiles without errors
- [ ] All 8 static keys and 6 SingleClickPref keys are listed in migration
- [ ] `EnsureInitialized()` is called at the start of every public data-access method (SetInt, GetInt, SetString, GetString, SetFloat, GetFloat, Get_IsTutorialShown, Set_IsTutorialShown_True, DeleteAll)
- [ ] `DeleteAll()` method exists and delegates to `_persistence.DeleteAll()`
- [ ] `ResetForTesting()` method exists for test isolation
- [ ] No PBPlayerPrefs calls remain in data-access methods (only in MigrateFromPlayerPrefs)
- [ ] Migration sets the migrated flag even on failure (prevents infinite retry)

### Commit
Atomic commit: `refactor: redirect BFDPlayerPrefManager internals from PBPlayerPrefs to BFDJsonPersistence with migration`

---

## Plan 03-02: Fix Raw PlayerPrefs.DeleteAll() Calls

### Goal
Replace the two raw `PlayerPrefs.DeleteAll()` calls in game code with `BFDPlayerPrefManager.DeleteAll()`. This ensures all deletion goes through the JSON persistence layer and doesn't accidentally wipe non-BFD PlayerPrefs keys (like pblib framework settings).

### Dependencies
- Plan 03-01 complete (BFDPlayerPrefManager.DeleteAll() must exist)

### Files to Modify

#### File 1: Home.cs
**Path:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Home.cs`
**Line 152**

**Before:**
```csharp
        public void EraseGameData()
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("Game data erased.");
        }
```

**After:**
```csharp
        public void EraseGameData()
        {
            BFDPlayerPrefManager.DeleteAll();
            Debug.Log("Game data erased.");
        }
```

**Rationale:** `PlayerPrefs.DeleteAll()` wipes ALL PlayerPrefs including pblib framework settings (e.g., `PBSetting.MusicOn`). `BFDPlayerPrefManager.DeleteAll()` only clears BFD game data in the JSON file, leaving pblib settings intact.

---

#### File 2: BFDTutorialManager.cs
**Path:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDTutorialManager.cs`
**Line 161**

**Before:**
```csharp
        public void ClearPlayerPrefsAndRelaunchScene()
        {
            PlayerPrefs.DeleteAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
```

**After:**
```csharp
        public void ClearPlayerPrefsAndRelaunchScene()
        {
            BFDPlayerPrefManager.DeleteAll();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
```

**Rationale:** Same as above — scope deletion to BFD data only.

### What NOT to Change

| File | Line | Code | Reason |
|------|------|------|--------|
| BFDSplashScript.cs | 126 | `PBPlayerPrefs.GetBool("PBSetting.MusicOn", true)` | This is a **pblib framework setting**, not a BFD game pref. It reads from PlayerPrefs directly via PBPlayerPrefs. Must stay as-is. |
| BFDPlayerPrefManagerTests.cs | 13, 19 | `PlayerPrefs.DeleteAll()` | Test setup/teardown — these clear PlayerPrefs for test isolation. Will be updated in Plan 03-03. |

### Verification Criteria
- [ ] Home.cs compiles without errors
- [ ] BFDTutorialManager.cs compiles without errors
- [ ] `grep -r "PlayerPrefs.DeleteAll" Assets/com.paperboatapps.barbiefashiondesigner/` returns **zero results**
- [ ] `grep -r "PlayerPrefs\." Assets/com.paperboatapps.barbiefashiondesigner/` returns only BFDSplashScript.cs:126 (`PBPlayerPrefs.GetBool`) — wait, `PBPlayerPrefs` is not `PlayerPrefs`. Correct grep: `grep -r "^[^P]*PlayerPrefs\." ...` or manually verify no raw `UnityEngine.PlayerPrefs` calls remain in game code.

### Commit
Atomic commit: `fix: replace raw PlayerPrefs.DeleteAll() with BFDPlayerPrefManager.DeleteAll() in Home.cs and BFDTutorialManager.cs`

---

## Plan 03-03: Update Unit Tests for JSON Persistence Backend

### Goal
Update existing BFDPlayerPrefManagerTests to work against the JSON backend (instead of PlayerPrefs), and add new tests for migration logic and DeleteAll. All tests verify the persistence layer works correctly end-to-end.

### Dependencies
- Plan 03-01 complete (BFDPlayerPrefManager uses JSON backend)
- Plan 03-02 complete (DeleteAll exists)

### File to Modify
`Assets/Tests/Editor/BFDPlayerPrefManagerTests.cs`

### Current Test Issues

After Plan 03-01, BFDPlayerPrefManager writes to `bfd_save.json` instead of PlayerPrefs. The existing tests have these problems:

1. **SetUp/TearDown use `PlayerPrefs.DeleteAll()`** — This no longer clears BFD data since data is in JSON. Need to use `BFDPlayerPrefManager.DeleteAll()` + `BFDPlayerPrefManager.ResetForTesting()`.

2. **`PrefPrefix_AppliedToKeys` test** checks `PlayerPrefs.HasKey("BarbieFashionDesigner_myKey")` — This will fail because data is now in JSON, not PlayerPrefs. Test needs to verify via `BFDPlayerPrefManager.GetInt()` instead.

3. **No migration tests** — Need to add tests for: pre-populate PBPlayerPrefs → trigger migration → verify JSON contains data.

4. **No DeleteAll test** — Need to add test for `BFDPlayerPrefManager.DeleteAll()`.

### Exact Changes

#### Before (full file):
```csharp
using System;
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
            PlayerPrefs.DeleteAll();
        }

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteAll();
        }

        // ... existing tests ...
    }
}
```

#### After (full file):
```csharp
using System;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using pblib;
using UnityEngine;

namespace BarbieFashionDesigner.Tests
{
    [TestFixture]
    public class BFDPlayerPrefManagerTests
    {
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

        [TearDown]
        public void TearDown()
        {
            BFDPlayerPrefManager.ResetForTesting();

            string jsonPath = Path.Combine(Application.persistentDataPath, "bfd_save.json");
            if (File.Exists(jsonPath))
                File.Delete(jsonPath);

            PlayerPrefs.DeleteAll();
        }

        #region Int Tests

        [Test]
        public void SetInt_GetInt_RoundTrips()
        {
            BFDPlayerPrefManager.SetInt("testKey", 42);
            Assert.AreEqual(42, BFDPlayerPrefManager.GetInt("testKey"));
        }

        [Test]
        public void GetInt_DefaultValue_WhenKeyMissing()
        {
            Assert.AreEqual(99, BFDPlayerPrefManager.GetInt("missingKey", 99));
        }

        #endregion

        #region String Tests

        [Test]
        public void SetString_GetString_RoundTrips()
        {
            BFDPlayerPrefManager.SetString("testKey", "hello");
            Assert.AreEqual("hello", BFDPlayerPrefManager.GetString("testKey"));
        }

        [Test]
        public void GetString_DefaultValue_WhenKeyMissing()
        {
            Assert.AreEqual("default", BFDPlayerPrefManager.GetString("missingKey", "default"));
        }

        #endregion

        #region Float Tests

        [Test]
        public void SetFloat_GetFloat_RoundTrips()
        {
            BFDPlayerPrefManager.SetFloat("testKey", 3.14f);
            Assert.AreEqual(3.14f, BFDPlayerPrefManager.GetFloat("testKey"), 0.001f);
        }

        [Test]
        public void GetFloat_DefaultValue_WhenKeyMissing()
        {
            Assert.AreEqual(1.5f, BFDPlayerPrefManager.GetFloat("missingKey", 1.5f), 0.001f);
        }

        #endregion

        #region Tutorial Tests

        [Test]
        public void Get_IsTutorialShown_ReturnsFalse_WhenNotSet()
        {
            Assert.IsFalse(BFDPlayerPrefManager.Get_IsTutorialShown("someTutorial"));
        }

        [Test]
        public void Set_IsTutorialShown_True_ThenGet_ReturnsTrue()
        {
            BFDPlayerPrefManager.Set_IsTutorialShown_True("someTutorial");
            Assert.IsTrue(BFDPlayerPrefManager.Get_IsTutorialShown("someTutorial"));
        }

        #endregion

        #region Launch Count Tests

        [Test]
        public void IncrementLaunchCount_IncrementsFromZero()
        {
            BFDPlayerPrefManager.IncrementLaunchCount();
            Assert.AreEqual(1, BFDPlayerPrefManager.GetLaunchCount());
        }

        [Test]
        public void IncrementLaunchCount_MultipleTimes()
        {
            BFDPlayerPrefManager.IncrementLaunchCount();
            BFDPlayerPrefManager.IncrementLaunchCount();
            BFDPlayerPrefManager.IncrementLaunchCount();
            Assert.AreEqual(3, BFDPlayerPrefManager.GetLaunchCount());
        }

        #endregion

        #region Default Image Deletion Tests

        [Test]
        public void IsDefaultImageDeleted_ReturnsFalse_WhenNotSet()
        {
            Assert.IsFalse(BFDPlayerPrefManager.IsDefaultImageDeleted("img1"));
        }

        [Test]
        public void SetDefaultImageAsDeleted_ThenCheck_ReturnsTrue()
        {
            BFDPlayerPrefManager.SetDefaultImageAsDeleted("img1");
            Assert.IsTrue(BFDPlayerPrefManager.IsDefaultImageDeleted("img1"));
        }

        #endregion

        #region JSON Backend Tests

        [Test]
        public void SetInt_WritesToJsonFile()
        {
            BFDPlayerPrefManager.SetInt("myKey", 1);
            // Data should be in JSON file, not PlayerPrefs
            string jsonPath = Path.Combine(Application.persistentDataPath, "bfd_save.json");
            Assert.IsTrue(File.Exists(jsonPath), "bfd_save.json should exist after SetInt");
        }

        [Test]
        public void Data_SurvivesResetAndReload()
        {
            BFDPlayerPrefManager.SetInt("persistKey", 77);
            BFDPlayerPrefManager.SetString("persistStr", "world");

            // Reset the static instance to simulate app restart
            BFDPlayerPrefManager.ResetForTesting();

            // Re-access should reload from JSON file
            Assert.AreEqual(77, BFDPlayerPrefManager.GetInt("persistKey"));
            Assert.AreEqual("world", BFDPlayerPrefManager.GetString("persistStr"));
        }

        #endregion

        #region DeleteAll Tests

        [Test]
        public void DeleteAll_ClearsAllData()
        {
            BFDPlayerPrefManager.SetInt("intKey", 1);
            BFDPlayerPrefManager.SetString("strKey", "val");
            BFDPlayerPrefManager.SetFloat("floatKey", 1.0f);

            BFDPlayerPrefManager.DeleteAll();

            Assert.AreEqual(0, BFDPlayerPrefManager.GetInt("intKey", 0));
            Assert.AreEqual("", BFDPlayerPrefManager.GetString("strKey", ""));
            Assert.AreEqual(0f, BFDPlayerPrefManager.GetFloat("floatKey", 0f), 0.001f);
        }

        #endregion

        #region Theme Item Click Prefs Tests

        [Test]
        public void ActivateThemeItemClickPrefs_SetsAllEnums()
        {
            BFDPlayerPrefManager.ActivateThemeItemClickPrefs();

            int totalEnums = Enum.GetNames(typeof(BFDConstants.SingleClickPref)).Length;
            for (int i = 0; i < totalEnums; i++)
            {
                BFDConstants.SingleClickPref item = (BFDConstants.SingleClickPref)i;
                int value = BFDPlayerPrefManager.GetInt(item.ToString());
                Assert.AreEqual(1, value, $"SingleClickPref {item} should be set to 1");
            }
        }

        #endregion

        #region Migration Tests

        [Test]
        public void Migration_CopiesLaunchCountFromPlayerPrefs()
        {
            // Pre-populate PlayerPrefs with a launch count (simulating pre-migration build)
            string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_LaunchCount;
            PBPlayerPrefs.SetInt(fullKey, 5);

            // First access triggers migration
            int launchCount = BFDPlayerPrefManager.GetLaunchCount();
            Assert.AreEqual(5, launchCount, "Launch count should be migrated from PlayerPrefs");
        }

        [Test]
        public void Migration_CopiesToutorialFlagsFromPlayerPrefs()
        {
            // Pre-populate PlayerPrefs with tutorial flags
            string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_ClickOnTop;
            PBPlayerPrefs.SetInt(fullKey, 1);

            // First access triggers migration
            bool isShown = BFDPlayerPrefManager.Get_IsTutorialShown(BFDPlayerPrefManager.pref_ClickOnTop);
            Assert.IsTrue(isShown, "Tutorial flag should be migrated from PlayerPrefs");
        }

        [Test]
        public void Migration_CopiesThemeIndexFromPlayerPrefs()
        {
            string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_lastThemeIndex;
            PBPlayerPrefs.SetInt(fullKey, 3);

            int themeIndex = BFDPlayerPrefManager.GetInt(BFDPlayerPrefManager.pref_lastThemeIndex);
            Assert.AreEqual(3, themeIndex, "Theme index should be migrated from PlayerPrefs");
        }

        [Test]
        public void Migration_CopiesSingleClickPrefsFromPlayerPrefs()
        {
            // Pre-populate a SingleClickPref key
            string fullKey = BFDConstants.prefPrefix + BFDConstants.SingleClickPref.Hat_SingleClick.ToString();
            PBPlayerPrefs.SetInt(fullKey, 1);

            int value = BFDPlayerPrefManager.GetInt(BFDConstants.SingleClickPref.Hat_SingleClick.ToString());
            Assert.AreEqual(1, value, "SingleClickPref should be migrated from PlayerPrefs");
        }

        [Test]
        public void Migration_OnlyRunsOnce()
        {
            // Pre-populate PlayerPrefs
            string fullKey = BFDConstants.prefPrefix + BFDPlayerPrefManager.pref_LaunchCount;
            PBPlayerPrefs.SetInt(fullKey, 5);

            // First access triggers migration
            BFDPlayerPrefManager.GetLaunchCount();

            // Modify PlayerPrefs after migration
            PBPlayerPrefs.SetInt(fullKey, 999);

            // Reset instance (simulates app restart) — should reload from JSON, not re-migrate
            BFDPlayerPrefManager.ResetForTesting();
            int launchCount = BFDPlayerPrefManager.GetLaunchCount();
            Assert.AreEqual(5, launchCount, "Should read from JSON (5), not re-migrate from PlayerPrefs (999)");
        }

        #endregion
    }
}
```

### Change Summary

| Change | Details |
|--------|---------|
| Add `using System.IO;` | For `File.Exists`/`File.Delete` |
| Add `using System.Reflection;` | Retained from original for potential use |
| Add `using pblib;` | For `PBPlayerPrefs` in migration tests |
| Update `SetUp` | Call `ResetForTesting()`, delete JSON file, then `PlayerPrefs.DeleteAll()` |
| Update `TearDown` | Same cleanup as SetUp |
| Remove `PrefPrefix_AppliedToKeys` test | This tested that data was written to PlayerPrefs — no longer true. Replaced by `SetInt_WritesToJsonFile`. |
| Add `SetInt_WritesToJsonFile` | Verifies bfd_save.json is created |
| Add `Data_SurvivesResetAndReload` | Verifies data persists across static resets (simulating app restart) |
| Add `DeleteAll_ClearsAllData` | Verifies `BFDPlayerPrefManager.DeleteAll()` clears all data types |
| Add `Migration_CopiesLaunchCountFromPlayerPrefs` | Pre-populate PlayerPrefs → verify migration copies to JSON |
| Add `Migration_CopiesToutorialFlagsFromPlayerPrefs` | Pre-populate tutorial flag → verify migration |
| Add `Migration_CopiesThemeIndexFromPlayerPrefs` | Pre-populate theme index → verify migration |
| Add `Migration_CopiesSingleClickPrefsFromPlayerPrefs` | Pre-populate SingleClickPref → verify migration |
| Add `Migration_OnlyRunsOnce` | Verify second access reads from JSON, not PlayerPrefs |

### Test Count
- **Before:** 14 tests
- **After:** 20 tests (14 original - 1 removed + 7 new)

### Critical Considerations

1. **PBPlayerPrefs availability in editor tests**: The tests use `PBPlayerPrefs.SetInt()` to pre-populate migration data. PBPlayerPrefs is from the pblib package which should be available in editor tests since the test assembly references the main BarbieFashionDesigner assembly. If `PBPlayerPrefs.HasKey()` is not available, migration tests may need to use `PlayerPrefs.HasKey()` as a fallback — but the migration code itself would also need adjustment (see Plan 03-01 consideration #3).

2. **JSON file cleanup**: Tests delete `bfd_save.json` in both SetUp and TearDown to ensure isolation. The file is at `Application.persistentDataPath` which is writable in editor tests.

3. **ResetForTesting() is internal**: Accessible from the test assembly because both are in the same project. If the test assembly doesn't have access, we may need `[InternalsVisibleTo("BarbieFashionDesigner.Tests")]` in the main assembly — but since the test file is under `Assets/Tests/Editor/` which typically has access to all assemblies in the project, this should work.

4. **BFDJsonPersistenceTests remain unchanged**: The existing 13 tests in BFDJsonPersistenceTests.cs test the BFDJsonPersistence class directly. They are unaffected by Phase 3 changes and should continue to pass.

### Verification Criteria
- [ ] All 20 BFDPlayerPrefManagerTests pass
- [ ] All 13 BFDJsonPersistenceTests pass
- [ ] All other Phase 1 tests pass (no regressions)
- [ ] Migration tests verify: launch count, tutorial flags, theme index, SingleClickPrefs all migrate correctly
- [ ] Migration-only-runs-once test verifies second access reads from JSON
- [ ] DeleteAll test verifies all data types are cleared

### Commit
Atomic commit: `test: update BFDPlayerPrefManagerTests for JSON backend with migration and DeleteAll tests`

---

## Verification Checklist (Phase 3 Complete)

After all three plans are executed:

### Automated Verification
- [ ] Compile — zero errors, zero new warnings
- [ ] All 20 BFDPlayerPrefManagerTests pass
- [ ] All 13 BFDJsonPersistenceTests pass
- [ ] All other Phase 1/2 tests pass (no regressions)
- [ ] `grep -rn "PlayerPrefs.DeleteAll" Assets/com.paperboatapps.barbiefashiondesigner/` — **zero results**
- [ ] `grep -rn "PBPlayerPrefs\." Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDPlayerPrefManager.cs` — only in `MigrateFromPlayerPrefs()` method
- [ ] `bfd_save.json` exists at `Application.persistentDataPath` after running the app

### Manual Verification (all 7 scenes)

**Fresh Install (no prior data):**
- [ ] Launch app → `bfd_save.json` created in persistentDataPath
- [ ] Tutorial flags work: tutorials show on first launch, don't repeat on second
- [ ] Launch count: check JSON file shows `BarbieFashionDesigner_BFDPref_LaunchCount` incrementing
- [ ] Theme selection persists across relaunches
- [ ] Scrapbook: delete a default image → close and reopen app → image stays deleted

**Upgrade Install (with prior PlayerPrefs data):**
- [ ] Pre-populate PlayerPrefs using old build
- [ ] Install new build → first launch triggers migration
- [ ] All tutorial progress preserved
- [ ] Launch count preserved
- [ ] Theme index preserved
- [ ] After migration, `bfd_save.json` contains `_migrated: 1`

**EraseGameData (Home scene):**
- [ ] Click erase button → BFD game data cleared
- [ ] pblib settings (music on/off) NOT affected
- [ ] Relaunching shows tutorials again (fresh state)

### Requirement Satisfaction
- [ ] PERSIST-01: bfd_save.json at Application.persistentDataPath ✓ (Phase 0, verified working)
- [ ] PERSIST-02: BFDPlayerPrefManager internals redirected to BFDJsonPersistence ✓
- [ ] PERSIST-03: Migration from PlayerPrefs on first launch ✓
- [ ] PERSIST-04: Raw PlayerPrefs.DeleteAll() replaced with BFDPlayerPrefManager.DeleteAll() ✓
- [ ] PERSIST-05: Tutorial flags persist correctly ✓
- [ ] PERSIST-06: Launch count increments correctly ✓
- [ ] PERSIST-07: Scrapbook deletion flags persist correctly ✓
- [ ] PERSIST-08: Theme selection persists correctly ✓

## File Inventory

### Files Modified (existing)
| File | Changes | Plan |
|------|---------|------|
| `BFDPlayerPrefManager.cs` | Add static BFDJsonPersistence, EnsureInitialized, MigrateFromPlayerPrefs, DeleteAll, ResetForTesting; redirect all PBPlayerPrefs calls | 03-01 |
| `Home.cs` | Line 152: `PlayerPrefs.DeleteAll()` → `BFDPlayerPrefManager.DeleteAll()` | 03-02 |
| `BFDTutorialManager.cs` | Line 161: `PlayerPrefs.DeleteAll()` → `BFDPlayerPrefManager.DeleteAll()` | 03-02 |
| `BFDPlayerPrefManagerTests.cs` | Update SetUp/TearDown, remove PrefPrefix test, add 7 new tests (JSON backend, DeleteAll, migration) | 03-03 |

### Files Created (new)
None — Phase 3 only modifies existing files.

### Files Unchanged
| File | Reason |
|------|--------|
| `BFDJsonPersistence.cs` | Already complete from Phase 0 |
| `IBFDPersistenceService.cs` | Already complete from Phase 0 |
| `BFDJsonPersistenceTests.cs` | Tests BFDJsonPersistence directly; unaffected |
| `BFDSplashScript.cs` | `PBPlayerPrefs.GetBool("PBSetting.MusicOn")` is pblib, not BFD — leave as-is |
| `BFDConstants.cs` | No changes needed |
| All other game scripts | BFDPlayerPrefManager public API unchanged; callers unaffected |

## Risk Assessment

- **Risk Level: LOW** — BFDPlayerPrefManager's public API is unchanged. All callers (BFDTutorialManager, BFDSplashScript, BFDStickerThemeIcon, BFDImageProvider, BFDScrapbook) continue to work without modification.
- **Migration risk: LOW** — Migration is read-only from PlayerPrefs, write-only to JSON. If it fails, the app starts with clean state (same as a fresh install). No data corruption possible.
- **Behavioral risk: MINIMAL** — The only behavioral change is where data is stored (JSON file vs PlayerPrefs). Read/write semantics are identical.
- **Test risk: LOW** — `ResetForTesting()` provides clean isolation. JSON file cleanup in SetUp/TearDown prevents cross-test contamination.
- **Known data loss**: Dynamic `IsDefaultImageDeleted` keys cannot be migrated (no PlayerPrefs key enumeration API). This is cosmetic — affected users see default images reappear, which they can re-delete.

## Dependencies
- Phase 0 complete ✓ (BFDJsonPersistence.cs, IBFDPersistenceService.cs exist)
- Phase 1 complete ✓ (unit tests provide safety net)
- Phase 2 complete ✓ (no dependency, but ensures we don't break audio)
