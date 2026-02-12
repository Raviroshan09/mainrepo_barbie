# Project State

## Project Reference

See: .planning/PROJECT.md (updated 2026-02-12)

**Core value:** AI agents can add new game modules by implementing interfaces and registering with VContainer — without modifying existing manager code or understanding singleton dependency chains.
**Current focus:** Post-Phase-6 future work (FW-1 and FW-2 complete, FW-3 deferred)

## Current Position

Phase: ALL COMPLETE (6 of 6 planned phases + FW-1 + FW-2)
Status: All planned refactoring phases finished; future work items FW-1 and FW-2 also complete
Last activity: 2026-02-12 — FW-1 stale reference fix committed
Branch: feature/ai-compatible-fw1-character-di

Progress: [##########] 100%

## Completion Summary

### Phases 0-6 (COMPLETE, merged to feature/ai-compatible)

| Phase | Description | Status |
|-------|-------------|--------|
| 0 | Infrastructure — interfaces, events, config, persistence, DI scope shells | COMPLETE |
| 1 | Unit tests for critical paths (BFDPlayerPrefManager, BFDClothingHandler, BFDItemLockManager, BFDImageProvider) | COMPLETE |
| 2 | Audio decoupled via BFDGameEvents (60+ SFX + 25+ VO calls to event firing) | COMPLETE |
| 3 | Persistence migrated from PlayerPrefs to JSON (bfd_save.json) | COMPLETE |
| 4 | VFX/tutorials via events, all hardcoded values to JSON configs | COMPLETE |
| 5 | VContainer scopes wired, low-mid singletons injected (23 [Inject] fields) | COMPLETE |
| 6 | Game logic singletons injected (37 total [Inject] fields across 14 files) | COMPLETE |

### Future Work (on feature/ai-compatible-fw1-character-di)

| Item | Description | Status |
|------|-------------|--------|
| FW-1 | BFDCharacter + BFDClothingHandler fully migrated to VContainer DI | COMPLETE |
| FW-2 | IBFDGameState facade for BFDConstants static state (interface added, consumers not migrated) | COMPLETE |
| FW-3 | Centralize scene transitions | DEFERRED |
| — | Add VContainer scopes for Ethnicity + BodyType scenes | DEFERRED |

### Deferred Save System (IMPLEMENTED)

- File: `Application.persistentDataPath/bfd_save.json`
- Pattern: SetInt/SetString/SetFloat update in-memory dict + dirty flag, no immediate disk write
- Flush triggers (BFDProjectScope): OnApplicationPause(true), OnApplicationQuit(), OnDestroy()
- Checkpoint flushes at key moments (splash prefs, tutorial completion, image deletion, icon dismissal)
- Always-immediate: DeleteAll(), SetMigrated()

## Key Commits

| Commit | Description |
|--------|-------------|
| `d1f8024b` | merge: Phase 6 |
| `4dd8a2d8` | feat: migrate BFDCharacter + BFDClothingHandler to VContainer DI (FW-1) |
| `d1a1ddd6` | feat: add IBFDGameState facade for BFDConstants static state (FW-2) |
| `9a850a82` | feat: implement deferred persistence saves with lifecycle flush |
| `79439abd` | feat: add checkpoint flushes for launch-time prefs and icon dismissals |
| `68392b43` | fix: prevent stale character references on re-selection (FW-1) |

## Current Architecture

- **DI**: BFDProjectScope (DDO) -> BFDGamePlayScope / BFDStudioScope / BFDScrapbookScope
- **Interfaces**: IBFDSoundService, IBFDVOService, IBFDPersistenceService, IBFDVFXService, IBFDTutorialService, IBFDImageService, IBFDClothingHandler, IBFDCharacter, IBFDGameState
- **Events**: BFDGameEvents.cs (static C# events for audio, VFX, gameplay)
- **Config**: BFDGameConfig.cs loads from StreamingAssets JSON (Resources fallback for Android)
- **Persistence**: BFDJsonPersistence.cs with deferred save pattern
- **Dual-access pattern**: `_injected != null ? _injected : T.Instance` on all consumers
- **[Obsolete]**: 8 Instance properties marked (BFDGameManager, BFDUIManager, BFDStudioManager, BFDTutorialManager, BFDCameraScript, BFDClothingHandler, BFDSoundManager, BFDVOManager)
- **BFDCharacterProvider**: pure C# singleton (ProjectScope), holds current IBFDCharacter

## Accumulated Context

### Decisions

Decisions are logged in PROJECT.md Key Decisions table.
Recent decisions affecting current work:

- [Phase 0]: VContainer added; service interfaces created; BFDGameEvents event system built; persistence layer interface ready; DI scopes defined
- [Phase 1]: Unit test infrastructure created from scratch for BFDPlayerPrefManager, BFDClothingHandler, BFDItemLockManager, BFDImageProvider
- [Phase 2]: Audio decoupled — all SFX/VO calls migrated to BFDGameEvents fire-and-forget pattern
- [Phase 3]: Persistence migrated to JSON file with data migration from PlayerPrefs
- [Phase 4]: VFX/tutorials decoupled via events; hardcoded values externalized to JSON configs
- [Phase 5]: VContainer scopes wired; 23 [Inject] fields across low-mid singletons
- [Phase 6]: Game logic singletons injected; 37 total [Inject] fields across 14 files
- [FW-1]: BFDCharacter + BFDClothingHandler fully migrated to DI with BFDCharacterProvider
- [FW-2]: IBFDGameState facade interface added for BFDConstants static state
- [Deferred Save]: Implemented deferred persistence with checkpoint flushes at key moments

### Unity Gotchas Learned

- **Interface null check on destroyed MonoBehaviour**: `IBFDCharacter ch != null` returns TRUE for destroyed objects. Must cast: `ch is UnityEngine.Object obj && obj != null`
- **OnApplicationQuit in Editor**: May not fire reliably on DDO objects when stopping Play mode. Use OnDestroy as safety net.
- **Destroy() is deferred**: `Destroy(go)` doesn't happen until end of frame. Clear static Instance refs BEFORE calling Destroy.

### Known DI Gaps

- **Ethnicity/BodyType scenes have NO VContainer scope** — [Inject] fields on BFDEthnicitySelection are never populated
- **BFDClothingHandler.Character property** must check for destroyed Unity objects behind IBFDCharacter interface
- **BFDGameManager.Start()** clears both BFDCharacterProvider and BFDCharacter.Instance BEFORE destroying old children

### Blockers/Concerns

None active. All planned phases complete.

## Session Continuity

Last session: 2026-02-12
Stopped at: All 6 phases + FW-1 + FW-2 complete; FW-1 stale reference fix committed
Resume file: None
