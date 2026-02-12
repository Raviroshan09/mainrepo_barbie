# BFD Architecture Refactoring — AI-Ready

## What This Is

An architectural refactoring of the Barbie Fashion Designer Unity mobile game, migrating from tightly-coupled singletons to a VContainer DI-based, event-driven, config-externalized architecture. The goal is to enable AI agents to safely add new modules without understanding deep coupling chains — while preserving zero gameplay changes.

## Core Value

AI agents can add new game modules (clothing types, effects, tutorials, UI panels) by implementing interfaces and registering with VContainer — without modifying existing manager code or understanding singleton dependency chains.

## Requirements

### Phase 0 — Infrastructure (COMPLETE)

- [x] VContainer added, service interfaces created, event system built, persistence layer ready, DI scopes defined

### Phase 1 — Unit Tests for Critical Paths (COMPLETE)

- [x] Unit tests for critical paths (BFDPlayerPrefManager, BFDClothingHandler, BFDItemLockManager, BFDImageProvider)

### Phase 2 — Audio Decoupling (COMPLETE)

- [x] Audio decoupled via events (BFDSoundManager + BFDVOManager respond to BFDGameEvents instead of Instance calls)
- [x] 60+ SFX and 25+ VO call sites migrated to event firing

### Phase 3 — Persistence Migration (COMPLETE)

- [x] Persistence migrated from PlayerPrefs to JSON file (bfd_save.json) with data migration
- [x] Deferred save system implemented (in-memory dict + dirty flag, flush on pause/quit/destroy)
- [x] Checkpoint flushes at key moments (splash prefs, tutorial completion, image deletion, icon dismissal)

### Phase 4 — VFX, Tutorials, Config Externalization (COMPLETE)

- [x] VFX and tutorials decoupled via events
- [x] Hardcoded timings/probabilities externalized to JSON configs (BFDGameConfig)

### Phase 5 — VContainer Scopes and Low-Mid DI (COMPLETE)

- [x] VContainer scopes wired up (BFDProjectScope -> BFDGamePlayScope / BFDStudioScope / BFDScrapbookScope)
- [x] Low-to-mid dependency singletons migrated (23 [Inject] fields)

### Phase 6 — Game Logic DI Migration (COMPLETE)

- [x] Game logic singletons (BFDGameManager, BFDStudioManager, BFDTutorialManager) migrated to DI
- [x] Heavy-coupling singletons (BFDCameraScript, BFDUIManager) migrated to DI
- [x] 37 total [Inject] fields across 14 files

### Future Work — FW-1: Character DI Migration (COMPLETE)

- [x] BFDCharacter + BFDClothingHandler fully migrated to VContainer DI
- [x] BFDCharacterProvider pure C# singleton in ProjectScope holds current IBFDCharacter
- [x] Stale character reference prevention on re-selection (commit 68392b43)

### Future Work — FW-2: IBFDGameState Facade (COMPLETE)

- [x] IBFDGameState facade interface added for BFDConstants static state
- [ ] Consumer migration to IBFDGameState (not yet started — interface exists but consumers still use BFDConstants directly)

### Still Deferred

- [ ] FW-3: Centralize scene transitions (pixel-precise curtain timing, too risky)
- [ ] Add VContainer scopes for Ethnicity + BodyType scenes (currently no DI in those scenes)

### Out of Scope (Permanent)

- Core dress-up call chain changes — synchronous, timing-sensitive, coroutine-based
- Enum definition changes — used in SO serialization, switch statements, dictionary keys
- Invoke() call site moves — methods must stay on their original MonoBehaviour
- Any gameplay, visual, or behavioral changes — zero tolerance

## Context

- Unity 2022.3.67f2 LTS, iOS/Android mobile game by Kiddopia
- 18+ singletons, 242+ Instance references, god-object managers
- 7 scenes: Home -> Splash -> Ethnicity -> BodyType -> GamePlayMain <-> Studio -> ScrapBook
- DontDestroyOnLoad managers: BFDSoundManager, BFDVOManager, BFDImageProvider, BFDCharacter (parent)
- Kiddopia packages (pblib, DOTween, Spine) from private GitHub SSH repos — kept as-is
- No CI/CD pipeline
- Existing codebase mapped in `.planning/codebase/`
- Full refactoring plan documented in `ARCHITECTURE_REFACTORING_PLAN.md`
- All 6 phases complete on branch `feature/ai-compatible`
- FW-1 + FW-2 complete on branch `feature/ai-compatible-fw1-character-di`

## Constraints

- **Zero Gameplay Changes**: No visual, behavioral, or timing differences. Player experience identical.
- **Zero New Bugs**: No null refs from injection timing, no missing sounds/particles/VO, no broken scene transitions.
- **Zero Data Loss**: Existing PlayerPrefs data must survive JSON migration. Scrapbook photos persist.
- **Performance**: No per-frame allocations from events. JSON loads once at startup. No scene load time increase.
- **Unity Version**: Must compile and run on Unity 2022.3.67f2 LTS.
- **Rollback Safety**: Each phase on separate git branch off `feature/ai-compatible`. Merge only after full verification.
- **DI Framework**: VContainer 1.16.7 (lightweight, mobile-friendly, GC-free).

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| VContainer over Zenject | Smaller footprint, faster resolution, better mobile perf | Adopted (v1.16.7). All 6 phases + FW-1 use VContainer DI successfully. |
| Keep BFDCharacter/BFDClothingHandler as singletons initially | 80+ cross-refs, circular dependency, highest risk | Completed in FW-1: fully migrated to DI with BFDCharacterProvider and IBFDCharacter interface. Instance retained behind IBFDClothingHandler for backward compat. |
| Keep BFDConstants static state initially | Inter-scene data bus, 20+ consumers, too many touchpoints | IBFDGameState facade added in FW-2. Interface exists but consumers still use BFDConstants directly. |
| Events for audio/VFX/tutorials | Fire-and-forget, no return values, safe to decouple | Adopted. BFDGameEvents static C# events used for 60+ SFX, 25+ VO, VFX, and tutorial triggers. |
| JSON over ScriptableObjects for config | Runtime-editable, no recompile, AI agents can modify | Adopted. BFDGameConfig loads from StreamingAssets JSON with Resources fallback for Android. |
| Dual-access pattern during migration | Instance + injection in parallel, remove Instance only after verification | Adopted across all consumers. 8 Instance properties marked [Obsolete]. Pattern: `_injected != null ? _injected : T.Instance` |
| Phase branch strategy | Each phase branches from feature/ai-compatible, never from main | Adopted. All phases merged sequentially into feature/ai-compatible. FW-1/FW-2 on feature/ai-compatible-fw1-character-di. |
| Deferred persistence saves | Reduce disk I/O; flush only on pause/quit/destroy + key checkpoints | Adopted. bfd_save.json with dirty flag, checkpoint flushes at splash/tutorial/deletion/icon dismissal. |

---
*Last updated: 2026-02-12 after all phases (0-6) + FW-1 + FW-2 completion*
