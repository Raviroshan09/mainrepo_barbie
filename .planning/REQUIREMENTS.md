# Requirements — BFD Architecture Refactoring

## v1 Requirements

### Testing (TEST)

- [ ] **TEST-01**: Unit tests exist for BFDPlayerPrefManager — all Get/Set/Tutorial methods verified against PBPlayerPrefs wrapper behavior
- [ ] **TEST-02**: Unit tests exist for BFDConstants — SetCurrentLanguage, SetCurrentTheme, GetCurrentTheme produce correct static state
- [ ] **TEST-03**: Unit tests exist for BFDClothingHandler.WearRandomCloths — probability distribution (hat 80%, glasses 80%, jacket 60%, themeMix 40%) verified statistically
- [ ] **TEST-04**: Unit tests exist for BFDItemLockManager — lock toggle behavior and free/paid gating verified
- [ ] **TEST-05**: Unit tests exist for BFDImageProvider — image path generation, deletion tracking, and default image detection verified

### Audio Decoupling (AUDIO)

- [ ] **AUDIO-01**: All ~60 BFDSoundManager.Instance.PlaySFX() calls replaced with BFDGameEvents.RaiseSFX() event firing
- [ ] **AUDIO-02**: All ~25 BFDVOManager.instance.Play_VoiceOver() calls replaced with BFDGameEvents.RaiseVO() event firing
- [ ] **AUDIO-03**: BFDSoundManager subscribes to BFDGameEvents audio events in Awake and unsubscribes in OnDestroy
- [ ] **AUDIO-04**: BFDVOManager subscribes to BFDGameEvents VO events in Awake and unsubscribes in OnDestroy
- [ ] **AUDIO-05**: Every SFX (button clicks, clothing switch per item type, curtains, camera shutter, sticker place/delete, photo delete) plays correctly across all 7 scenes
- [ ] **AUDIO-06**: Every VO (customize panel VO, encouragement VO, tutorial VO, scrapbook VO) plays correctly across all 7 scenes

### Persistence (PERSIST)

- [ ] **PERSIST-01**: BFDJsonPersistence reads/writes bfd_save.json at Application.persistentDataPath
- [ ] **PERSIST-02**: BFDPlayerPrefManager internals redirected to IBFDPersistenceService (static API surface unchanged)
- [ ] **PERSIST-03**: Data migration logic reads existing PlayerPrefs values on first launch → writes to JSON → sets migrated flag
- [ ] **PERSIST-04**: Raw PlayerPrefs.DeleteAll() calls in Home.cs and BFDTutorialManager.cs replaced with BFDPlayerPrefManager.DeleteAll()
- [ ] **PERSIST-05**: Tutorial flags persist correctly (show on first launch, don't repeat on second launch)
- [ ] **PERSIST-06**: Launch count increments correctly across relaunches
- [ ] **PERSIST-07**: Scrapbook photo deletion flags persist correctly across relaunches
- [ ] **PERSIST-08**: Theme selection persists correctly across relaunches

### Event Decoupling — VFX & Tutorials (EVENTS)

- [ ] **EVENTS-01**: VFX events defined in BFDGameEvents (OnRandomOutfitVFXRequested, OnObjectPoofVFXRequested, OnCustomizationCompleteVFXRequested)
- [ ] **EVENTS-02**: Tutorial events defined in BFDGameEvents (OnCustomizationOpened, OnStudioEntered, OnRandomOutfitUsed)
- [ ] **EVENTS-03**: Particle effect calls in BFDCharacter and BFDClothingHandler replaced with VFX event firing
- [ ] **EVENTS-04**: Tutorial trigger calls replaced with gameplay event firing; BFDTutorialManager subscribes and decides internally
- [ ] **EVENTS-05**: BFDTutorialManager subscribes to gameplay events in Awake and unsubscribes in OnDestroy
- [ ] **EVENTS-06**: Tutorial Invoke() chains in BFDGameManager.Start() remain on BFDGameManager (methods stay on same MonoBehaviour)
- [ ] **EVENTS-07**: All particle effects fire at correct positions during item equip/remove

### Config Externalization (CONFIG)

- [ ] **CONFIG-01**: BFDGameConfig loads bfd_timing_config.json and bfd_gameplay_config.json from StreamingAssets at startup
- [ ] **CONFIG-02**: Hardcoded timing values (curtainCloseDelay, screenBlockerWait, cameraZoomDuration, selectionAnimWait, buttonAnimDelay, tutorialShowDelay, tutorialPatternWait) replaced with BFDGameConfig reads
- [ ] **CONFIG-03**: Hardcoded random outfit probabilities (hat 0.8, glasses 0.8, jacket 0.6, themeMix 0.4) replaced with BFDGameConfig reads
- [ ] **CONFIG-04**: Hardcoded UI pool sizes (patternButtons 10, clothButtons 10) replaced with BFDGameConfig reads
- [ ] **CONFIG-05**: Hardcoded sticker free count (2) and scrapbook counts (initialPicture 10, dottedBox 10) replaced with BFDGameConfig reads
- [ ] **CONFIG-06**: Modifying config JSON values at runtime produces observable behavior changes (verifiable in editor)

### DI Scopes & Low-Mid Singletons (DI-LOW)

- [ ] **DI-LOW-01**: BFDProjectScope (DDO LifetimeScope) registers project-lifetime services: BFDSoundManager, BFDVOManager, BFDImageProvider, BFDGameConfig, BFDJsonPersistence
- [ ] **DI-LOW-02**: BFDGamePlayScope (scene LifetimeScope) inherits from BFDProjectScope and registers GamePlayMain scene services
- [ ] **DI-LOW-03**: BFDStudioScope (scene LifetimeScope) inherits from BFDProjectScope and registers Studio scene services
- [ ] **DI-LOW-04**: BFDScrapbookScope (scene LifetimeScope) inherits from BFDProjectScope and registers ScrapBook scene services
- [ ] **DI-LOW-05**: BFDScreenBlocker, BFDCurtains, BFDPopupBarbie migrated to VContainer injection with [Inject] fields on consumers
- [ ] **DI-LOW-06**: BFDImageProvider, BFDStickersManager, BFDItemLockManager migrated to VContainer injection
- [ ] **DI-LOW-07**: BFDSoundManager and BFDVOManager Instance properties removed; all remaining references switched to injection
- [ ] **DI-LOW-08**: Dual-access pattern maintained during migration (Instance + injection in parallel until verified)

### DI Migration — Game Logic (DI-HIGH)

- [ ] **DI-HIGH-01**: BFDGameManager migrated to VContainer injection; Start() Invoke chains use VContainer IStartable for explicit ordering
- [ ] **DI-HIGH-02**: BFDStudioManager migrated to VContainer injection
- [ ] **DI-HIGH-03**: BFDTutorialManager migrated to VContainer injection
- [ ] **DI-HIGH-04**: BFDCameraScript migrated to VContainer injection
- [ ] **DI-HIGH-05**: BFDUIManager migrated to VContainer injection; BFDClothingHandler accessed via IBFDClothingHandler interface
- [ ] **DI-HIGH-06**: BFDClothingHandler keeps its Instance pattern but is accessible via IBFDClothingHandler for injected consumers

### Cross-Cutting Quality (QUALITY)

- [ ] **QUALITY-01**: Zero new Unity console errors or warnings after each phase
- [ ] **QUALITY-02**: All 7 scenes play identically — no visual, behavioral, or timing differences
- [ ] **QUALITY-03**: No per-frame allocations from event dispatching (cached delegates)
- [ ] **QUALITY-04**: Every event subscription has a corresponding unsubscription in OnDestroy
- [ ] **QUALITY-05**: DDO managers (BFDSoundManager, BFDVOManager, BFDImageProvider) survive scene transitions correctly
- [ ] **QUALITY-06**: Scene reload stress test (GamePlayMain ↔ Studio 10x) — no memory growth, no null refs
- [ ] **QUALITY-07**: Character matrix tested: all 4 ethnicities × 4 body types with full equip cycle

## v2 Requirements (Deferred — Future Work)

- [ ] **FW-01**: BFDCharacter + BFDClothingHandler migrated from singletons to VContainer DI (circular dependency resolution)
- [ ] **FW-02**: BFDConstants static state migrated to injectable BFDGameState
- [ ] **FW-03**: Scene transitions centralized into BFDSceneService

## Out of Scope

- **Core dress-up call chain changes** — synchronous, timing-sensitive, coroutine-based; not worth the risk
- **Enum definition changes** — used in SO serialization, switch statements, dictionary keys
- **Invoke() call site moves** — methods must stay on their original MonoBehaviour
- **Kiddopia package changes** — pblib, DOTween, Spine kept as-is
- **CI/CD pipeline** — not part of this refactoring milestone
- **New gameplay features** — zero tolerance for behavior changes

## Traceability

| Requirement | Phase | Status |
|-------------|-------|--------|
| TEST-01 | Phase 1 | Pending |
| TEST-02 | Phase 1 | Pending |
| TEST-03 | Phase 1 | Pending |
| TEST-04 | Phase 1 | Pending |
| TEST-05 | Phase 1 | Pending |
| AUDIO-01 | Phase 2 | Pending |
| AUDIO-02 | Phase 2 | Pending |
| AUDIO-03 | Phase 2 | Pending |
| AUDIO-04 | Phase 2 | Pending |
| AUDIO-05 | Phase 2 | Pending |
| AUDIO-06 | Phase 2 | Pending |
| PERSIST-01 | Phase 3 | Pending |
| PERSIST-02 | Phase 3 | Pending |
| PERSIST-03 | Phase 3 | Pending |
| PERSIST-04 | Phase 3 | Pending |
| PERSIST-05 | Phase 3 | Pending |
| PERSIST-06 | Phase 3 | Pending |
| PERSIST-07 | Phase 3 | Pending |
| PERSIST-08 | Phase 3 | Pending |
| EVENTS-01 | Phase 4 | Pending |
| EVENTS-02 | Phase 4 | Pending |
| EVENTS-03 | Phase 4 | Pending |
| EVENTS-04 | Phase 4 | Pending |
| EVENTS-05 | Phase 4 | Pending |
| EVENTS-06 | Phase 4 | Pending |
| EVENTS-07 | Phase 4 | Pending |
| CONFIG-01 | Phase 4 | Pending |
| CONFIG-02 | Phase 4 | Pending |
| CONFIG-03 | Phase 4 | Pending |
| CONFIG-04 | Phase 4 | Pending |
| CONFIG-05 | Phase 4 | Pending |
| CONFIG-06 | Phase 4 | Pending |
| DI-LOW-01 | Phase 5 | Pending |
| DI-LOW-02 | Phase 5 | Pending |
| DI-LOW-03 | Phase 5 | Pending |
| DI-LOW-04 | Phase 5 | Pending |
| DI-LOW-05 | Phase 5 | Pending |
| DI-LOW-06 | Phase 5 | Pending |
| DI-LOW-07 | Phase 5 | Pending |
| DI-LOW-08 | Phase 5 | Pending |
| DI-HIGH-01 | Phase 6 | Pending |
| DI-HIGH-02 | Phase 6 | Pending |
| DI-HIGH-03 | Phase 6 | Pending |
| DI-HIGH-04 | Phase 6 | Pending |
| DI-HIGH-05 | Phase 6 | Pending |
| DI-HIGH-06 | Phase 6 | Pending |
| QUALITY-01 | All Phases | Pending |
| QUALITY-02 | All Phases | Pending |
| QUALITY-03 | All Phases | Pending |
| QUALITY-04 | All Phases | Pending |
| QUALITY-05 | All Phases | Pending |
| QUALITY-06 | All Phases | Pending |
| QUALITY-07 | All Phases | Pending |

---
*Last updated: 2026-02-10 during roadmap creation*
