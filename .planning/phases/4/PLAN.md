# Phase 4: VFX & Tutorial Decoupling + Config Externalization

## Phase Goal
Particle effects and tutorials respond to gameplay events instead of direct manager calls, and all hardcoded timing/probability/pool-size values live in JSON config files editable at runtime.

## Branch
`feature/ai-compatible-refactor-phase-4-events-config` off `feature/ai-compatible`

## Pre-Conditions
- BFDGameEvents.cs already defines all VFX and gameplay events (Phase 0)
- BFDGameConfig.cs already defines config classes with defaults (Phase 0)
- JSON config files exist in StreamingAssets/ and Resources/ (Phase 0)
- Audio events are already wired (Phase 2)

---

## Plan 04-01: Wire VFX and Tutorial Event Subscribers

### Goal
BFDGameManager subscribes to VFX events and handles particle spawning. BFDTutorialManager subscribes to gameplay events and decides internally whether to show tutorials.

### Changes

#### File: `BFDGameManager.cs` (Scripts/Manager/)

**1a. Subscribe to VFX events in Awake (after singleton setup)**

```
AFTER (line ~56, after singleton block):

    // VFX event subscriptions
    BFDGameEvents.OnRandomOutfitVFXRequested += Play_RandomOutfitChangeEffect;
    BFDGameEvents.OnObjectPoofVFXRequested += Play_ObjectPoofEffect;
    BFDGameEvents.OnCustomizationCompleteVFXRequested += Play_CustomizationCompleteEffect;
```

**1b. Add OnDestroy for cleanup**

```
NEW METHOD:
    void OnDestroy()
    {
        BFDGameEvents.OnRandomOutfitVFXRequested -= Play_RandomOutfitChangeEffect;
        BFDGameEvents.OnObjectPoofVFXRequested -= Play_ObjectPoofEffect;
        BFDGameEvents.OnCustomizationCompleteVFXRequested -= Play_CustomizationCompleteEffect;
    }
```

**1c. Change VFX methods from `public` to `private`** (no longer called externally)
- `Play_RandomOutfitChangeEffect()` → `private void Play_RandomOutfitChangeEffect()` (line 139)
- `Play_ObjectPoofEffect(...)` → `private void Play_ObjectPoofEffect(...)` (line 152)
- `Play_CustomizationCompleteEffect(...)` → `private void Play_CustomizationCompleteEffect(...)` (line 171)

**1d. Tutorial Invoke() chains in Start() — NO CHANGES**
The `Invoke(nameof(ShowTutorial_ClickOnRandomOutfit), .5f)` and `Invoke(nameof(ShowTutorial_ClickOnTop), 1f)` chains in Start() MUST stay exactly as-is on BFDGameManager. These call private methods on the same MonoBehaviour via Invoke(string), so they cannot be moved.

#### File: `BFDTutorialManager.cs` (Scripts/)

**1e. Subscribe to gameplay events in Awake (after singleton setup)**

```
AFTER (line ~38, after singleton block):

    // Gameplay event subscriptions for tutorial triggers
    BFDGameEvents.OnCustomizationOpened += HandleCustomizationOpened;
    BFDGameEvents.OnStudioEntered += HandleStudioEntered;
    BFDGameEvents.OnRandomOutfitUsed += HandleRandomOutfitUsed;
```

**1f. Add OnDestroy for cleanup**

```
NEW METHOD:
    void OnDestroy()
    {
        BFDGameEvents.OnCustomizationOpened -= HandleCustomizationOpened;
        BFDGameEvents.OnStudioEntered -= HandleStudioEntered;
        BFDGameEvents.OnRandomOutfitUsed -= HandleRandomOutfitUsed;
    }
```

**1g. Add event handler methods** (these wrap existing tutorial logic)

```
NEW METHODS:
    // Called via event when customization panel opens for an item
    void HandleCustomizationOpened(BFDConstants.CustomizableItemsEnum item)
    {
        // Tutorial logic is still driven by BFDUIManager via ShowCustomizePanel
        // which calls ShowColorPelleteTutorial/ShowPatternPelleteTutorial directly.
        // This handler is for future use / extensibility.
    }

    void HandleStudioEntered()
    {
        // Studio tutorial is driven by BFDStudioManager.Start() via Invoke chains.
        // This handler is for future use / extensibility.
    }

    void HandleRandomOutfitUsed()
    {
        // Random outfit tutorial is driven by BFDGameManager.Start() via Invoke chains.
        // This handler is for future use / extensibility.
    }
```

> **NOTE**: The existing tutorial triggers in BFDUIManager (ShowColorPelleteTutorial, ShowPatternPelleteTutorial) and BFDStudioManager (ShowTutorial_ChangeBG) pass UI-specific parameters (RectTransform targets) that cannot be passed through generic events. These calls remain as direct calls but we fire the events alongside them for observability. The Invoke-based tutorial chains in BFDGameManager.Start() and BFDStudioManager.Start() also stay as-is because they are tied to specific MonoBehaviour timing chains.

### Commit
```
feat: wire VFX and tutorial event subscribers in BFDGameManager and BFDTutorialManager
```

---

## Plan 04-02: Replace VFX and Tutorial Direct Calls with Event Firing

### Goal
Replace direct `BFDGameManager.Instance.Play_*` calls with `BFDGameEvents.Raise*VFX()` calls. Fire gameplay events at appropriate points for observability.

### Changes

#### File: `BFDClothingHandler.cs` (Scripts/)

**2a. WearRandomCloths() — Replace random outfit VFX call (line 228)**

| Line | Before | After |
|------|--------|-------|
| 228 | `BFDGameManager.Instance.Play_RandomOutfitChangeEffect();` | `BFDGameEvents.RaiseRandomOutfitVFX();` |

**2b. WearRandomCloths() — Fire OnRandomOutfitUsed event (after line 228)**

```
ADD after the VFX raise:
    BFDGameEvents.RaiseRandomOutfitUsed();
```

**2c. CustomizationScreenClosed() — Replace customization complete VFX call (line 462)**

| Line | Before | After |
|------|--------|-------|
| 462 | `BFDGameManager.Instance.Play_CustomizationCompleteEffect(BFDCharacter.Instance.GetItems_PivotPosition(itemsEnum), itemsEnum);` | `BFDGameEvents.RaiseCustomizationCompleteVFX(BFDCharacter.Instance.GetItems_PivotPosition(itemsEnum), itemsEnum);` |

**2d. CustomizationScreenClosed() — Fire OnCustomizationClosed event (after VFX)**

```
ADD after VFX raise:
    BFDGameEvents.RaiseCustomizationClosed(itemsEnum);
```

#### File: `BFDCharacter.cs` (Scripts/)

**2e. RemoveHat() — Replace poof VFX call (line 381)**

| Line | Before | After |
|------|--------|-------|
| 381 | `BFDGameManager.Instance.Play_ObjectPoofEffect(BFDCharacter.Instance.GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum.Hat), BFDConstants.CustomizableItemsEnum.Hat);` | `BFDGameEvents.RaiseObjectPoofVFX(GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum.Hat), BFDConstants.CustomizableItemsEnum.Hat);` |

> Note: Changed `BFDCharacter.Instance.GetItems_PivotPosition(...)` to `GetItems_PivotPosition(...)` since we're already inside BFDCharacter.

**2f. RemoveGlasses() — Replace poof VFX call (line 433)**

| Line | Before | After |
|------|--------|-------|
| 433 | `BFDGameManager.Instance.Play_ObjectPoofEffect(BFDCharacter.Instance.GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum.Glasses), BFDConstants.CustomizableItemsEnum.Glasses);` | `BFDGameEvents.RaiseObjectPoofVFX(GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum.Glasses), BFDConstants.CustomizableItemsEnum.Glasses);` |

#### File: `BFDUIManager.cs` (Scripts/Manager/)

**2g. ShowCustomizePanel() — Fire OnCustomizationOpened event (after line 287)**

```
ADD after BFDClothingHandler.Instance.CustomizationScreenOpened():
    BFDGameEvents.RaiseCustomizationOpened(itemsEnum);
```

**2h. Open_StudioMode() — Fire OnStudioEntered event (line 376, before scene load)**

```
ADD at top of Open_StudioMode():
    BFDGameEvents.RaiseStudioEntered();
```

#### Summary of ALL call sites changed

| # | File | Line | Old Call | New Call |
|---|------|------|----------|----------|
| 1 | BFDClothingHandler.cs | 228 | `BFDGameManager.Instance.Play_RandomOutfitChangeEffect()` | `BFDGameEvents.RaiseRandomOutfitVFX()` |
| 2 | BFDClothingHandler.cs | 462 | `BFDGameManager.Instance.Play_CustomizationCompleteEffect(pos, item)` | `BFDGameEvents.RaiseCustomizationCompleteVFX(pos, item)` |
| 3 | BFDCharacter.cs | 381 | `BFDGameManager.Instance.Play_ObjectPoofEffect(pos, Hat)` | `BFDGameEvents.RaiseObjectPoofVFX(pos, Hat)` |
| 4 | BFDCharacter.cs | 433 | `BFDGameManager.Instance.Play_ObjectPoofEffect(pos, Glasses)` | `BFDGameEvents.RaiseObjectPoofVFX(pos, Glasses)` |

| # | File | Line | New Event Fired |
|---|------|------|-----------------|
| 5 | BFDClothingHandler.cs | after 228 | `BFDGameEvents.RaiseRandomOutfitUsed()` |
| 6 | BFDClothingHandler.cs | after 462 | `BFDGameEvents.RaiseCustomizationClosed(itemsEnum)` |
| 7 | BFDUIManager.cs | after 287 | `BFDGameEvents.RaiseCustomizationOpened(itemsEnum)` |
| 8 | BFDUIManager.cs | 376 | `BFDGameEvents.RaiseStudioEntered()` |

### What stays UNCHANGED (and why)

| File | Call | Reason |
|------|------|--------|
| BFDGameManager.cs:65 | `Invoke(nameof(ShowTutorial_ClickOnRandomOutfit), .5f)` | Invoke() is string-based, target method must stay on same MonoBehaviour |
| BFDGameManager.cs:70 | `Invoke(nameof(ShowTutorial_ClickOnTop), 1f)` | Same reason |
| BFDGameManager.cs:69 | `Invoke(nameof(PopupBarbie_IntroDialogue), 0.5f)` | Same reason |
| BFDStudioManager.cs:58 | `Invoke(nameof(ShowTutorial_ChangeBG), .5f)` | Same reason — BFDStudioManager has its own Invoke chain |
| BFDStudioManager.cs:62 | `Invoke(nameof(PopupBarbie_IntroDialogue), 0.5f)` | Same reason |
| BFDUIManager.cs:307-323 | `ShowColorPelleteTutorial()`/`ShowPatternPelleteTutorial()` | These pass RectTransform targets — cannot be passed through generic events |
| BFDTutorialManager.cs:60-93 | `ShowTutorial_ClickOnColorPellet(rt)`/`ShowTutorial_ClickOnPattern(rt)` | Same — require UI-specific RectTransform params |

### Commit
```
refactor: replace direct VFX calls with event firing, add gameplay events
```

---

## Plan 04-03: Externalize Hardcoded Values to BFDGameConfig

### Goal
Add a static instance to BFDGameConfig for global access, and replace all hardcoded timing/probability/pool-size values with config reads.

### Changes

#### File: `BFDGameConfig.cs` (Infrastructure/Config/)

**3a. Add static lazy-initialized instance**

```csharp
// ADD at top of class:
    private static BFDGameConfig _instance;
    public static BFDGameConfig Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new BFDGameConfig();
            }
            return _instance;
        }
    }
```

**3b. Add RuntimeInitializeOnLoadMethod for domain reload safety**

```csharp
    [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInstance()
    {
        _instance = null;
    }
```

**3c. Add new timing fields to BFDTimingConfig**

```csharp
// ADD to BFDTimingConfig:
    public float curtainOpenDelay = 0.2f;          // BFDCurtains OnEnable Invoke delay
    public float popupBarbieDelay = 0.5f;           // common popup barbie intro delay
    public float colorPelletTutorialWait = 0.5f;    // ShowColorPelleteTutorial waitTime
    public float clickPictureMinTime = 0.6f;        // BFDStudioManager ClickPicture guard
    public float flashWait = 0.1f;                  // ClickPictureCoroutine flash delay
    public float dontForgetSaveWait = 7.0f;         // WaitAndShow_DontForgotToSave waitTime
    public float playClickAfterWait = 5.0f;         // PlayClickClickClick waitTime
    public float randomOutfitFlagReset = 0.5f;      // wearingRandomOutfit reset delay
    public float scrollAnimDelay = 0.05f;           // AnimateClothAndPatternScrollBar delay
    public float idleAnimOffset = 0.1f;             // BFDEthnicitySelection PlayIdleAnimationWithOffset
    public float exitGameCurtainWait = 0.5f;        // BFDEthnicitySelection ExitGame_Main delay
    public float ethnicitySelectWait = 0.7f;        // BFDEthnicitySelection waitTime field
    public float bodyTypeSelectAnimWait = 1.5f;     // BFDCharacterSelection BarbieClicked anim wait
    public float timeSinceLevelLoadGuard = 0.5f;    // Play_ObjectPoofEffect guard time
```

**3d. Add `randomOutfitFlagResetDelay` to RandomOutfitConfig (not really needed, it's a timing value)**

Actually, keep it simple — `randomOutfitFlagReset` is already in BFDTimingConfig above.

**3e. Update JSON files** — Add new fields to both StreamingAssets and Resources copies.

bfd_timing_config.json:
```json
{
    "curtainCloseDelay": 0.7,
    "screenBlockerWait": 0.2,
    "cameraZoomDuration": 0.5,
    "selectionAnimWait": 1.5,
    "buttonAnimDelay": 0.2,
    "tutorialShowDelay": 0.5,
    "tutorialPatternWait": 0.75,
    "curtainOpenDelay": 0.2,
    "popupBarbieDelay": 0.5,
    "colorPelletTutorialWait": 0.5,
    "clickPictureMinTime": 0.6,
    "flashWait": 0.1,
    "dontForgetSaveWait": 7.0,
    "playClickAfterWait": 5.0,
    "randomOutfitFlagReset": 0.5,
    "scrollAnimDelay": 0.05,
    "idleAnimOffset": 0.1,
    "exitGameCurtainWait": 0.5,
    "ethnicitySelectWait": 0.7,
    "bodyTypeSelectAnimWait": 1.5,
    "timeSinceLevelLoadGuard": 0.5
}
```

### Exhaustive List of Hardcoded Value Replacements

Each row shows: File, Line, Before → After.

#### BFDGameManager.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 65 | `Invoke(nameof(ShowTutorial_ClickOnRandomOutfit), .5f)` | `Invoke(nameof(ShowTutorial_ClickOnRandomOutfit), BFDGameConfig.Instance.Timing.tutorialShowDelay)` | `tutorialShowDelay` |
| 69 | `Invoke(nameof(PopupBarbie_IntroDialogue), 0.5f)` | `Invoke(nameof(PopupBarbie_IntroDialogue), BFDGameConfig.Instance.Timing.popupBarbieDelay)` | `popupBarbieDelay` |
| 70 | `Invoke(nameof(ShowTutorial_ClickOnTop), 1f)` | `Invoke(nameof(ShowTutorial_ClickOnTop), BFDGameConfig.Instance.Timing.tutorialShowDelay * 2f)` | `tutorialShowDelay` (doubled to preserve 1.0s vs 0.5s ratio) |
| 154 | `if (Time.timeSinceLevelLoad < .5f) return;` | `if (Time.timeSinceLevelLoad < BFDGameConfig.Instance.Timing.timeSinceLevelLoadGuard) return;` | `timeSinceLevelLoadGuard` |

#### BFDClothingHandler.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 122 | `BFDCameraScript.Instance.ZoomCamera(itemPos, zoomValue, 0.5f)` | `BFDCameraScript.Instance.ZoomCamera(itemPos, zoomValue, BFDGameConfig.Instance.Timing.cameraZoomDuration)` | `cameraZoomDuration` |
| 151 | `BFDCameraScript.Instance.ResetCam(0.5f)` | `BFDCameraScript.Instance.ResetCam(BFDGameConfig.Instance.Timing.cameraZoomDuration)` | `cameraZoomDuration` |
| 212 | `UnityEngine.Random.value < .4f` (in GetRandomOutfitThemeIndex) | `UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.themeMixChance` | `themeMixChance` |
| 222 | `Invoke(nameof(Set_RandomOutfit_False), 0.5f)` | `Invoke(nameof(Set_RandomOutfit_False), BFDGameConfig.Instance.Timing.randomOutfitFlagReset)` | `randomOutfitFlagReset` |
| 231 | `if (UnityEngine.Random.value < .8f)` (Hat) | `if (UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.hatChance)` | `hatChance` |
| 243 | `if (UnityEngine.Random.value < .8f)` (Glasses) | `if (UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.glassesChance)` | `glassesChance` |
| 260 | `if (UnityEngine.Random.value < .6f)` (Jacket) | `if (UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.jacketChance)` | `jacketChance` |
| 380 | `UnityEngine.Random.value < .4f` (in GetRandomSO_Cloths) | `UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.themeMixChance` | `themeMixChance` |
| 399-400 | `UnityEngine.Random.value < .4f` (in GetRandomSO_Patterns) | `UnityEngine.Random.value < BFDGameConfig.Instance.Gameplay.randomOutfit.themeMixChance` | `themeMixChance` |

#### BFDUIManager.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 33 | `private int patternPoolSize = 10` | `private int patternPoolSize = 10` (override at runtime in Awake) | `uiPools.patternButtons` |
| 46 | `private int clothPoolSize = 10` | `private int clothPoolSize = 10` (override at runtime in Awake) | `uiPools.clothButtons` |
| 307 | `float waitTime = .5f` (ShowColorPelleteTutorial) | `float waitTime = BFDGameConfig.Instance.Timing.colorPelletTutorialWait` | `colorPelletTutorialWait` |
| 316 | `float waitTime = .75f` (ShowPatternPelleteTutorial) | `float waitTime = BFDGameConfig.Instance.Timing.tutorialPatternWait` | `tutorialPatternWait` |
| 358 | `BFDCameraScript.Instance.ResetCam(0.5f)` | `BFDCameraScript.Instance.ResetCam(BFDGameConfig.Instance.Timing.cameraZoomDuration)` | `cameraZoomDuration` |
| 378 | `StartCoroutine(LoadScene(BFDConstants.Scene_Studio, .7f))` | `StartCoroutine(LoadScene(BFDConstants.Scene_Studio, BFDGameConfig.Instance.Timing.curtainCloseDelay))` | `curtainCloseDelay` |
| 384 | `StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, .7f))` | `StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, BFDGameConfig.Instance.Timing.curtainCloseDelay))` | `curtainCloseDelay` |
| 437 | `yield return new WaitForSeconds(0.2f)` (BlockScreenAndCloseCurtains) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.screenBlockerWait)` | `screenBlockerWait` |
| 464 | `yield return new WaitForSeconds(0.05f)` (AnimateClothAndPatternScrollBar) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.scrollAnimDelay)` | `scrollAnimDelay` |

For pool sizes, add to Awake (before SetupPool):
```csharp
    patternPoolSize = BFDGameConfig.Instance.Gameplay.uiPools.patternButtons;
    clothPoolSize = BFDGameConfig.Instance.Gameplay.uiPools.clothButtons;
```

#### BFDStudioManager.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 58 | `Invoke(nameof(ShowTutorial_ChangeBG), .5f)` | `Invoke(nameof(ShowTutorial_ChangeBG), BFDGameConfig.Instance.Timing.tutorialShowDelay)` | `tutorialShowDelay` |
| 62 | `Invoke(nameof(PopupBarbie_IntroDialogue), 0.5f)` | `Invoke(nameof(PopupBarbie_IntroDialogue), BFDGameConfig.Instance.Timing.popupBarbieDelay)` | `popupBarbieDelay` |
| 107 | `StartCoroutine(LoadScene(BFDConstants.Scene_GamePlayMain, 0.7f))` | `StartCoroutine(LoadScene(BFDConstants.Scene_GamePlayMain, BFDGameConfig.Instance.Timing.curtainCloseDelay))` | `curtainCloseDelay` |
| 121 | `if (Time.timeSinceLevelLoad < .6f) return` | `if (Time.timeSinceLevelLoad < BFDGameConfig.Instance.Timing.clickPictureMinTime) return` | `clickPictureMinTime` |
| 147 | `float waitTime = 7f` (WaitAndShow_DontForgotToSave) | `float waitTime = BFDGameConfig.Instance.Timing.dontForgetSaveWait` | `dontForgetSaveWait` |
| 168 | `yield return new WaitForSeconds(.1f)` (ClickPictureCoroutine flash) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.flashWait)` | `flashWait` |
| 200 | `StartCoroutine(LoadScene(BFDConstants.Scene_ScrapBook, 0.7f))` | `StartCoroutine(LoadScene(BFDConstants.Scene_ScrapBook, BFDGameConfig.Instance.Timing.curtainCloseDelay))` | `curtainCloseDelay` |
| 243 | `yield return new WaitForSeconds(0.2f)` (BlockScreenAndCloseCurtains) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.screenBlockerWait)` | `screenBlockerWait` |
| 77 | `StartCoroutine(PlayClickClickClick(5f))` | `StartCoroutine(PlayClickClickClick(BFDGameConfig.Instance.Timing.playClickAfterWait))` | `playClickAfterWait` |

#### BFDStickersManager.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 14 | `private int freeStickerCount = 2` | `private int freeStickerCount = 2` (override at runtime) | `stickers.freeCount` |

Add to Start() (before SetupStickers_BottomPanel):
```csharp
    freeStickerCount = BFDGameConfig.Instance.Gameplay.stickers.freeCount;
```

#### BFDScrapbook.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 28 | `private int dottedBoxCount = 10` | `private int dottedBoxCount = 10` (override at runtime) | `scrapbook.dottedBoxCount` |
| 280 | `StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, 0.7f))` | `StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, BFDGameConfig.Instance.Timing.curtainCloseDelay))` | `curtainCloseDelay` |
| 287 | `yield return new WaitForSeconds(0.2f)` (BlockScreenAndCloseCurtains) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.screenBlockerWait)` | `screenBlockerWait` |

Add to top of Start() (before SpawnDottedBox):
```csharp
    dottedBoxCount = BFDGameConfig.Instance.Gameplay.scrapbook.dottedBoxCount;
```

#### BFDCurtains.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 22 | `Invoke(nameof(OpenCurtains), 0.2f)` | `Invoke(nameof(OpenCurtains), BFDGameConfig.Instance.Timing.curtainOpenDelay)` | `curtainOpenDelay` |

#### BFDEthnicitySelection.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 43 | `Invoke(nameof(PlayIdleAnimationWithOffset), 0.1f)` | `Invoke(nameof(PlayIdleAnimationWithOffset), BFDGameConfig.Instance.Timing.idleAnimOffset)` | `idleAnimOffset` |
| 44 | `Invoke(nameof(PopupBarbieWelcome), 0.5f)` | `Invoke(nameof(PopupBarbieWelcome), BFDGameConfig.Instance.Timing.popupBarbieDelay)` | `popupBarbieDelay` |
| 80 | `yield return new WaitForSeconds(waitTime)` (waitTime = 0.7f field) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.ethnicitySelectWait)` | `ethnicitySelectWait` |
| 96 | `yield return new WaitForSeconds(0.2f)` (LoadScene_ScrapbookCoroutine) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.screenBlockerWait)` | `screenBlockerWait` |
| 98 | `StartCoroutine(LoadScene(BFDConstants.Scene_ScrapBook, .5f))` | `StartCoroutine(LoadScene(BFDConstants.Scene_ScrapBook, BFDGameConfig.Instance.Timing.exitGameCurtainWait))` | `exitGameCurtainWait` |
| 141 | `yield return new WaitForSeconds(.5f)` (ExitGame_Main) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.exitGameCurtainWait)` | `exitGameCurtainWait` |

Also remove the unused `waitTime` field (line 16: `public float waitTime = 0.7f;`) since we now use config.

#### BFDCharacterSelection.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 55 | `Invoke(nameof(PopupBarbie_IntroDialogue), 0.5f)` | `Invoke(nameof(PopupBarbie_IntroDialogue), BFDGameConfig.Instance.Timing.popupBarbieDelay)` | `popupBarbieDelay` |
| 67 | `StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, .7f))` | `StartCoroutine(LoadScene(BFDConstants.Scene_Ethnicity, BFDGameConfig.Instance.Timing.curtainCloseDelay))` | `curtainCloseDelay` |
| 91 | `yield return new WaitForSeconds(1.5f)` (BarbieClicked) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.bodyTypeSelectAnimWait)` | `bodyTypeSelectAnimWait` |
| 98 | `StartCoroutine(LoadScene(BFDConstants.Scene_GamePlayMain, .7f))` | `StartCoroutine(LoadScene(BFDConstants.Scene_GamePlayMain, BFDGameConfig.Instance.Timing.curtainCloseDelay))` | `curtainCloseDelay` |
| 160 | `yield return new WaitForSeconds(0.2f)` (BlockScreenAndCloseCurtains) | `yield return new WaitForSeconds(BFDGameConfig.Instance.Timing.screenBlockerWait)` | `screenBlockerWait` |

#### BFDImageProvider.cs

| Line | Before | After | Config Field |
|------|--------|-------|-------------|
| 22 | `public int initialPictureCount = 10` | Keep field default, override at runtime | `scrapbook.initialPictureCount` |

Add to Awake (before SetupImageProvider):
```csharp
    initialPictureCount = BFDGameConfig.Instance.Gameplay.scrapbook.initialPictureCount;
```

### Commit
```
refactor: externalize all hardcoded timing/probability/pool values to BFDGameConfig JSON
```

---

## Verification Checklist

After all 3 plans are executed:

1. **VFX fires at correct positions**:
   - Hat remove → poof at hat pivot position ✓
   - Glasses remove → poof at glasses pivot position ✓
   - Random outfit → full-screen confetti effect ✓
   - Customization panel close → star effect at item position ✓

2. **Tutorial timing preserved**:
   - First launch: tops tutorial at 1s, popup barbie at 0.5s ✓
   - Second launch: random outfit tutorial at 0.5s ✓
   - Studio: BG tutorial at 0.5s, click-click-click at 5s ✓
   - Color pellet tutorial at 0.5s after top panel opens ✓
   - Pattern pellet tutorial at 0.75s after bottom panel opens ✓

3. **Config reads**: Modify JSON → restart → behavior changes ✓
   - Change `hatChance` to 0 → random outfits never include hats
   - Change `curtainCloseDelay` to 2.0 → scene loads take longer
   - Change `freeCount` to 5 → more free stickers visible

4. **No direct VFX calls remain**:
   - `BFDGameManager.Instance.Play_` should NOT appear in BFDClothingHandler or BFDCharacter

5. **Invoke chains untouched**:
   - BFDGameManager.Start() Invoke chains unchanged
   - BFDStudioManager.Start() Invoke chains unchanged
   - All Invoke target methods stay on their original MonoBehaviours

---

## Execution Order

1. **Plan 04-01** first — wire subscribers (safe, additive only)
2. **Plan 04-02** second — replace calls (requires subscribers to exist)
3. **Plan 04-03** third — externalize config (independent but done last for clean diffs)

## Files Modified (Complete List)

| File | Plans |
|------|-------|
| BFDGameManager.cs | 04-01, 04-02, 04-03 |
| BFDTutorialManager.cs | 04-01 |
| BFDClothingHandler.cs | 04-02, 04-03 |
| BFDCharacter.cs | 04-02 |
| BFDUIManager.cs | 04-02, 04-03 |
| BFDStudioManager.cs | 04-03 |
| BFDStickersManager.cs | 04-03 |
| BFDScrapbook.cs | 04-03 |
| BFDCurtains.cs | 04-03 |
| BFDEthnicitySelection.cs | 04-03 |
| BFDCharacterSelection.cs | 04-03 |
| BFDImageProvider.cs | 04-03 |
| BFDGameConfig.cs | 04-03 |
| bfd_timing_config.json (StreamingAssets) | 04-03 |
| bfd_timing_config.json (Resources) | 04-03 |
