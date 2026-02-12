# Architectural Refactoring Plan — Make BFD AI-Ready

## Context

The Barbie Fashion Designer codebase is a tightly coupled Unity mobile game with 18+ singletons, 242+ `Instance` references, static state as inter-scene data bus, and god-object managers. The goal is to refactor the architecture so AI agents can easily add new modules — without changing any gameplay behavior.

**Key decisions:**
- **DI Framework:** VContainer (lightweight, mobile-friendly)
- **Keep:** pblib, DOTween, Spine, all C# enums, BFDConstants static state, BFDCharacter/BFDClothingHandler singletons (behind interfaces)
- **Replace:** Most singletons → DI-injected interfaces, PlayerPrefs → JSON persistence, direct audio/VFX/tutorial calls → events
- **Verification:** Unit tests for critical paths + manual testing all 7 scenes per phase

---

## Inviolable Quality Guardrails

These constraints apply to EVERY phase. Any violation is a hard stop — revert and fix before proceeding.

### 1. Zero Gameplay Changes
- No visual differences — same sprites, same animations, same timing, same positions
- No behavioral differences — same item equip flow, same random outfit probabilities, same tutorial triggers
- No new user-facing UI or removed UI elements
- The end player experience must be identical or improved in performance — never degraded

### 2. Zero New Bugs / Crashes / Errors
- No null reference exceptions from injection timing or disposal order
- No missing sounds, missing particles, missing VO
- No broken scene transitions (curtains must animate, scenes must load, no black screens)
- No orphaned coroutines accessing disposed managers
- No memory leaks from unsubscribed event handlers
- Unity console must be clean — no new errors or warnings after each phase

### 3. Zero Data Loss
- Existing PlayerPrefs data (tutorials completed, launch count, theme, scrapbook deletions) must survive the JSON migration
- Scrapbook saved photos must persist across the refactoring
- Character selection (ethnicity + body type) must persist across scene transitions

### 4. Performance — Same or Better
- No additional per-frame allocations from event dispatching (use cached delegates)
- JSON config loading happens once at startup, not per-frame
- VContainer injection overhead is negligible on mobile but must be verified with profiler
- No increase in scene load times from DI container resolution

### 5. Rollback Safety
- Each phase is a separate git branch off `feature/ai-compatible`
- Each phase merges only after full verification passes
- If ANY verification item fails, the entire phase is reverted — no partial merges

---

## Known Risks & Mitigations (from codebase audit)

### CRITICAL: Awake/Start Timing Dependencies

**Problem:** Managers access other managers' `Instance` in Start(). VContainer injection must complete before Start() runs.

| Manager | Start() accesses | Risk |
|---|---|---|
| BFDGameManager | BFDPopupBarbie.Instance, BFDTutorialManager.Instance | Null ref if not injected |
| BFDUIManager | BFDItemLockManager static methods | Safe (static, no injection needed) |
| BFDStudioManager | BFDCharacter.Instance, BFDTutorialManager.Instance | Null ref if not injected |
| BFDCharacter | BFDClothingHandler.Instance.clothingDataSO | Stays as singleton (deferred) |
| BFDClothingHandler | BFDCharacter.Instance.GetBFDBarbieAnimation() | Stays as singleton (deferred) |

**Mitigation (Phase 6):**
- Use VContainer's `IStartable` interface for explicit initialization ordering instead of relying on Unity's Awake/Start
- Keep the dual-access pattern (Instance + injection) during migration — remove Instance only after ALL consumers are verified
- BFDCharacter and BFDClothingHandler keep their Instance pattern (deferred to future work)

### CRITICAL: Coroutine Lifetime Across Scenes

**Problem:** Coroutines in BFDGameManager, BFDStudioManager, and BFDUIManager yield then access other managers. If a scene unloads mid-coroutine, the manager reference dies.

**Specific cases:**
- `BFDGameManager.ShowTutorial_ClickOnRandomOutfit_Ienum()` → yields → calls BFDVOManager, BFDPopupBarbie
- `BFDStudioManager.WaitAndShow_DontForgotToSave()` → 7-second yield → calls BFDVOManager
- `BFDStudioManager.SavePictureCoroutine()` → yields → calls BFDStickersManager

**Mitigation:**
- These coroutines already work today because DDO managers survive scene transitions. During DI migration, ensure DDO managers remain in project-lifetime scope.
- Add null-checks before post-yield manager access (defensive, but catches edge cases)
- Do NOT convert coroutines to async/await — that changes behavior and risks breaking timing

### CRITICAL: DontDestroyOnLoad Strategy

**Current DDO managers:** BFDSoundManager, BFDVOManager, BFDImageProvider, BFDCharacter (parent)

**Current flow that MUST be preserved:**
1. GamePlayMain loads → scene managers created, DDO managers already exist
2. Navigate to Studio → scene managers destroyed, DDO managers persist
3. Return to GamePlayMain → scene managers recreated fresh, DDO managers untouched
4. BFDCharacter persists between GamePlayMain and Studio (carries equipped items)

**Mitigation (Phase 6):**
- VContainer `BFDProjectScope` (DDO): BFDSoundManager, BFDVOManager, BFDImageProvider
- VContainer scene scopes inherit from project scope (can access DDO services)
- BFDCharacter keeps existing DDO pattern (deferred to future work)

### MEDIUM: Invoke() String-Based Calls (18+ locations)

**Problem:** `Invoke(nameof(Method), delay)` is string-based. If methods move to different classes, Invoke silently fails.

**Mitigation:**
- Do NOT move Invoke target methods to different classes — keep them on the same MonoBehaviour
- If a method must move, replace `Invoke(nameof(X), delay)` with coroutine equivalent before moving
- Validate all Invoke calls still fire after each sub-phase of Phase 6

### MEDIUM: Missing OnDestroy Cleanup

**Problem:** No manager has OnDestroy(). Event subscriptions added in Phases 2/4 could leak.

**Mitigation:**
- Every event subscription added must have a corresponding unsubscription in OnDestroy
- Template for all managers getting events:
  ```csharp
  void OnDestroy() {
      BFDGameEvents.OnSFXRequested -= HandleSFX;
  }
  ```
- VContainer's `IDisposable` registration handles cleanup for injected services

---

## Feasibility Summary

| Requirement | Verdict | Approach |
|---|---|---|
| 1. Separation of concerns | ~50% achievable | Extract audio/VFX/tutorials. Core dress-up triangle stays coupled. Scene transitions stay as-is. |
| 2. No singletons/static state | ~75% achievable | Most singletons → VContainer. BFDCharacter/BFDClothingHandler + BFDConstants static state deferred. |
| 3. No PlayerPrefs | 100% achievable | Abstract behind `IBFDPersistence`, JSON file backend, data migration. |
| 4. No external SDK deps | N/A — keeping pblib/DOTween/Spine | These are core frameworks, not changing. |
| 5. Event-driven architecture | ~60% achievable | Audio, VFX, tutorials → events. Core dress-up flow stays direct calls. |
| 6. Config externalization | ~60% achievable | Timings, probabilities, pool sizes → JSON. Enums stay as C#. |

### What CANNOT change safely (kept as-is)
- **BFDCharacter + BFDClothingHandler singletons** — circular dependency with 80+ cross-refs, semantic coupling
- **BFDConstants static state** — inter-scene data bus (CURRENT_ETHNICITY, CURRENT_BODY_TYPE, etc.), 20+ consumers across 7 scenes
- **Scene transition code** — duplicated across 4 files but pixel-precise curtain timing, not worth the risk
- **Core dress-up call chain** — synchronous, timing-sensitive, coroutine-based
- **BFDShadow.LateUpdate()** — post-animation bone tracking, no event alternative
- **Enum definitions** — type safety, switch statements, dictionary keys, SO serialization
- **Invoke() call sites** — methods must stay on their original MonoBehaviour

---

## Phasing Strategy (7 phases, safest → riskiest)

### Phase 0: Foundation Infrastructure (ZERO gameplay risk)
**Goal:** Add VContainer, create interfaces, build event system — nothing calls it yet.

**Files to create:**
- `Runtime/Scripts/Infrastructure/Interfaces/` — `IBFDSoundService`, `IBFDVOService`, `IBFDPersistenceService`, `IBFDVFXService`, `IBFDTutorialService`
- `Runtime/Scripts/Infrastructure/Events/BFDGameEvents.cs` — populate the empty `BFDEventManager` with C# events (audio, VFX, item equipped, tutorial triggers)
- `Runtime/Scripts/Infrastructure/Config/BFDGameConfig.cs` — loads JSON configs at startup
- `Runtime/Scripts/Infrastructure/Persistence/IBFDPersistence.cs` + `BFDJsonPersistence.cs`
- VContainer installers: `BFDProjectInstaller.cs` (project lifetime), `BFDSceneInstaller.cs` (per-scene)

**Files to modify:**
- `BarbieFashionDesigner.asmdef` — add VContainer assembly reference
- `BFDEventManager.cs` — populate with event declarations

**Package to add:**
- VContainer via UPM (`jp.hadashikick.vcontainer`)

**Verification:** Project compiles. Run in editor — all 7 scenes play identically. No new console errors/warnings.

---

### Phase 1: Unit Tests for Critical Paths (ZERO gameplay risk)
**Goal:** Write tests that capture current behavior BEFORE any refactoring touches it. These tests become the safety net.

**Test coverage targets:**
- `BFDPlayerPrefManager` — all Get/Set/Tutorial methods (mock PBPlayerPrefs)
- `BFDConstants` — SetCurrentLanguage, SetCurrentTheme, GetCurrentTheme
- `BFDClothingHandler.WearRandomCloths` — verify probability distribution (hat 80%, glasses 80%, jacket 60%)
- `BFDItemLockManager` — lock toggle behavior
- `BFDImageProvider` — image path generation, deletion tracking

**Files to create:**
- `Tests/Editor/` or `Tests/Runtime/` — test assembly with test scripts

**Verification:** All tests pass against current unchanged code. Tests establish baseline.

---

### Phase 2: Audio Decoupling via Events (VERY LOW risk)
**Goal:** Route all sound/VO through events instead of direct `BFDSoundManager.Instance` calls.

**Why this is safe:** Audio is fire-and-forget. No return value, no state dependency. If an event handler is missing, the only effect is a missing sound — easily caught in manual testing.

**Approach:**
1. Define events in `BFDGameEvents`: `OnSFXRequested(AudioClip)`, `OnVORequested(VO_Enum, int)`
2. `BFDSoundManager` subscribes in Awake, unsubscribes in OnDestroy
3. `BFDVOManager` subscribes in Awake, unsubscribes in OnDestroy
4. Replace ~60 `BFDSoundManager.Instance.PlaySFX(...)` calls → `BFDGameEvents.RaiseSFX(clip)`
5. Replace ~25 `BFDVOManager.instance.Play_VoiceOver(...)` calls → `BFDGameEvents.RaiseVO(enum, index)`

**Files to modify (~15):**
- `BFDCharacter.cs` — 7 sound calls
- `BFDCurtains.cs` — 2 calls
- `BFDCharacterSelection.cs` — 1 call
- `BFDStickers.cs` — 1 call
- `BFDUIButton.cs` — 1 call
- `BFDUILongPressController.cs` — 2 calls
- `BFDStickersManager.cs` — 1 call
- `BFDEthnicitySelection.cs` — 1 call
- `BFDPopupBarbie.cs` — 2 VO calls
- `BFDClothingHandler.cs` — 2 VO calls
- `BFDUIManager.cs` — 6 VO calls
- `BFDTutorialManager.cs` — 8 VO calls
- `BFDScrapbook.cs` — 1 VO call
- `BFDSoundManager.cs` — add subscription + OnDestroy
- `BFDVOManager.cs` — add subscription + OnDestroy

**Quality gate:** Play ALL 7 scenes. Listen for EVERY sound: button clicks, clothing switches, curtain open/close, photo capture, sticker placement, photo deletion, VO on each customize panel, VO encouragement, tutorial VO. Any missing sound = FAIL, revert and fix.

---

### Phase 3: Persistence Migration — PlayerPrefs → JSON (LOW risk)
**Goal:** Replace all PlayerPrefs with JSON file at `persistentDataPath`.

**Why this is safe:** Data is 8 tutorial flags + 1 launch counter + 1 theme index + per-image deletion flags. All simple int/string values. Worst case if migration fails: tutorials replay once.

**Approach:**
1. Implement `BFDJsonPersistence : IBFDPersistence` — reads/writes `bfd_save.json` at `Application.persistentDataPath`
2. Migration logic: on first launch with new system, read ALL existing PlayerPrefs values → write to JSON → set `"migrated": true` flag in JSON
3. Replace all `BFDPlayerPrefManager.XXX()` internals to use IBFDPersistence (keep the static API surface unchanged for now)
4. Handle 2 raw `PlayerPrefs.DeleteAll()` calls (Home.cs, BFDTutorialManager.cs) → call `BFDPlayerPrefManager.DeleteAll()` instead
5. BFDPlayerPrefManager remains as thin static adapter — callers don't change yet

**Files to modify (~3):**
- `BFDPlayerPrefManager.cs` — redirect internals to IBFDPersistence
- `BFDTutorialManager.cs` — fix raw `PlayerPrefs.DeleteAll()` → `BFDPlayerPrefManager.DeleteAll()`
- `Home.cs` — fix raw `PlayerPrefs.DeleteAll()` → `BFDPlayerPrefManager.DeleteAll()`

**Quality gate:**
1. Fresh install: tutorials show correctly on first launch
2. Complete all tutorials, relaunch: tutorials don't repeat
3. Verify `bfd_save.json` exists at `Application.persistentDataPath/`
4. Verify launch count increments correctly
5. Delete a scrapbook photo, relaunch: photo stays deleted
6. Change theme, relaunch: correct theme persists
7. Run unit tests — all pass

---

### Phase 4: VFX & Tutorial Decoupling via Events + Config Externalization (LOW-MEDIUM risk)
**Goal:** Particle effects and tutorials respond to events; hardcoded timings/probabilities move to JSON configs.

**Config files to create (in StreamingAssets/):**
```json
// bfd_timing_config.json
{
  "curtainCloseDelay": 0.7,
  "screenBlockerWait": 0.2,
  "cameraZoomDuration": 0.5,
  "selectionAnimWait": 1.5,
  "buttonAnimDelay": 0.2,
  "tutorialShowDelay": 0.5,
  "tutorialPatternWait": 0.75
}

// bfd_gameplay_config.json
{
  "randomOutfit": { "hatChance": 0.8, "glassesChance": 0.8, "jacketChance": 0.6, "themeMixChance": 0.4 },
  "uiPools": { "patternButtons": 10, "clothButtons": 10 },
  "stickers": { "freeCount": 2 },
  "scrapbook": { "initialPictureCount": 10, "dottedBoxCount": 10 }
}
```

**Event approach:**
1. VFX events: `OnVFXRequested(VFXType, Vector3 position)` — BFDGameManager subscribes
2. Tutorial events: `OnCustomizationOpened(CustomizableItemsEnum)`, `OnStudioEntered`, `OnRandomOutfitUsed` — BFDTutorialManager subscribes and decides internally
3. Tutorial Invoke() chains in BFDGameManager.Start() stay on BFDGameManager (method stays on same MonoBehaviour)

**Quality gate:**
1. First launch: all tutorials show in correct order with correct delays
2. Second launch: tutorials don't repeat
3. Particle effects fire at correct positions during item equip/remove
4. Modify `curtainCloseDelay` to `2.0` → observe slower curtain → revert to `0.7`
5. Modify `hatChance` to `0.0` → random outfit never includes hat → revert to `0.8`
6. If ANY timing feels different from before, compare video recordings before/after

---

### Phase 5: VContainer Scopes + Low-to-Mid Dependency Singletons (MEDIUM risk)
**Goal:** Set up VContainer LifetimeScopes and migrate singletons that have fewer dependencies.

**Sub-phase 5a: VContainer LifetimeScopes (ZERO runtime risk)**
- Create `BFDProjectScope` (DDO): BFDSoundManager, BFDVOManager, BFDImageProvider, BFDGameConfig, BFDJsonPersistence
- Create `BFDGamePlayScope` (GamePlayMain scene): BFDGameManager, BFDUIManager, BFDCameraScript, BFDTutorialManager
- Create `BFDStudioScope` (Studio scene): BFDStudioManager, BFDStickersManager
- Create `BFDScrapbookScope` (ScrapBook scene): BFDScrapbook
- Wire up but keep Instance property working in parallel
- Verify: Project compiles. Scopes resolve. All scenes play identically.

**Sub-phase 5b: Migrate low-dependency singletons**
- BFDScreenBlocker, BFDCurtains, BFDPopupBarbie (few references, simple lifecycle)
- Add `[Inject]` fields to consumers. Keep Instance property as fallback.
- Verify: Curtains, screen blocker, popup Barbie all work in all scenes.

**Sub-phase 5c: Migrate data/utility singletons**
- BFDImageProvider, BFDStickersManager, BFDItemLockManager
- Verify: Scrapbook loads/saves images. Stickers work in Studio. Lock icons show correctly.

**Sub-phase 5d: Migrate audio singletons (already event-driven)**
- BFDSoundManager, BFDVOManager — already decoupled via events in Phase 2
- This sub-phase removes the Instance property and switches remaining references to injection
- Verify: All audio plays correctly across all scenes.

**Quality gate per sub-phase:** Full 7-scene playthrough + unit tests. No proceeding until clean.

---

### Phase 6: VContainer DI Migration — Game Logic Singletons (HIGH risk)
**Goal:** Migrate the heavier game logic singletons to VContainer injection.

**Sub-phase 6a: Migrate game logic singletons**
- BFDGameManager, BFDStudioManager, BFDTutorialManager
- For BFDGameManager.Start() Invoke chains: use VContainer `IStartable` for explicit ordering
- Verify: Game initializes correctly. Studio photo capture works. Tutorials trigger correctly.

**Sub-phase 6b: Migrate heavy-coupling singletons**
- BFDCameraScript, BFDUIManager
- These have heavy coupling to BFDClothingHandler — inject BFDClothingHandler via its interface (IBFDClothingHandler), but BFDClothingHandler itself keeps its Instance pattern
- Verify: Camera zooms correctly on item category selection. UI panels show/hide correctly.

**Quality gate per sub-phase:** Full 7-scene playthrough + unit tests. No proceeding until clean.

---

## Critical Files Reference

| File | Role | Phases Affected |
|---|---|---|
| `BFDEventManager.cs` | Empty → event hub | 0, 2, 4 |
| `BFDConstants.cs` | Static state + enums (stays as-is) | 3 (config only) |
| `BFDPlayerPrefManager.cs` | PlayerPrefs wrapper | 3 |
| `BFDCharacter.cs` | Core character (keeps singleton) | 2, 4 |
| `BFDClothingHandler.cs` | God object (keeps singleton) | 2, 3, 4 |
| `BFDUIManager.cs` | UI + game state mutation | 2, 4, 6b |
| `BFDGameManager.cs` | Init + effects + tutorials | 2, 3, 4, 6a |
| `BFDSoundManager.cs` | Audio singleton | 2, 5d |
| `BFDVOManager.cs` | Voice-over singleton | 2, 5d |
| `BFDStudioManager.cs` | Photo studio | 3, 4, 6a |
| `BFDTutorialManager.cs` | Tutorial system | 3, 4, 6a |
| `BFDSplashScript.cs` | Splash init | 3 |
| `BFDImageProvider.cs` | Scrapbook I/O | 3, 5c |
| `BFDCameraScript.cs` | Camera zoom | 3, 6b |

---

## Verification Strategy

### Per-Phase Verification (MANDATORY before merge)
1. **Automated:** Run full unit test suite (from Phase 1)
2. **Unity Console:** Zero new errors, zero new warnings
3. **Manual playthrough checklist:**
   - [ ] Home → Splash loads bundles without error
   - [ ] Ethnicity selection screen — all 4 ethnicities selectable
   - [ ] BodyType selection screen — all 4 body types selectable
   - [ ] GamePlayMain: equip each item type (Hat, Glasses, Top, Jacket, Bottom, Shoes)
   - [ ] Apply pattern to Top and Bottom
   - [ ] Apply color to item
   - [ ] Random outfit button works (multiple presses)
   - [ ] Navigate to Studio, take photo
   - [ ] Add stickers in Studio
   - [ ] Navigate to ScrapBook, view saved photos
   - [ ] Delete a photo from ScrapBook
   - [ ] Back navigation through all scenes
   - [ ] Curtain animations play correctly (no stutter, no skip)
   - [ ] ALL sound effects play (button clicks, clothing switch per item type, curtains, camera shutter, sticker place/delete, photo delete)
   - [ ] ALL voice-overs play (customize panel VO, encouragement VO, tutorial VO, scrapbook VO)
   - [ ] Tutorials: show on first launch, don't repeat on second launch
   - [ ] No visual glitches (sprites positioned correctly, sorting order correct, no z-fighting)

### Final Verification (After Phase 6)
- **Full regression on iOS simulator + Android emulator**
- **Character matrix:** Test all 4 ethnicities × 4 body types = 16 combinations
- **Theme matrix:** Test all 8 themes — verify themed items load correctly from bundles
- **User flow matrix:** Test free user vs paid user — lock icons show, monetization popup triggers
- **Performance profiling:** Compare frame time before/after on target mobile device
- **Memory profiling:** Check for leaked event subscriptions
- **Scene reload stress test:** GamePlayMain → Studio → GamePlayMain → Studio (repeat 10x)
- **Cold start test:** Uninstall, install fresh, verify first-launch experience
- **Migration test:** Install old build, interact, install new build over it — verify data persists

---

## Git Strategy

**Base branch:** `feature/ai-compatible` (all work branches off and merges back into this branch — NEVER into main)

```
feature/ai-compatible
 └── feature/ai-compatible-refactor-phase-0-foundation
 └── feature/ai-compatible-refactor-phase-1-tests
 └── feature/ai-compatible-refactor-phase-2-audio-events
 └── feature/ai-compatible-refactor-phase-3-persistence
 └── feature/ai-compatible-refactor-phase-4-events-config
 └── feature/ai-compatible-refactor-phase-5a-vcontainer-scopes
 └── feature/ai-compatible-refactor-phase-5b-low-dep-singletons
 └── feature/ai-compatible-refactor-phase-5c-data-singletons
 └── feature/ai-compatible-refactor-phase-5d-audio-singletons
 └── feature/ai-compatible-refactor-phase-6a-game-logic-singletons
 └── feature/ai-compatible-refactor-phase-6b-heavy-coupling-singletons
```

Each branch is created from `feature/ai-compatible` and merges back into `feature/ai-compatible` only after full verification.

---

## Unity-Specific Gotchas Discovered During Implementation

### Interface Null Check on Destroyed MonoBehaviour
`IBFDCharacter ch != null` returns TRUE for destroyed Unity objects. Must cast: `ch is UnityEngine.Object obj && obj != null`. Applied in BFDClothingHandler.Character property.

### OnApplicationQuit in Editor
May not fire reliably on DDO objects when stopping Play mode. BFDProjectScope uses OnDestroy as safety net for flush.

### Destroy() is Deferred
`Destroy(go)` doesn't execute until end of frame. BFDGameManager.Start() clears static Instance refs BEFORE calling Destroy to prevent stale references.

---

## Future Work Status

### FW-1: Migrate BFDCharacter + BFDClothingHandler to VContainer DI
**Status:** COMPLETE (implemented on `feature/ai-compatible-fw1-character-di`)
**Commits:** `4dd8a2d8`, `1fbd197a`, `68392b43`
**Implementation:**
- BFDCharacter implements IBFDCharacter
- BFDClothingHandler implements IBFDClothingData (clothing data provider)
- BFDCharacterProvider singleton manages current character instance
- Instance properties marked [Obsolete] but retained for dual-access fallback
- Character lifecycle: set by BFDGameManager after spawn, cleared before destroy

### FW-2: Migrate BFDConstants Static State to Injectable BFDGameState
**Status:** PARTIAL (facade added, consumers not migrated)
**Commits:** `d1a1ddd6`, `14f5f384`
**Implementation:**
- IBFDGameState interface created with 7 properties mirroring BFDConstants static fields
- BFDGameState singleton implements IBFDGameState, delegates to BFDConstants
- Registered in BFDProjectScope
- No consumers migrated yet — all code still accesses BFDConstants directly

### FW-3: Centralize Scene Transitions
**Status:** NOT STARTED (deferred)
