# BFD Architecture Refactoring — AI-Ready

## What This Is

An architectural refactoring of the Barbie Fashion Designer Unity mobile game, migrating from tightly-coupled singletons to a VContainer DI-based, event-driven, config-externalized architecture. The goal is to enable AI agents to safely add new modules without understanding deep coupling chains — while preserving zero gameplay changes.

## Core Value

AI agents can add new game modules (clothing types, effects, tutorials, UI panels) by implementing interfaces and registering with VContainer — without modifying existing manager code or understanding singleton dependency chains.

## Requirements

### Validated

- ✓ Phase 0 Infrastructure — VContainer added, service interfaces created, event system built, persistence layer ready, DI scopes defined (Phase 0)

### Active

- [ ] Unit tests for critical paths (PlayerPrefs, Constants, random outfit, lock manager, image provider)
- [ ] Audio decoupled via events (BFDSoundManager + BFDVOManager respond to BFDGameEvents instead of Instance calls)
- [ ] Persistence migrated from PlayerPrefs to JSON file with data migration
- [ ] VFX and tutorials decoupled via events
- [ ] Hardcoded timings/probabilities externalized to JSON configs
- [ ] VContainer scopes wired up and low-to-mid dependency singletons migrated
- [ ] Game logic singletons (BFDGameManager, BFDStudioManager, BFDTutorialManager) migrated to DI
- [ ] Heavy-coupling singletons (BFDCameraScript, BFDUIManager) migrated to DI

### Out of Scope

- BFDCharacter + BFDClothingHandler singleton migration — circular dependency with 80+ cross-refs, deferred to FW-1
- BFDConstants static state migration — inter-scene data bus with 20+ consumers, deferred to FW-2
- Scene transition centralization — pixel-precise curtain timing, too risky, deferred to FW-3
- Core dress-up call chain changes — synchronous, timing-sensitive, coroutine-based
- Enum definition changes — used in SO serialization, switch statements, dictionary keys
- Invoke() call site moves — methods must stay on their original MonoBehaviour
- Any gameplay, visual, or behavioral changes — zero tolerance

## Context

- Unity 2022.3.67f2 LTS, iOS/Android mobile game by Kiddopia
- 18+ singletons, 242+ Instance references, god-object managers
- 7 scenes: Home → Splash → Ethnicity → BodyType → GamePlayMain ↔ Studio → ScrapBook
- DontDestroyOnLoad managers: BFDSoundManager, BFDVOManager, BFDImageProvider, BFDCharacter (parent)
- Kiddopia packages (pblib, DOTween, Spine) from private GitHub SSH repos — kept as-is
- No automated tests exist (test framework included but unused)
- No CI/CD pipeline
- Existing codebase mapped in `.planning/codebase/`
- Full refactoring plan documented in `ARCHITECTURE_REFACTORING_PLAN.md`
- Phase 0 complete on branch `feature/ai-compatible-refactor-phase-0-foundation`

## Constraints

- **Zero Gameplay Changes**: No visual, behavioral, or timing differences. Player experience identical.
- **Zero New Bugs**: No null refs from injection timing, no missing sounds/particles/VO, no broken scene transitions.
- **Zero Data Loss**: Existing PlayerPrefs data must survive JSON migration. Scrapbook photos persist.
- **Performance**: No per-frame allocations from events. JSON loads once at startup. No scene load time increase.
- **Unity Version**: Must compile and run on Unity 2022.3.67f2 LTS.
- **Rollback Safety**: Each phase on separate git branch off `feature/ai-compatible`. Merge only after full verification.
- **DI Framework**: VContainer 1.17.0 (lightweight, mobile-friendly, GC-free).

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| VContainer over Zenject | Smaller footprint, faster resolution, better mobile perf | — Pending |
| Keep BFDCharacter/BFDClothingHandler as singletons | 80+ cross-refs, circular dependency, highest risk | — Pending |
| Keep BFDConstants static state | Inter-scene data bus, 20+ consumers, too many touchpoints | — Pending |
| Events for audio/VFX/tutorials | Fire-and-forget, no return values, safe to decouple | — Pending |
| JSON over ScriptableObjects for config | Runtime-editable, no recompile, AI agents can modify | — Pending |
| Dual-access pattern during migration | Instance + injection in parallel, remove Instance only after verification | — Pending |
| Phase 0 branch strategy | Each phase branches from feature/ai-compatible, never from main | — Pending |

---
*Last updated: 2026-02-10 after Phase 0 completion and GSD initialization*
