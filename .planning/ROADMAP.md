# Roadmap: BFD Architecture Refactoring

## Overview

This roadmap delivers a 6-phase architectural refactoring of the Barbie Fashion Designer Unity mobile game, migrating from tightly-coupled singletons to a VContainer DI-based, event-driven, config-externalized architecture. The phases are ordered from safest to riskiest: starting with a test safety net (Phase 1), then progressively decoupling audio, persistence, VFX/tutorials/config, and finally wiring up VContainer DI scopes. Phase 0 (Foundation Infrastructure) is already complete. Every phase must pass the zero-gameplay-changes constraint — the player experience remains identical throughout.

## Phases

**Phase Numbering:**
- Integer phases (1, 2, 3): Planned milestone work
- Decimal phases (2.1, 2.2): Urgent insertions (marked with INSERTED)

Decimal phases appear between their surrounding integers in numeric order.

- [x] **Phase 1: Unit Tests for Critical Paths** - Capture current behavior in automated tests before any refactoring touches it
- [x] **Phase 2: Audio Decoupling via Events** - Route all sound and voice-over through events instead of direct singleton calls
- [x] **Phase 3: Persistence Migration** - Replace PlayerPrefs with JSON file persistence including data migration
- [x] **Phase 4: VFX & Tutorial Decoupling + Config Externalization** - Decouple particle effects and tutorials via events; move hardcoded values to JSON configs
- [x] **Phase 5: VContainer Scopes + Low-to-Mid Dependency Singletons** - Wire up DI lifetime scopes and migrate singletons with fewer dependencies
- [x] **Phase 6: VContainer DI Migration - Game Logic Singletons** - Migrate heavy game logic singletons to VContainer injection

## Phase Details

### Phase 1: Unit Tests for Critical Paths
**Goal**: A test safety net exists that captures current behavior of critical systems, so any future refactoring breakage is immediately detected
**Depends on**: Nothing (Phase 0 Foundation is complete)
**Requirements**: TEST-01, TEST-02, TEST-03, TEST-04, TEST-05
**Cross-cutting**: QUALITY-01, QUALITY-02
**Success Criteria** (what must be TRUE):
  1. Running the test suite in Unity Test Runner produces all-green results against the current unchanged codebase
  2. BFDPlayerPrefManager tests verify every Get/Set/Tutorial method round-trips correctly through the PBPlayerPrefs wrapper
  3. BFDClothingHandler.WearRandomCloths tests verify probability distribution is statistically consistent with documented values (hat 80%, glasses 80%, jacket 60%, themeMix 40%)
  4. BFDItemLockManager tests verify lock toggle and free/paid gating behave correctly for both item types
  5. BFDImageProvider tests verify image path generation, deletion tracking, and default image detection produce correct results
**Plans**: 2/2 planned

Plans:
- [x] 01-01: Test infrastructure setup and BFDPlayerPrefManager + BFDConstants tests
- [x] 01-02: BFDClothingHandler, BFDItemLockManager, and BFDImageProvider tests

### Phase 2: Audio Decoupling via Events
**Goal**: All audio playback flows through a centralized event system so sound/VO managers have zero direct callers and can be replaced or extended without modifying consumer code
**Depends on**: Phase 1 (tests provide safety net for verifying no audio regressions)
**Requirements**: AUDIO-01, AUDIO-02, AUDIO-03, AUDIO-04, AUDIO-05, AUDIO-06
**Cross-cutting**: QUALITY-01, QUALITY-02, QUALITY-03, QUALITY-04, QUALITY-05
**Success Criteria** (what must be TRUE):
  1. Zero BFDSoundManager.Instance.PlaySFX() or BFDVOManager.instance.Play_VoiceOver() direct calls remain in the codebase (all replaced with BFDGameEvents event firing)
  2. Every SFX plays correctly across all 7 scenes: button clicks, clothing switch per item type, curtain open/close, camera shutter, sticker place/delete, photo delete
  3. Every voice-over plays correctly across all 7 scenes: customize panel VO, encouragement VO, tutorial VO, scrapbook VO
  4. BFDSoundManager and BFDVOManager each have OnDestroy methods that unsubscribe from all events (no leaked subscriptions)
  5. Unit tests from Phase 1 still pass with zero failures
**Plans**: 3/3 planned

Plans:
- [x] 02-01: Define audio events in BFDGameEvents and wire BFDSoundManager/BFDVOManager subscriptions
- [x] 02-02: Replace all ~60 SFX direct calls with event firing across ~10 consumer files
- [x] 02-03: Replace all ~25 VO direct calls with event firing across ~6 consumer files

### Phase 3: Persistence Migration
**Goal**: All player data persists in a JSON file instead of PlayerPrefs, with seamless migration of existing data on upgrade, so the persistence layer is testable, inspectable, and AI-agent-friendly
**Depends on**: Phase 2 (audio events verified; persistence is independent but phases are sequential for risk ordering)
**Requirements**: PERSIST-01, PERSIST-02, PERSIST-03, PERSIST-04, PERSIST-05, PERSIST-06, PERSIST-07, PERSIST-08
**Cross-cutting**: QUALITY-01, QUALITY-02, QUALITY-05, QUALITY-06
**Success Criteria** (what must be TRUE):
  1. A bfd_save.json file exists at Application.persistentDataPath after first launch and contains all persisted game state (tutorial flags, launch count, theme, scrapbook deletion flags)
  2. Existing PlayerPrefs data from a pre-migration build is automatically migrated to JSON on first launch of the new build with zero data loss
  3. Tutorial flags persist correctly: tutorials show on first launch, do not repeat on second launch
  4. Launch count, theme selection, and scrapbook photo deletion flags all persist correctly across app relaunches
  5. All Phase 1 unit tests still pass; new persistence tests verify JSON read/write/migration round-trip
**Plans**: 3/3 planned

Plans:
- [x] 03-01: Redirect BFDPlayerPrefManager internals from PBPlayerPrefs to BFDJsonPersistence with migration
- [x] 03-02: Replace raw PlayerPrefs.DeleteAll() with BFDPlayerPrefManager.DeleteAll()
- [x] 03-03: Update unit tests for JSON backend with migration and DeleteAll tests

### Phase 4: VFX & Tutorial Decoupling + Config Externalization
**Goal**: Particle effects and tutorials respond to gameplay events instead of direct manager calls, and all hardcoded timing/probability/pool-size values live in JSON config files editable at runtime
**Depends on**: Phase 3 (persistence layer stable; tutorials depend on persistence for flag tracking)
**Requirements**: EVENTS-01, EVENTS-02, EVENTS-03, EVENTS-04, EVENTS-05, EVENTS-06, EVENTS-07, CONFIG-01, CONFIG-02, CONFIG-03, CONFIG-04, CONFIG-05, CONFIG-06
**Cross-cutting**: QUALITY-01, QUALITY-02, QUALITY-03, QUALITY-04, QUALITY-06, QUALITY-07
**Success Criteria** (what must be TRUE):
  1. Particle effects (random outfit VFX, object poof VFX, customization complete VFX) fire at correct positions during item equip/remove via event system rather than direct calls
  2. Tutorials show in correct order with correct delays on first launch and do not repeat on second launch, driven by gameplay event subscriptions in BFDTutorialManager
  3. Modifying curtainCloseDelay in bfd_timing_config.json to 2.0 produces observably slower curtain transitions; reverting to 0.7 restores original timing
  4. Modifying hatChance in bfd_gameplay_config.json to 0.0 causes random outfit to never include a hat; reverting to 0.8 restores original behavior
  5. All Phase 1 unit tests still pass; BFDTutorialManager and BFDGameManager have OnDestroy methods that unsubscribe from all gameplay events
**Plans**: 3/3 planned

Plans:
- [x] 04-01: Wire VFX and tutorial event subscribers in BFDGameManager and BFDTutorialManager
- [x] 04-02: Replace VFX and tutorial direct calls with event firing, add gameplay events
- [x] 04-03: Externalize all hardcoded timing/probability/pool values to BFDGameConfig JSON

### Phase 5: VContainer Scopes + Low-to-Mid Dependency Singletons
**Goal**: VContainer lifetime scopes are wired up across all scenes, and low-to-mid dependency singletons are migrated to DI injection, proving the DI infrastructure works end-to-end before tackling high-risk managers
**Depends on**: Phase 4 (audio/VFX/tutorial events and config externalization must be stable before DI wiring changes resolution order)
**Requirements**: DI-LOW-01, DI-LOW-02, DI-LOW-03, DI-LOW-04, DI-LOW-05, DI-LOW-06, DI-LOW-07, DI-LOW-08
**Cross-cutting**: QUALITY-01, QUALITY-02, QUALITY-03, QUALITY-04, QUALITY-05, QUALITY-06
**Success Criteria** (what must be TRUE):
  1. BFDProjectScope (DDO LifetimeScope) successfully resolves project-lifetime services and they survive all scene transitions (GamePlayMain to Studio to ScrapBook and back)
  2. Scene-specific scopes (BFDGamePlayScope, BFDStudioScope, BFDScrapbookScope) inherit from BFDProjectScope and resolve their scene services correctly
  3. BFDScreenBlocker, BFDCurtains, BFDPopupBarbie, BFDImageProvider, BFDStickersManager, and BFDItemLockManager are accessible via [Inject] on their consumers (dual-access pattern maintained during migration)
  4. BFDSoundManager and BFDVOManager Instance properties are removed and all remaining references use VContainer injection — audio plays correctly across all 7 scenes
  5. Scene reload stress test (GamePlayMain to Studio 10 times) produces zero null refs, zero memory growth, and zero console errors
**Plans**: 4/4 planned

Plans:
- [x] 05-01: Wire VContainer LifetimeScopes with service registrations
- [x] 05-02: Migrate BFDScreenBlocker, BFDCurtains, BFDPopupBarbie to DI injection
- [x] 05-03: Migrate BFDImageProvider and BFDStickersManager to DI injection
- [x] 05-04: Inject IBFDVOService into consumers, mark Instance properties obsolete

### Phase 6: VContainer DI Migration - Game Logic Singletons
**Goal**: The remaining heavy game logic singletons are migrated to VContainer injection, completing the DI architecture so AI agents can add new modules by implementing interfaces and registering with VContainer
**Depends on**: Phase 5 (DI scopes proven; low-mid singletons migrated; dual-access pattern validated)
**Requirements**: DI-HIGH-01, DI-HIGH-02, DI-HIGH-03, DI-HIGH-04, DI-HIGH-05, DI-HIGH-06
**Cross-cutting**: QUALITY-01, QUALITY-02, QUALITY-03, QUALITY-04, QUALITY-05, QUALITY-06, QUALITY-07
**Success Criteria** (what must be TRUE):
  1. BFDGameManager initializes correctly via VContainer IStartable with explicit ordering — game starts identically to pre-refactoring behavior (splash, bundle loading, character spawn, tutorial triggers)
  2. BFDStudioManager and BFDTutorialManager work via injection — photo capture, sticker placement, and tutorial progression all function correctly
  3. BFDCameraScript and BFDUIManager work via injection — camera zooms on item category selection and UI panels show/hide correctly
  4. BFDClothingHandler keeps its Instance pattern but is accessible via IBFDClothingHandler interface for all injected consumers
  5. Character matrix tested: all 4 ethnicities x 4 body types with full equip cycle (Hat, Glasses, Top, Jacket, Bottom, Shoes + patterns + colors) produce identical results to pre-refactoring behavior
**Plans**: 4/4 planned

Plans:
- [x] 06-01: Register game logic singletons in scopes, BFDClothingHandler implements IBFDClothingHandler
- [x] 06-02: Inject BFDTutorialManager, BFDCameraScript, BFDStudioManager into consumers
- [x] 06-03: Inject IBFDClothingHandler and BFDUIManager into consumers
- [x] 06-04: Mark game logic singleton Instance properties [Obsolete], final cleanup

## Progress

**Execution Order:**
Phases execute in numeric order: 1 -> 2 -> 3 -> 4 -> 5 -> 6

| Phase | Plans Complete | Status | Completed |
|-------|---------------|--------|-----------|
| 1. Unit Tests for Critical Paths | 2/2 | Complete | Phase 1 |
| 2. Audio Decoupling via Events | 3/3 | Complete | Phase 2 |
| 3. Persistence Migration | 3/3 | Complete | Phase 3 |
| 4. VFX & Tutorial Decoupling + Config Externalization | 3/3 | Complete | Phase 4 |
| 5. VContainer Scopes + Low-to-Mid Singletons | 4/4 | Complete | Phase 5 |
| 6. VContainer DI Migration - Game Logic Singletons | 4/4 | Complete | Phase 6 |

## Post-Phase-6 Future Work

| Work Item | Status | Branch | Completed |
|-----------|--------|--------|-----------|
| FW-1: BFDCharacter + BFDClothingHandler DI Migration | Complete | feature/ai-compatible-fw1-character-di | 2026-02-12 |
| FW-2: IBFDGameState Facade (interface + impl) | Complete | feature/ai-compatible-fw1-character-di | 2026-02-12 |
| FW-2: Migrate BFDConstants consumers to IBFDGameState | Not Started | — | — |
| FW-3: Centralize Scene Transitions | Not Started | — | — |
| Deferred Save System (bfd_save.json) | Complete | feature/ai-compatible-fw1-character-di | 2026-02-12 |
| Ethnicity/BodyType VContainer Scopes | Not Started | — | — |
