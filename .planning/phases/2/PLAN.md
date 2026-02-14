# Phase 2: Audio Decoupling via Events — Execution Plan

## Phase Goal
All audio playback flows through a centralized event system so sound/VO managers have zero direct callers and can be replaced or extended without modifying consumer code. After this phase, zero `BFDSoundManager.Instance.PlaySFX()` or `BFDVOManager.instance.Play_VoiceOver()` direct calls remain in the codebase.

## Requirements Covered
- **AUDIO-01**: All SFX playback routed through BFDGameEvents.RaiseSFX()
- **AUDIO-02**: All VO playback routed through BFDGameEvents.RaiseVO()
- **AUDIO-03**: Encouragement VO routed through BFDGameEvents.RaiseEncouragementVO() / RaiseEncouragementVOAlways()
- **AUDIO-04**: BFDSoundManager subscribes to OnSFXRequested in Awake, unsubscribes in OnDestroy
- **AUDIO-05**: BFDVOManager subscribes to OnVORequested/OnEncouragementVORequested/OnEncouragementVOAlwaysRequested in Awake, unsubscribes in OnDestroy
- **AUDIO-06**: Zero leaked event subscriptions (OnDestroy cleanup verified)
- **QUALITY-01**: Zero new Unity console errors or warnings
- **QUALITY-02**: All 7 scenes play identically
- **QUALITY-03**: Zero memory leaks from event subscriptions
- **QUALITY-04**: Zero null reference exceptions
- **QUALITY-05**: Phase 1 unit tests still pass with zero failures

## Branch Strategy
- Branch: `feature/ai-compatible-refactor-phase-2-audio-events` off `feature/ai-compatible`
- Merge back to `feature/ai-compatible` after all verification passes

---

## Call Site Inventory

### SFX Direct Calls (22 total across 10 files)

| # | File | Line | Current Call | Replacement | AudioClip Source |
|---|------|------|-------------|-------------|------------------|
| 1 | BFDCurtains.cs | 27 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.curtainOpen)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.curtainOpen)` | BFDSoundManager field |
| 2 | BFDCurtains.cs | 33 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.curtainClose)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.curtainClose)` | BFDSoundManager field |
| 3 | BFDCharacterSelection.cs | 77 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.bodyTypeSelected)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.bodyTypeSelected)` | BFDSoundManager field |
| 4 | BFDStickers.cs | 68 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.stickerDelete)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.stickerDelete)` | BFDSoundManager field |
| 5 | BFDCharacter.cs | 337 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.hatSwitch)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.hatSwitch)` | BFDSoundManager field |
| 6 | BFDCharacter.cs | 406 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.sunglassesSwitch)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.sunglassesSwitch)` | BFDSoundManager field |
| 7 | BFDCharacter.cs | 459 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.shoesSwitch)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.shoesSwitch)` | BFDSoundManager field |
| 8 | BFDCharacter.cs | 531 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.topSwitch)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.topSwitch)` | BFDSoundManager field |
| 9 | BFDCharacter.cs | 642 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.bottomSwitch)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.bottomSwitch)` | BFDSoundManager field |
| 10 | BFDCharacter.cs | 747 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.jacketSwitch)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.jacketSwitch)` | BFDSoundManager field |
| 11 | BFDCharacter.cs | 781 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.colorSwitch)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.colorSwitch)` | BFDSoundManager field |
| 12 | BFDEthnicitySelection.cs | 64 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.barbieTileClick)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.barbieTileClick)` | BFDSoundManager field |
| 13 | BFDUILongPressController.cs | 398 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.photoDelete)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.photoDelete)` | BFDSoundManager field |
| 14 | BFDUILongPressController.cs | 419 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.photoDelete)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.photoDelete)` | BFDSoundManager field |
| 15 | BFDUIButton.cs | 34 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.buttonClick)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.buttonClick)` | BFDSoundManager field |
| 16 | BFDStudioManager.cs | 113 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.bgSwitch)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.bgSwitch)` | BFDSoundManager field |
| 17 | BFDStudioManager.cs | 123 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.cameraShutter)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.cameraShutter)` | BFDSoundManager field |
| 18 | BFDGameManager.cs | 148 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.randomButton)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.randomButton)` | BFDSoundManager field |
| 19 | BFDGameManager.cs | 167 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.puffAnimation)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.puffAnimation)` | BFDSoundManager field |
| 20 | BFDGameManager.cs | 189 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.particleAnimation)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.particleAnimation)` | BFDSoundManager field |
| 21 | BFDUIManager.cs | 303 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.selectionScreenSlideIn)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.selectionScreenSlideIn)` | BFDSoundManager field |
| 22 | BFDUIManager.cs | 347 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.zoomOut)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.zoomOut)` | BFDSoundManager field |
| 23 | BFDStickersManager.cs | 76 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.stickerClick)` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.stickerClick)` | BFDSoundManager field |

**SFX non-PlaySFX references (DO NOT REPLACE — not audio playback calls):**

| File | Line | Reference | Action |
|------|------|-----------|--------|
| BFDEthnicitySelection.cs | 121-124 | `BFDSoundManager.Instance != null` / `Destroy(...)` / `= null` | **KEEP AS-IS** — This is DDO manager cleanup on game exit, not audio playback |

### VO Direct Calls (25 total across 8 files)

**Simple Play_VoiceOver calls (17):**

| # | File | Line | Current Call | Replacement |
|---|------|------|-------------|-------------|
| 1 | BFDUIManager.cs | 83 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Headwear)` | `BFDGameEvents.RaiseVO(VO_Enum.Headwear)` |
| 2 | BFDUIManager.cs | 88 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Eyewear)` | `BFDGameEvents.RaiseVO(VO_Enum.Eyewear)` |
| 3 | BFDUIManager.cs | 93 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Tops)` | `BFDGameEvents.RaiseVO(VO_Enum.Tops)` |
| 4 | BFDUIManager.cs | 99 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Jackets)` | `BFDGameEvents.RaiseVO(VO_Enum.Jackets)` |
| 5 | BFDUIManager.cs | 104 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Bottoms)` | `BFDGameEvents.RaiseVO(VO_Enum.Bottoms)` |
| 6 | BFDUIManager.cs | 109 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Footwear)` | `BFDGameEvents.RaiseVO(VO_Enum.Footwear)` |
| 7 | BFDTutorialManager.cs | 74 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.NowPickTheColorYouLikeMost)` | `BFDGameEvents.RaiseVO(VO_Enum.NowPickTheColorYouLikeMost)` |
| 8 | BFDTutorialManager.cs | 93 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.PlayWithPatternsPickTheCutest)` | `BFDGameEvents.RaiseVO(VO_Enum.PlayWithPatternsPickTheCutest)` |
| 9 | BFDTutorialManager.cs | 111 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.HmmLetsChangeTheBGPickNewOne)` | `BFDGameEvents.RaiseVO(VO_Enum.HmmLetsChangeTheBGPickNewOne)` |
| 10 | BFDTutorialManager.cs | 131 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.OooLetsTrySomethingFunTapTap)` | `BFDGameEvents.RaiseVO(VO_Enum.OooLetsTrySomethingFunTapTap)` |
| 11 | BFDStudioManager.cs | 87 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.AndClickClickClick)` | `BFDGameEvents.RaiseVO(VO_Enum.AndClickClickClick)` |
| 12 | BFDStudioManager.cs | 99 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.AndClickClickClick)` | `BFDGameEvents.RaiseVO(VO_Enum.AndClickClickClick)` |
| 13 | BFDStudioManager.cs | 126 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.TimeToAddStickers)` | `BFDGameEvents.RaiseVO(VO_Enum.TimeToAddStickers)` |
| 14 | BFDStudioManager.cs | 155 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.DontForgetToSaveYourNewLook)` | `BFDGameEvents.RaiseVO(VO_Enum.DontForgetToSaveYourNewLook)` |
| 15 | BFDScrapbook.cs | 85 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.KeepStylingToCreateYourVeryOwnLookBook)` | `BFDGameEvents.RaiseVO(VO_Enum.KeepStylingToCreateYourVeryOwnLookBook)` |
| 16 | BFDSplashScript.cs | 92 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.BarbieFashionDesigner)` | `BFDGameEvents.RaiseVO(VO_Enum.BarbieFashionDesigner)` |
| 17 | BFDPopupBarbie.cs | 50 | `BFDVOManager.instance.Play_VoiceOver(voEnum, randomVOIndex)` | `BFDGameEvents.RaiseVO(voEnum, randomVOIndex)` |

**Encouragement VO calls (3):**

| # | File | Line | Current Call | Replacement |
|---|------|------|-------------|-------------|
| 18 | BFDClothingHandler.cs | 181 | `BFDVOManager.instance.PlayRandomEncouragementVO_NonFrequent()` | `BFDGameEvents.RaiseEncouragementVO()` |
| 19 | BFDClothingHandler.cs | 191 | `BFDVOManager.instance.PlayRandomEncouragementVO_NonFrequent()` | `BFDGameEvents.RaiseEncouragementVO()` |
| 20 | BFDStickersManager.cs | 78 | `BFDVOManager.instance.PlayRandomEncouragementVO_NonFrequent()` | `BFDGameEvents.RaiseEncouragementVO()` |

**VO utility calls that need special handling (5):**

| # | File | Line | Current Call | Action |
|---|------|------|-------------|--------|
| 21 | BFDPopupBarbie.cs | 48 | `BFDVOManager.instance.Get_Random_VoiceOver_Index(voEnum)` | **KEEP AS-IS** — Returns int, needed for sync with animation timing; cannot be event-based |
| 22 | BFDPopupBarbie.cs | 49 | `BFDVOManager.instance.Get_VoiceOver_Length(voEnum, randomVOIndex)` | **KEEP AS-IS** — Returns float, needed for animation timing |
| 23 | BFDPopupBarbie.cs | 110 | `BFDVOManager.instance.Get_Random_Encouragement_VO()` | **KEEP AS-IS** — Returns VO_Enum, needed for follow-up PlayPopupAnimation_WithAudio |
| 24 | BFDGameManager.cs | 128 | `BFDVOManager.instance.Get_VoiceOver_Length(VO_Enum.OooLetsTrySomethingFunTapTap, 0)` | **KEEP AS-IS** — Returns float, needed for WaitForSeconds duration |
| 25 | BFDSplashScript.cs | 91 | `BFDVOManager.instance.LoadAll_AudioClips()` | **KEEP AS-IS** — Initialization call, not audio playback |

**VO non-playback references (DO NOT REPLACE):**

| File | Line | Reference | Action |
|------|------|-----------|--------|
| BFDEthnicitySelection.cs | 115-118 | `BFDVOManager.instance != null` / `Destroy(...)` / `= null` | **KEEP AS-IS** — DDO manager cleanup on game exit |

---

## Plan 02-01: Wire BFDSoundManager/BFDVOManager Event Subscriptions

### Goal
Wire BFDSoundManager and BFDVOManager to subscribe to BFDGameEvents audio events. After this plan, the event infrastructure is ready for consumers to fire events into.

### Tasks

#### Task 1: Add event subscription to BFDSoundManager
**File to modify:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSoundManager.cs`

**Changes:**

1. In `Awake()`, after the existing singleton setup and `audioSource = GetComponent<AudioSource>()`, add:
```csharp
BFDGameEvents.OnSFXRequested += PlaySFX;
```

2. Add `OnDestroy()` method:
```csharp
private void OnDestroy()
{
    BFDGameEvents.OnSFXRequested -= PlaySFX;
}
```

**Key decisions:**
- Subscribe in Awake (not OnEnable) because the singleton pattern prevents re-enabling
- `PlaySFX(AudioClip)` signature already matches `Action<AudioClip>` — no adapter needed
- Subscribe AFTER the duplicate-instance check (`if (Instance == null)` block) so only the surviving instance subscribes
- The subscription must be inside the `if (Instance == null)` block to prevent duplicate subscriptions when a second instance is created and immediately destroyed

**Exact Awake() change:**
```csharp
private void Awake()
{
    if (Instance == null)
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BFDGameEvents.OnSFXRequested += PlaySFX;  // <-- ADD
    }
    else
    {
        Destroy(gameObject);
    }
    audioSource = GetComponent<AudioSource>();
}
```

**IMPORTANT:** The `audioSource = GetComponent<AudioSource>()` line must remain OUTSIDE the if/else (as it currently is). Moving it inside the `if` block would cause the destroyed duplicate to skip it, but since the duplicate is destroyed anyway, this is fine. However, to match the original behavior exactly, keep it outside.

**Wait — re-checking:** The original code has `audioSource = GetComponent<AudioSource>()` outside the if/else, meaning even the duplicate instance sets it before being destroyed. This is harmless. But we must put our subscription INSIDE the `if` block so only the primary instance subscribes.

**Acceptance criteria:**
- [ ] BFDSoundManager compiles without errors
- [ ] OnSFXRequested subscription is inside the surviving-instance block
- [ ] OnDestroy unsubscribes to prevent leaked subscriptions

---

#### Task 2: Add event subscription to BFDVOManager
**File to modify:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDVOManager.cs`

**Changes:**

1. In `Awake()`, inside the `if (instance == null)` block, after existing setup, add:
```csharp
BFDGameEvents.OnVORequested += Play_VoiceOver;
BFDGameEvents.OnEncouragementVORequested += PlayRandomEncouragementVO_NonFrequent;
BFDGameEvents.OnEncouragementVOAlwaysRequested += PlayRandomEncouragementVO;
```

2. Add `OnDestroy()` method:
```csharp
private void OnDestroy()
{
    BFDGameEvents.OnVORequested -= Play_VoiceOver;
    BFDGameEvents.OnEncouragementVORequested -= PlayRandomEncouragementVO_NonFrequent;
    BFDGameEvents.OnEncouragementVOAlwaysRequested -= PlayRandomEncouragementVO;
}
```

**Key decisions:**
- `Play_VoiceOver(VO_Enum, int)` matches `Action<VO_Enum, int>` signature — direct subscription
- `PlayRandomEncouragementVO_NonFrequent()` matches `Action` — direct subscription to `OnEncouragementVORequested`
- `PlayRandomEncouragementVO()` matches `Action` — direct subscription to `OnEncouragementVOAlwaysRequested`
- Subscribe inside `if (instance == null)` block (after `DontDestroyOnLoad` and dictionary init)

**Exact Awake() change:**
```csharp
void Awake()
{
    if (instance == null)
    {
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    else
    {
        Destroy(gameObject);
        return;
    }
    audioSource = GetComponent<AudioSource>();
    if (audioSource == null)
    {
        Debug.LogError("AudioSource component is missing on BFDVOManager.");
    }

    // Initialize the voiceClips dictionary
    voiceClips = new SerializedDictionary<VO_Enum, AudioClip[]>();
    lastEncouragement = Random.Range(0, 4);

    // Subscribe to audio events
    BFDGameEvents.OnVORequested += Play_VoiceOver;
    BFDGameEvents.OnEncouragementVORequested += PlayRandomEncouragementVO_NonFrequent;
    BFDGameEvents.OnEncouragementVOAlwaysRequested += PlayRandomEncouragementVO;
}
```

**Note:** Since the `else` block has `return;`, the subscription code placed after the if/else will only execute for the surviving instance. This is correct.

**Acceptance criteria:**
- [ ] BFDVOManager compiles without errors
- [ ] All three event subscriptions are in place
- [ ] OnDestroy unsubscribes all three events

---

#### Task 3: Verify compilation and existing test pass
- Compile the project — zero errors
- Run Phase 1 unit tests — all 79 tests pass (no regressions)
- Play GamePlayMain scene briefly — audio still works via direct calls (event subscriptions are added but nothing fires events yet)

---

#### Task 4: Commit Plan 02-01
- Atomic commit: `refactor: wire BFDSoundManager/BFDVOManager event subscriptions with OnDestroy cleanup`

---

## Plan 02-02: Replace All SFX Direct Calls with Event Firing

### Goal
Replace all 23 `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.xxx)` calls across 10 consumer files with `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.xxx)`.

### Important Design Decision: AudioClip Source

All SFX calls follow the pattern `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.clipName)`. The AudioClip fields (buttonClick, hatSwitch, etc.) are serialized on the BFDSoundManager prefab. In this phase, we ONLY replace `.PlaySFX(...)` with `BFDGameEvents.RaiseSFX(...)`. The AudioClip still comes from `BFDSoundManager.Instance.clipName`.

This means consumer files still reference `BFDSoundManager.Instance` to get the AudioClip. This is intentional — fully removing the Instance reference happens in Phase 5d when BFDSoundManager is migrated to VContainer injection. For Phase 2, we decouple the *playback mechanism* (event-driven) while keeping the *clip source* (singleton field access).

### Tasks

#### Task 1: Replace SFX calls in BFDCharacter.cs (7 calls)
**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCharacter.cs`

| Line | Before | After |
|------|--------|-------|
| 337 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.hatSwitch);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.hatSwitch);` |
| 406 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.sunglassesSwitch);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.sunglassesSwitch);` |
| 459 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.shoesSwitch);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.shoesSwitch);` |
| 531 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.topSwitch);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.topSwitch);` |
| 642 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.bottomSwitch);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.bottomSwitch);` |
| 747 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.jacketSwitch);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.jacketSwitch);` |
| 781 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.colorSwitch);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.colorSwitch);` |

---

#### Task 2: Replace SFX calls in BFDGameManager.cs (3 calls)
**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs`

| Line | Before | After |
|------|--------|-------|
| 148 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.randomButton);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.randomButton);` |
| 167 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.puffAnimation);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.puffAnimation);` |
| 189 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.particleAnimation);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.particleAnimation);` |

---

#### Task 3: Replace SFX calls in BFDUIManager.cs (2 calls)
**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDUIManager.cs`

| Line | Before | After |
|------|--------|-------|
| 303 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.selectionScreenSlideIn);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.selectionScreenSlideIn);` |
| 347 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.zoomOut);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.zoomOut);` |

---

#### Task 4: Replace SFX calls in BFDStudioManager.cs (2 calls)
**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDStudioManager.cs`

| Line | Before | After |
|------|--------|-------|
| 113 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.bgSwitch);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.bgSwitch);` |
| 123 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.cameraShutter);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.cameraShutter);` |

---

#### Task 5: Replace SFX calls in BFDCurtains.cs (2 calls)
**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDCurtains.cs`

| Line | Before | After |
|------|--------|-------|
| 27 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.curtainOpen);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.curtainOpen);` |
| 33 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.curtainClose);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.curtainClose);` |

---

#### Task 6: Replace SFX calls in BFDUILongPressController.cs (2 calls)
**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/BFDUILongPressController.cs`

| Line | Before | After |
|------|--------|-------|
| 398 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.photoDelete);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.photoDelete);` |
| 419 | `BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.photoDelete);` | `BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.photoDelete);` |

---

#### Task 7: Replace SFX calls in remaining single-call files (4 files, 1 call each)

**BFDUIButton.cs** line 34:
```
Before: if (canPlayClickSound) BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.buttonClick);
After:  if (canPlayClickSound) BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.buttonClick);
```

**BFDCharacterSelection.cs** line 77:
```
Before: BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.bodyTypeSelected);
After:  BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.bodyTypeSelected);
```

**BFDStickers.cs** line 68:
```
Before: BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.stickerDelete);
After:  BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.stickerDelete);
```

**BFDEthnicitySelection.cs** line 64:
```
Before: BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.barbieTileClick);
After:  BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.barbieTileClick);
```

**BFDStickersManager.cs** line 76:
```
Before: BFDSoundManager.Instance.PlaySFX(BFDSoundManager.Instance.stickerClick);
After:  BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.stickerClick);
```

---

#### Task 8: Verify zero remaining PlaySFX direct calls
Run grep: `BFDSoundManager.Instance.PlaySFX` — should return ZERO results.
Run grep: `BFDSoundManager.Instance` — should return ONLY:
- BFDSoundManager.cs itself (Instance field, Awake setter)
- AudioClip field accesses (`BFDSoundManager.Instance.hatSwitch`, etc.) — these are expected, removed in Phase 5d
- BFDEthnicitySelection.cs Destroy/null cleanup (3 lines)

---

#### Task 9: Verify and commit Plan 02-02
- Compile — zero errors
- Run Phase 1 tests — all 79 pass
- Manual test: Play GamePlayMain scene, click category buttons — hear SFX via events
- Atomic commit: `refactor: replace all SFX direct calls with BFDGameEvents.RaiseSFX across 10 files`

---

## Plan 02-03: Replace All VO Direct Calls with Event Firing

### Goal
Replace all VO direct `Play_VoiceOver()` and `PlayRandomEncouragementVO_NonFrequent()` calls with event firing. After this plan, zero VO playback calls go through `BFDVOManager.instance` directly.

### Important: Calls That Stay as Direct

Five `BFDVOManager.instance` calls CANNOT be replaced with events because they return values needed by the caller:
1. `Get_Random_VoiceOver_Index(voEnum)` — returns `int` (BFDPopupBarbie.cs:48)
2. `Get_VoiceOver_Length(voEnum, index)` — returns `float` (BFDPopupBarbie.cs:49, BFDGameManager.cs:128)
3. `Get_Random_Encouragement_VO()` — returns `VO_Enum` (BFDPopupBarbie.cs:110)
4. `LoadAll_AudioClips()` — initialization method (BFDSplashScript.cs:91)

These are query/init methods, not fire-and-forget playback. They will be addressed in Phase 5d when the Instance property is removed and replaced with VContainer injection.

### Tasks

#### Task 1: Replace VO calls in BFDUIManager.cs (6 calls)
**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDUIManager.cs`

| Line | Before | After |
|------|--------|-------|
| 83 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Headwear);` | `BFDGameEvents.RaiseVO(VO_Enum.Headwear);` |
| 88 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Eyewear);` | `BFDGameEvents.RaiseVO(VO_Enum.Eyewear);` |
| 93 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Tops);` | `BFDGameEvents.RaiseVO(VO_Enum.Tops);` |
| 99 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Jackets);` | `BFDGameEvents.RaiseVO(VO_Enum.Jackets);` |
| 104 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Bottoms);` | `BFDGameEvents.RaiseVO(VO_Enum.Bottoms);` |
| 109 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.Footwear);` | `BFDGameEvents.RaiseVO(VO_Enum.Footwear);` |

---

#### Task 2: Replace VO calls in BFDTutorialManager.cs (4 calls)
**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDTutorialManager.cs`

| Line | Before | After |
|------|--------|-------|
| 74 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.NowPickTheColorYouLikeMost);` | `BFDGameEvents.RaiseVO(VO_Enum.NowPickTheColorYouLikeMost);` |
| 93 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.PlayWithPatternsPickTheCutest);` | `BFDGameEvents.RaiseVO(VO_Enum.PlayWithPatternsPickTheCutest);` |
| 111 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.HmmLetsChangeTheBGPickNewOne);` | `BFDGameEvents.RaiseVO(VO_Enum.HmmLetsChangeTheBGPickNewOne);` |
| 131 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.OooLetsTrySomethingFunTapTap);` | `BFDGameEvents.RaiseVO(VO_Enum.OooLetsTrySomethingFunTapTap);` |

---

#### Task 3: Replace VO calls in BFDStudioManager.cs (4 calls)
**File:** `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDStudioManager.cs`

| Line | Before | After |
|------|--------|-------|
| 87 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.AndClickClickClick);` | `BFDGameEvents.RaiseVO(VO_Enum.AndClickClickClick);` |
| 99 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.AndClickClickClick);` | `BFDGameEvents.RaiseVO(VO_Enum.AndClickClickClick);` |
| 126 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.TimeToAddStickers);` | `BFDGameEvents.RaiseVO(VO_Enum.TimeToAddStickers);` |
| 155 | `BFDVOManager.instance.Play_VoiceOver(VO_Enum.DontForgetToSaveYourNewLook);` | `BFDGameEvents.RaiseVO(VO_Enum.DontForgetToSaveYourNewLook);` |

---

#### Task 4: Replace VO calls in remaining single-call files

**BFDScrapbook.cs** line 85:
```
Before: BFDVOManager.instance.Play_VoiceOver(VO_Enum.KeepStylingToCreateYourVeryOwnLookBook);
After:  BFDGameEvents.RaiseVO(VO_Enum.KeepStylingToCreateYourVeryOwnLookBook);
```

**BFDSplashScript.cs** line 92:
```
Before: BFDVOManager.instance.Play_VoiceOver(VO_Enum.BarbieFashionDesigner);//Intro
After:  BFDGameEvents.RaiseVO(VO_Enum.BarbieFashionDesigner);//Intro
```

**BFDPopupBarbie.cs** line 50:
```
Before: BFDVOManager.instance.Play_VoiceOver(voEnum, randomVOIndex);
After:  BFDGameEvents.RaiseVO(voEnum, randomVOIndex);
```

---

#### Task 5: Replace encouragement VO calls (3 calls)

**BFDClothingHandler.cs** line 181:
```
Before: BFDVOManager.instance.PlayRandomEncouragementVO_NonFrequent();
After:  BFDGameEvents.RaiseEncouragementVO();
```

**BFDClothingHandler.cs** line 191:
```
Before: BFDVOManager.instance.PlayRandomEncouragementVO_NonFrequent();
After:  BFDGameEvents.RaiseEncouragementVO();
```

**BFDStickersManager.cs** line 78:
```
Before: BFDVOManager.instance.PlayRandomEncouragementVO_NonFrequent();
After:  BFDGameEvents.RaiseEncouragementVO();
```

---

#### Task 6: Verify zero remaining VO playback direct calls
Run grep: `BFDVOManager.instance.Play_VoiceOver` — should return ZERO results.
Run grep: `BFDVOManager.instance.PlayRandomEncouragementVO` — should return ZERO results.
Run grep: `BFDVOManager.instance` — remaining references should be ONLY:
- BFDVOManager.cs itself (instance field, Awake setter)
- BFDPopupBarbie.cs:48 — `Get_Random_VoiceOver_Index()` (query, returns int)
- BFDPopupBarbie.cs:49 — `Get_VoiceOver_Length()` (query, returns float)
- BFDPopupBarbie.cs:110 — `Get_Random_Encouragement_VO()` (query, returns VO_Enum)
- BFDGameManager.cs:128 — `Get_VoiceOver_Length()` (query, returns float)
- BFDSplashScript.cs:91 — `LoadAll_AudioClips()` (init, not playback)
- BFDEthnicitySelection.cs:115-118 — null check + Destroy + null assign (cleanup)
- IBFDVOService.cs:6 — comment in interface (no code change needed)

---

#### Task 7: Verify and commit Plan 02-03
- Compile — zero errors
- Run Phase 1 tests — all 79 pass
- Manual audio verification across all 7 scenes (see Verification Checklist below)
- Atomic commit: `refactor: replace all VO direct calls with BFDGameEvents event firing across 8 files`

---

## Verification Checklist (Phase 2 Complete)

After all three plans are executed:

### Automated Verification
- [ ] Run grep for `BFDSoundManager.Instance.PlaySFX` — **zero results**
- [ ] Run grep for `BFDVOManager.instance.Play_VoiceOver` (excluding BFDVOManager.cs itself) — **zero results**
- [ ] Run grep for `BFDVOManager.instance.PlayRandomEncouragementVO` (excluding BFDVOManager.cs itself) — **zero results**
- [ ] Compile — zero errors, zero new warnings
- [ ] Phase 1 unit tests — all 79 pass

### Manual Audio Verification (all 7 scenes)

**Splash Scene (BarbieFashionDesigner):**
- [ ] VO: "Barbie Fashion Designer" intro plays on splash

**Ethnicity Scene:**
- [ ] SFX: barbieTileClick when tapping an ethnicity
- [ ] VO: via BFDPopupBarbie.PlayPopupAnimation_WithAudio (GreatChoice)

**BodyType Scene:**
- [ ] SFX: bodyTypeSelected when tapping a body type
- [ ] VO: via BFDPopupBarbie.PlayPopupAnimation_WithAudio (GoodJob)

**GamePlayMain Scene:**
- [ ] SFX: buttonClick on every UI button press
- [ ] SFX: selectionScreenSlideIn when opening a customization panel
- [ ] SFX: zoomOut when going back to category
- [ ] SFX: hatSwitch, sunglassesSwitch, topSwitch, bottomSwitch, jacketSwitch, shoesSwitch when equipping items
- [ ] SFX: colorSwitch when applying a pattern
- [ ] SFX: randomButton when clicking random outfit
- [ ] SFX: puffAnimation when removing an item (poof effect)
- [ ] SFX: particleAnimation when customization complete effect plays
- [ ] SFX: curtainOpen/curtainClose on scene transitions
- [ ] VO: Headwear/Eyewear/Tops/Jackets/Bottoms/Footwear when opening each category
- [ ] VO: NowPickTheColorYouLikeMost (tutorial - first launch)
- [ ] VO: PlayWithPatternsPickTheCutest (tutorial - first launch)
- [ ] VO: OooLetsTrySomethingFunTapTap (tutorial - second launch)
- [ ] VO: Encouragement VO (SoPretty/Nice/Amazing) plays periodically when equipping items/patterns

**Studio Scene:**
- [ ] SFX: curtainOpen on entry, curtainClose on exit
- [ ] SFX: bgSwitch when changing background
- [ ] SFX: cameraShutter when clicking picture
- [ ] SFX: stickerClick when placing stickers
- [ ] SFX: stickerDelete when removing stickers
- [ ] VO: AndClickClickClick when entering studio
- [ ] VO: TimeToAddStickers after clicking picture
- [ ] VO: DontForgetToSaveYourNewLook (tutorial - first time)
- [ ] VO: HmmLetsChangeTheBGPickNewOne (tutorial - first time)
- [ ] VO: Encouragement VO when placing stickers

**ScrapBook Scene:**
- [ ] SFX: photoDelete when deleting a photo
- [ ] SFX: curtainOpen on entry
- [ ] VO: KeepStylingToCreateYourVeryOwnLookBook on entry

### Event Subscription Verification
- [ ] BFDSoundManager has OnDestroy that unsubscribes OnSFXRequested
- [ ] BFDVOManager has OnDestroy that unsubscribes OnVORequested, OnEncouragementVORequested, OnEncouragementVOAlwaysRequested
- [ ] BFDGameEvents.ResetAll() still clears all audio event delegates (verified in Phase 0)

### Requirement Satisfaction
- [ ] AUDIO-01: All SFX routed through BFDGameEvents.RaiseSFX() ✓
- [ ] AUDIO-02: All VO playback routed through BFDGameEvents.RaiseVO() ✓
- [ ] AUDIO-03: Encouragement VO routed through BFDGameEvents.RaiseEncouragementVO() ✓
- [ ] AUDIO-04: BFDSoundManager subscribes in Awake, unsubscribes in OnDestroy ✓
- [ ] AUDIO-05: BFDVOManager subscribes in Awake, unsubscribes in OnDestroy ✓
- [ ] AUDIO-06: Zero leaked event subscriptions ✓
- [ ] QUALITY-01..05: Zero errors, identical gameplay, no memory leaks, no null refs, tests pass ✓

## File Inventory

### Files Modified (existing)
| File | Changes | Plan |
|------|---------|------|
| `BFDSoundManager.cs` | Add event subscription in Awake + OnDestroy | 02-01 |
| `BFDVOManager.cs` | Add event subscriptions in Awake + OnDestroy | 02-01 |
| `BFDCharacter.cs` | Replace 7 PlaySFX calls | 02-02 |
| `BFDGameManager.cs` | Replace 3 PlaySFX calls | 02-02 |
| `BFDUIManager.cs` | Replace 2 PlaySFX + 6 Play_VoiceOver calls | 02-02, 02-03 |
| `BFDStudioManager.cs` | Replace 2 PlaySFX + 4 Play_VoiceOver calls | 02-02, 02-03 |
| `BFDCurtains.cs` | Replace 2 PlaySFX calls | 02-02 |
| `BFDUILongPressController.cs` | Replace 2 PlaySFX calls | 02-02 |
| `BFDUIButton.cs` | Replace 1 PlaySFX call | 02-02 |
| `BFDCharacterSelection.cs` | Replace 1 PlaySFX call | 02-02 |
| `BFDStickers.cs` | Replace 1 PlaySFX call | 02-02 |
| `BFDEthnicitySelection.cs` | Replace 1 PlaySFX call (keep Destroy/null) | 02-02 |
| `BFDStickersManager.cs` | Replace 1 PlaySFX + 1 PlayRandomEncouragementVO_NonFrequent | 02-02, 02-03 |
| `BFDTutorialManager.cs` | Replace 4 Play_VoiceOver calls | 02-03 |
| `BFDScrapbook.cs` | Replace 1 Play_VoiceOver call | 02-03 |
| `BFDSplashScript.cs` | Replace 1 Play_VoiceOver call (keep LoadAll_AudioClips) | 02-03 |
| `BFDPopupBarbie.cs` | Replace 1 Play_VoiceOver call (keep Get_ query calls) | 02-03 |
| `BFDClothingHandler.cs` | Replace 2 PlayRandomEncouragementVO_NonFrequent calls | 02-03 |

### Files Created (new)
None — Phase 2 only modifies existing files.

## Risk Assessment
- **Risk Level: VERY LOW** — Audio is fire-and-forget. No return values depend on the playback call. If an event handler is missing, the only effect is a missing sound — easily caught in manual testing.
- **Compilation risk: NONE** — Each `BFDSoundManager.Instance.PlaySFX(clip)` → `BFDGameEvents.RaiseSFX(clip)` is a direct 1:1 replacement with identical parameter type.
- **Behavioral risk: NONE** — BFDGameEvents.RaiseSFX invokes OnSFXRequested which calls BFDSoundManager.PlaySFX — same method, same AudioClip, just routed through an event.
- **Subscription leak risk: MITIGATED** — OnDestroy unsubscribes + BFDGameEvents.ResetAll() on domain reload.

## Dependencies
- Phase 0 must be complete (it is) — BFDGameEvents.cs with audio events exists
- Phase 1 must be complete (it is) — unit tests provide safety net
- BFDGameEvents.ResetAll() fix must be in place (it is — commit 1e105b3a)

## Remaining BFDVOManager.instance / BFDSoundManager.Instance References After Phase 2

These intentionally remain and will be addressed in later phases:

**BFDSoundManager.Instance (AudioClip field access — Phase 5d):**
- All `BFDSoundManager.Instance.clipName` references (23 AudioClip reads across 10 files)
- BFDEthnicitySelection.cs: Destroy/null cleanup (3 lines)
- BFDSoundManager.cs: Instance field declaration and Awake setter

**BFDVOManager.instance (query/init methods — Phase 5d):**
- BFDPopupBarbie.cs: Get_Random_VoiceOver_Index, Get_VoiceOver_Length, Get_Random_Encouragement_VO (4 calls)
- BFDGameManager.cs: Get_VoiceOver_Length (1 call)
- BFDSplashScript.cs: LoadAll_AudioClips (1 call)
- BFDEthnicitySelection.cs: Destroy/null cleanup (3 lines)
- BFDVOManager.cs: instance field declaration and Awake setter
