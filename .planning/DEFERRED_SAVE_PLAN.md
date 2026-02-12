# Deferred Save Implementation Plan

> **STATUS: IMPLEMENTED** (2026-02-12)
> Implementation commits:
> - `9a850a82` feat: implement deferred persistence saves with lifecycle flush
> - `79439abd` feat: add checkpoint flushes for launch-time prefs and icon dismissals
>
> All changes described below have been applied to the codebase.

## Problem Statement

`BFDJsonPersistence` performs a **synchronous disk write on every single Set/Delete call**. Each call triggers:
1. `OnBeforeSerialize()` on 3 `SerializableDictionary` instances (iterate all keys, rebuild lists)
2. `JsonUtility.ToJson()` (full serialization of entire BFDSaveData)
3. `File.WriteAllText()` (synchronous main-thread disk I/O)

### Measured Impact
- `ActivateThemeItemClickPrefs()` → 6 consecutive writes (6 SingleClickPref enums)
- `MigrateFromPlayerPrefs()` → up to 14 writes (8 static keys + 6 enum keys)
- Each tutorial completion → 1 write
- Each splash load → 2 writes (launch count + theme index)
- **Total on fresh install**: ~16 disk writes before gameplay even starts
- **Total on theme change**: 8 writes (theme index + 6 single-click prefs + launch count)

### Risk with Current Approach
- No `OnApplicationPause` / `OnApplicationQuit` handlers exist — but since every Set writes immediately, data loss risk is actually low (the problem is performance, not safety)

## Solution: Deferred (Batched) Save

Remove `Save()` calls from individual setters. Flush to disk only at **logical boundaries**.

---

## Architecture

### Core Principle
**In-memory is the truth. Disk is a checkpoint.**

```
SetInt/SetString/SetFloat → update in-memory dict + set _dirty = true (NO disk write)
                                        │
                     ┌──────────────────┴──────────────────────┐
                     │                                          │
            Explicit Save()                         Automatic flush on:
         (DeleteAll, Migration,                   • OnApplicationPause(true)
          EraseGameData)                          • OnApplicationQuit()
                                                  • Scene transitions (optional)
```

### Files to Modify

| File | Change |
|------|--------|
| `BFDJsonPersistence.cs` | Remove `Save()` from Set/Delete methods; keep `Save()` public |
| `IBFDPersistenceService.cs` | No changes needed (`Save()` already in interface) |
| `BFDPlayerPrefManager.cs` | Add `FlushToDisk()` static method; call `Save()` explicitly after migration and `DeleteAll()` |
| `BFDProjectScope.cs` | Add `OnApplicationPause()` and `OnApplicationQuit()` handlers to flush |
| `BFDJsonPersistenceTests.cs` | Update tests that assert file-on-disk after SetInt — now need explicit `Save()` |
| `BFDPlayerPrefManagerTests.cs` | Update any tests relying on immediate Save behavior |

### NO new files needed. NO new classes.

---

## Detailed Changes

### 1. BFDJsonPersistence.cs — Remove auto-save from setters

**Before:**
```csharp
public void SetInt(string key, int value)
{
    _data.intValues[key] = value;
    _dirty = true;
    Save();  // ← REMOVE
}
```

**After:**
```csharp
public void SetInt(string key, int value)
{
    _data.intValues[key] = value;
    _dirty = true;
}
```

Same change for: `SetString()`, `SetFloat()`, `DeleteKey()`. **KEEP `Save()` in `DeleteAll()`** — it's a destructive "erase game data" action that must persist immediately.

**Keep Save() public and unchanged** — callers can still force a flush when needed.

### 2. BFDPlayerPrefManager.cs — Explicit save for critical operations

Add a public static `FlushToDisk()` method:
```csharp
public static void FlushToDisk()
{
    EnsureInitialized();
    _persistence.Save();
}
```

Ensure `DeleteAll()` and `MigrateFromPlayerPrefs()` call `_persistence.Save()` explicitly after batch operations (they already do this indirectly through SetMigrated, but should be explicit).

### 3. BFDProjectScope.cs — Lifecycle flush hooks

Add flush on app pause and quit:
```csharp
private void OnApplicationPause(bool pauseStatus)
{
    if (pauseStatus)
    {
        BFDPlayerPrefManager.FlushToDisk();
    }
}

private void OnApplicationQuit()
{
    BFDPlayerPrefManager.FlushToDisk();
}
```

**Why BFDProjectScope?**
- It's DontDestroyOnLoad — alive for the entire app lifecycle
- It's a MonoBehaviour — receives Unity lifecycle callbacks
- It already owns the persistence registration
- No new GameObjects or scripts needed

### 4. Test Updates

Tests that assert `File.Exists()` after `SetInt()` must now call `Save()` explicitly:
```csharp
_persistence.SetInt("trigger_save", 1);
_persistence.Save();  // ← Add this
Assert.IsTrue(File.Exists(_tempFilePath));
```

---

## Edge Cases & Safety

| Scenario | Current | After Change | Safe? |
|----------|---------|-------------|-------|
| Normal gameplay (Set → read back) | Disk write + memory | Memory only | YES — reads come from memory |
| App force-killed mid-gameplay | All data on disk | Last flush on disk (pause/quit may not fire) | ACCEPTABLE — same as PlayerPrefs behavior |
| App backgrounded (iOS/Android) | All data on disk | Flushed on `OnApplicationPause(true)` | YES |
| Scene transition | All data on disk | Data in memory, flushed on next pause/quit | YES — data persists in DDO singleton |
| `DeleteAll()` (erase game data) | Immediate disk write | Should still write immediately | YES — we keep explicit `Save()` here |
| Crash during serialize | Partial file possible | Same risk, but less frequent | BETTER — fewer writes = fewer crash windows |
| Multiple rapid Sets | N disk writes | 0 disk writes until flush | MUCH BETTER |
| Test isolation | Auto-saved | Explicit `Save()` in tests | YES — tests updated |

## Data Loss Window Analysis
- **iOS**: `OnApplicationPause` fires reliably when app backgrounds. Data loss only on hard crash during active gameplay (same as PlayerPrefs).
- **Android**: `OnApplicationPause` fires on home button, task switch, phone call. `OnApplicationQuit` may NOT fire on force-stop. Data loss window: between last flush and force-stop.
- **Mitigation**: The data being saved is trivial (tutorial flags, launch count, theme index). Worst case = user sees a tutorial again or theme icons reappear. No gameplay progress is lost.

---

## Execution Order

1. **Modify `BFDJsonPersistence.cs`** — Remove `Save()` from 5 setter/delete methods
2. **Modify `BFDPlayerPrefManager.cs`** — Add `FlushToDisk()`, ensure `DeleteAll()` still calls `Save()`
3. **Modify `BFDProjectScope.cs`** — Add `OnApplicationPause` + `OnApplicationQuit` handlers
4. **Update `BFDJsonPersistenceTests.cs`** — Fix tests expecting auto-save on Set
5. **Update `BFDPlayerPrefManagerTests.cs`** — Fix any tests relying on immediate persistence
6. **Manual QA** — Verify in Unity Editor: set values, pause play mode, check bfd_save.json on disk
7. **Verify compilation** — No errors in Unity console

## Success Criteria
- Zero `File.WriteAllText` calls during normal Set/Get operations
- Data correctly flushed on app pause and quit
- All existing unit tests pass (updated for explicit Save)
- `DeleteAll()` still writes to disk immediately
- Migration still writes to disk on completion
- No data loss on normal app lifecycle (background → foreground → background)
