# Phase 5: VContainer Scopes + Low-to-Mid Dependency Singletons

## Overview

Phase 5 wires up VContainer DI across the project, replacing singleton access patterns with constructor/field injection. This is the highest-risk phase so far because DI wiring affects object resolution order, scene lifecycle, and DontDestroyOnLoad persistence.

The phase is split into 4 sub-plans executed sequentially (each depends on the prior):

| Sub-Plan | Objective | Wave |
|----------|-----------|------|
| 05-01 | Wire up VContainer LifetimeScopes with registrations | 1 |
| 05-02 | Migrate low-dep singletons (BFDScreenBlocker, BFDCurtains, BFDPopupBarbie) | 2 |
| 05-03 | Migrate data/utility singletons (BFDImageProvider, BFDStickersManager) | 3 |
| 05-04 | Remove BFDSoundManager + BFDVOManager Instance properties | 4 |

**BFDItemLockManager is NOT migrated** — it is a pure static utility class with no state, no MonoBehaviour, and only static methods. There is nothing to inject. It stays as-is.

---

## Sub-Plan 05-01: Wire Up VContainer LifetimeScopes

### Objective
Populate the empty VContainer scope shells (created in Phase 0) with actual registrations. After this sub-plan, VContainer resolves all services but NO consumers use [Inject] yet — existing Instance patterns continue working.

### Files Modified
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDProjectScope.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDGamePlayScope.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDStudioScope.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/DI/BFDScrapbookScope.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSoundManager.cs` (add `: IBFDSoundService`)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDVOManager.cs` (add `: IBFDVOService`)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDImageProvider.cs` (add `: IBFDImageService`, add property implementations)

### Task 1: Make MonoBehaviours implement their interfaces

Before VContainer can register `BFDSoundManager.As<IBFDSoundService>()`, the class must implement the interface.

**BFDSoundManager.cs** — Add interface implementation:
```csharp
public class BFDSoundManager : MonoBehaviour, IBFDSoundService
```
No method changes needed — BFDSoundManager already has `PlaySFX`, `PlayLoop`, `Stop`, `Pause`, `Resume` matching IBFDSoundService.

**BFDVOManager.cs** — Add interface implementation:
```csharp
public class BFDVOManager : MonoBehaviour, IBFDVOService
```
No method changes needed — BFDVOManager already has `Play_VoiceOver`, `Get_Random_VoiceOver_Index`, `Get_VoiceOver_Length`, `PlayRandomEncouragementVO`, `PlayRandomEncouragementVO_NonFrequent` matching IBFDVOService.

**BFDImageProvider.cs** — Add interface implementation + property wrappers:
```csharp
public class BFDImageProvider : MonoBehaviour, IBFDImageService
```
Add explicit interface property implementations (IBFDImageService uses properties, BFDImageProvider uses fields):
```csharp
// IBFDImageService property implementations
int IBFDImageService.TotalPicturesCount => totalPicturesCount;
int IBFDImageService.InitialPictureCount => initialPictureCount;
```

### Task 2: Populate BFDProjectScope.Configure()

BFDProjectScope is DontDestroyOnLoad. It registers services that persist across all scenes.

```csharp
protected override void Configure(IContainerBuilder builder)
{
    // Pure C# services (not MonoBehaviours)
    builder.Register<BFDJsonPersistence>(Lifetime.Singleton).As<IBFDPersistenceService>();

    // DDO MonoBehaviour services — find in hierarchy (they're on this or child GameObjects)
    builder.RegisterComponentInHierarchy<BFDSoundManager>().As<IBFDSoundService>();
    builder.RegisterComponentInHierarchy<BFDVOManager>().As<IBFDVOService>();
    builder.RegisterComponentInHierarchy<BFDImageProvider>().As<IBFDImageService>();
}
```

**CRITICAL — Scene Setup Required (Unity Editor manual step):**
1. Open the scene where BFDSoundManager, BFDVOManager, and BFDImageProvider GameObjects live (likely the Splash/BarbieFashionDesigner scene or Home scene — they use DontDestroyOnLoad so they persist)
2. Create a new empty GameObject named `BFDProjectScope`
3. Add the `BFDProjectScope` MonoBehaviour component to it
4. Ensure BFDSoundManager, BFDVOManager, BFDImageProvider GameObjects are in the same scene (they don't need to be children — `RegisterComponentInHierarchy` searches the whole scene hierarchy)
5. BFDProjectScope will automatically call `DontDestroyOnLoad` on itself (LifetimeScope does this when `autoRun = true`)

**Alternative approach if audio/VO/image managers are on separate DDO GameObjects:**
If BFDSoundManager etc. are on their OWN DDO GameObjects (not children of BFDProjectScope), `RegisterComponentInHierarchy` won't find them after scene load because they move to the DDO scene. In this case, use `RegisterComponent` with a serialized reference:

```csharp
[SerializeField] private BFDSoundManager soundManager;
[SerializeField] private BFDVOManager voManager;
[SerializeField] private BFDImageProvider imageProvider;

protected override void Configure(IContainerBuilder builder)
{
    builder.Register<BFDJsonPersistence>(Lifetime.Singleton).As<IBFDPersistenceService>();
    builder.RegisterComponent(soundManager).As<IBFDSoundService>();
    builder.RegisterComponent(voManager).As<IBFDVOService>();
    builder.RegisterComponent(imageProvider).As<IBFDImageService>();
}
```

**Decision needed**: The executor must check the scene hierarchy to determine which approach to use. If the managers are separate root GameObjects with their own DontDestroyOnLoad, use the serialized reference approach. If they can be made children of BFDProjectScope's GameObject, use `RegisterComponentInHierarchy`.

**Recommendation**: Use the serialized reference approach (`RegisterComponent`) as it is more explicit and works regardless of hierarchy structure.

### Task 3: Populate Scene Scopes

**BFDGamePlayScope.cs** (GamePlayMain scene):
```csharp
protected override void Configure(IContainerBuilder builder)
{
    // Scene-lifetime components — registered for Phase 6 consumers
    // For now, register BFDScreenBlocker, BFDCurtains, BFDPopupBarbie
    builder.RegisterComponentInHierarchy<BFDScreenBlocker>();
    builder.RegisterComponentInHierarchy<BFDCurtains>();
    builder.RegisterComponentInHierarchy<BFDPopupBarbie>();
}
```

**BFDStudioScope.cs** (Studio scene):
```csharp
protected override void Configure(IContainerBuilder builder)
{
    builder.RegisterComponentInHierarchy<BFDStickersManager>();
    builder.RegisterComponentInHierarchy<BFDScreenBlocker>();
    builder.RegisterComponentInHierarchy<BFDCurtains>();
}
```

Note: BFDScreenBlocker and BFDCurtains exist in BOTH GamePlayMain and Studio scenes (they are scene-specific, NOT DDO). They get re-created in each scene. Each scene scope registers its own instance.

**BFDScrapbookScope.cs** (ScrapBook scene):
```csharp
protected override void Configure(IContainerBuilder builder)
{
    builder.RegisterComponentInHierarchy<BFDScreenBlocker>();
    builder.RegisterComponentInHierarchy<BFDCurtains>();
}
```

**CRITICAL — Scene Setup Required (Unity Editor manual step for each scene):**

For **GamePlayMain** scene:
1. Create empty GameObject named `BFDGamePlayScope`
2. Add `BFDGamePlayScope` component
3. In Inspector, set `Parent` reference to the BFDProjectScope asset (use VContainer's parent reference field — can be set via `parentReference` or by using `LifetimeScope.EnqueueParent(projectScope)` in code)

For **Studio** scene:
1. Create empty GameObject named `BFDStudioScope`
2. Add `BFDStudioScope` component
3. Set `Parent` reference to BFDProjectScope

For **ScrapBook** scene:
1. Create empty GameObject named `BFDScrapbookScope`
2. Add `BFDScrapbookScope` component
3. Set `Parent` reference to BFDProjectScope

**Parent Reference Pattern**: VContainer LifetimeScope has a `parentReference` field in the Inspector. For scene scopes that need to inherit from a DDO scope, you can:
- Option A: In Inspector, drag-reference the BFDProjectScope (if it's a prefab or addressable)
- Option B: Use code-based parent resolution:
```csharp
// In each scene scope's Awake, before Configure:
protected override void Awake()
{
    // Find the DDO project scope
    var projectScope = FindObjectOfType<BFDProjectScope>();
    if (projectScope != null)
    {
        Parent = projectScope;
    }
    base.Awake();
}
```
Option B is more reliable for DDO parent scopes.

### Task 4: Verify compilation

After all scope changes:
1. Open Unity project
2. Check Console for zero compilation errors
3. Enter Play mode in the Ethnicity scene — verify game starts normally
4. All existing Instance patterns still work (no consumers changed yet)

### Commit
```
feat(05-01): wire VContainer LifetimeScopes with service registrations

- BFDSoundManager implements IBFDSoundService
- BFDVOManager implements IBFDVOService
- BFDImageProvider implements IBFDImageService with property wrappers
- BFDProjectScope registers DDO services (audio, VO, image, persistence)
- BFDGamePlayScope registers scene components (ScreenBlocker, Curtains, PopupBarbie)
- BFDStudioScope registers StickersManager, ScreenBlocker, Curtains
- BFDScrapbookScope registers ScreenBlocker, Curtains
- Scene scopes inherit from BFDProjectScope via parent resolution
```

---

## Sub-Plan 05-02: Migrate Low-Dependency Singletons

### Objective
Add [Inject] fields to consumers of BFDScreenBlocker, BFDCurtains, and BFDPopupBarbie. Maintain dual-access pattern (Instance still works, [Inject] is preferred path).

### Why these are "low-dependency"
- BFDScreenBlocker: 9 consumer references across 6 files — simple activate/deactivate
- BFDCurtains: 8 consumer references across 5 files — open/close calls
- BFDPopupBarbie: 10 consumer references across 5 files — animation calls

None of these are DDO. They exist per-scene, making them safe for scene-scope injection.

### Files Modified
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDEthnicitySelection.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDUIManager.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDStudioManager.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/BFDSpriteButton.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Others/BFDCharacterSelection.cs`
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDScrapbook.cs` (or wherever BFDScrapbook.cs is)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDClothingHandler.cs`

### Dual-Access Pattern

For each consumer file, add `[Inject]` field AND a fallback property:

```csharp
using VContainer;

// At top of class:
[Inject] private BFDScreenBlocker _screenBlocker;
[Inject] private BFDCurtains _curtains;
[Inject] private BFDPopupBarbie _popupBarbie;

// Fallback properties (used during transition — remove in future cleanup):
private BFDScreenBlocker ScreenBlocker => _screenBlocker != null ? _screenBlocker : BFDScreenBlocker.instance;
private BFDCurtains Curtains => _curtains != null ? _curtains : BFDCurtains.Instance;
private BFDPopupBarbie PopupBarbie => _popupBarbie != null ? _popupBarbie : BFDPopupBarbie.Instance;
```

Then replace all `BFDScreenBlocker.instance.` with `ScreenBlocker.`, `BFDCurtains.Instance.` with `Curtains.`, `BFDPopupBarbie.Instance.` with `PopupBarbie.`.

### Consumer-by-Consumer Changes

**IMPORTANT**: Only add [Inject] fields for singletons that the specific consumer actually uses. Don't add unused [Inject] fields.

#### BFDEthnicitySelection.cs
Currently uses: BFDScreenBlocker (3 refs), BFDCurtains (3 refs), BFDPopupBarbie (2 refs)

Add:
```csharp
[Inject] private BFDScreenBlocker _screenBlocker;
[Inject] private BFDCurtains _curtains;
[Inject] private BFDPopupBarbie _popupBarbie;

private BFDScreenBlocker ScreenBlocker => _screenBlocker != null ? _screenBlocker : BFDScreenBlocker.instance;
private BFDCurtains Curtains => _curtains != null ? _curtains : BFDCurtains.Instance;
private BFDPopupBarbie PopupBarbie => _popupBarbie != null ? _popupBarbie : BFDPopupBarbie.Instance;
```

Replace:
- Line 70: `BFDScreenBlocker.instance.ActivateScreenBlocker(true)` → `ScreenBlocker.ActivateScreenBlocker(true)`
- Line 79: `BFDCurtains.Instance.CloseCurtains()` → `Curtains.CloseCurtains()`
- Line 72: `BFDPopupBarbie.Instance.PlayPopupAnimation_WithAudio(...)` → `PopupBarbie.PlayPopupAnimation_WithAudio(...)`
- Line 93: `BFDScreenBlocker.instance.ActivateScreenBlocker(true)` → `ScreenBlocker.ActivateScreenBlocker(true)`
- Line 95: `BFDCurtains.Instance.CloseCurtains()` → `Curtains.CloseCurtains()`
- Line 109: `BFDScreenBlocker.instance.ActivateScreenBlocker(true)` → `ScreenBlocker.ActivateScreenBlocker(true)`
- Line 111: `BFDCurtains.Instance.CloseCurtains()` → `Curtains.CloseCurtains()`
- Line 46: `BFDPopupBarbie.Instance.PlayPopupAnimation_WithAudio(...)` → `PopupBarbie.PlayPopupAnimation_WithAudio(...)`

**SPECIAL CASE — BFDEthnicitySelection.LoadScene_BackToHome():**
Lines 113-128 DESTROY BFDVOManager, BFDSoundManager, BFDImageProvider instances and null their static references. This is inside `#if KIDDOPIA` and handles exit-to-home. This code must be preserved as-is for now — it's the Kiddopia-specific cleanup when leaving the sub-game. The destroy-and-null pattern is needed because these DDO objects should not survive returning to the Kiddopia main app. We do NOT change this code in Phase 5.

#### BFDCharacterSelection.cs
Currently uses: BFDScreenBlocker (2 refs), BFDCurtains (2 refs), BFDPopupBarbie (2 refs)

Add [Inject] fields + fallback properties for all three. Replace 6 static references.

#### BFDUIManager.cs
Currently uses: BFDScreenBlocker (1 ref), BFDCurtains (1 ref)

Add [Inject] fields + fallback properties for BFDScreenBlocker and BFDCurtains. Replace 2 static references.

#### BFDStudioManager.cs
Currently uses: BFDScreenBlocker (1 ref), BFDCurtains (1 ref)

Add [Inject] fields + fallback properties for BFDScreenBlocker and BFDCurtains. Replace 2 static references.

Note: BFDStudioManager also has a commented-out BFDPopupBarbie.Instance reference (line 98) — leave as-is (it's already commented).

#### BFDScrapbook.cs
Currently uses: BFDScreenBlocker (1 ref), BFDCurtains (1 ref)

Add [Inject] fields + fallback properties. Replace 2 static references.

#### BFDSpriteButton.cs
Currently uses: BFDScreenBlocker (1 ref)

Add [Inject] field + fallback property. Replace 1 static reference.

**NOTE on BFDSpriteButton**: This is a UI component attached to many buttons. VContainer can inject into it IF the BFDSpriteButton is in a scene where a LifetimeScope exists. If BFDSpriteButton is instantiated dynamically (not in scene hierarchy at scope build time), VContainer won't auto-inject into it.

**Decision**: Check if BFDSpriteButton instances exist in the scene hierarchy at load time or are instantiated later. If instantiated later, keep using `BFDScreenBlocker.instance` for BFDSpriteButton (skip injection for this one component). The fallback property handles this gracefully.

#### BFDGameManager.cs
Currently uses: BFDPopupBarbie (4 refs)

Add [Inject] field + fallback property. Replace 4 static references.

#### BFDClothingHandler.cs
Currently uses: BFDPopupBarbie (1 ref at line 467)

Add [Inject] field + fallback property. Replace 1 static reference.

### DO NOT change Instance properties on BFDScreenBlocker, BFDCurtains, BFDPopupBarbie
Their `Instance` / `instance` static properties REMAIN. Dual-access means both paths work. Instance removal for these happens in Phase 6 or later cleanup.

### Verify
1. Project compiles with zero errors
2. Play through: Ethnicity → BodyType → GamePlayMain → Studio → ScrapBook → back
3. Curtain animations play on every scene transition
4. Screen blocker activates during transitions (prevents double-taps)
5. PopupBarbie animations play with voice-overs

### Commit
```
feat(05-02): migrate BFDScreenBlocker, BFDCurtains, BFDPopupBarbie to DI injection

- Add [Inject] fields with fallback properties to 8 consumer files
- Replace ~25 static Instance references with injected property access
- Dual-access pattern: VContainer [Inject] preferred, Instance fallback
- Instance properties preserved on all three singletons
- Zero behavior changes — identical curtain, blocker, popup animations
```

---

## Sub-Plan 05-03: Migrate Data/Utility Singletons

### Objective
Migrate BFDImageProvider and BFDStickersManager to DI injection. BFDItemLockManager stays as a static utility class (no migration needed).

### Why BFDItemLockManager stays static
BFDItemLockManager is NOT a singleton. It's a MonoBehaviour with only static methods (`ToggleLock_Cloths`, `ToggleLock_Patterns`, etc.). It has:
- No instance state
- No `Instance` property
- No `DontDestroyOnLoad`
- No lifecycle methods
- All methods are `public static`

It's effectively a static utility class that happens to inherit MonoBehaviour (likely historical). There is nothing to inject. Leave as-is.

### Files Modified
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDStudioManager.cs` (for BFDStickersManager + BFDImageProvider)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDScrapbook.cs` (for BFDImageProvider — main consumer)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/UI/BFDUILongPressItem.cs` (for BFDImageProvider)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Others/BFDStickers.cs` (for BFDStickersManager)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Others/BFDStickersHandle.cs` (for BFDStickersManager)

### BFDImageProvider Migration

BFDImageProvider is DDO, registered in BFDProjectScope as `IBFDImageService`.

**Consumers:**

#### BFDScrapbook.cs (main consumer — 8 refs)
Add:
```csharp
[Inject] private IBFDImageService _imageService;
private IBFDImageService ImageService => _imageService ?? (IBFDImageService)BFDImageProvider.Instance;
```

Replace all `BFDImageProvider.Instance.` calls:
- `BFDImageProvider.Instance.initialPictureCount` → `ImageService.InitialPictureCount`
- `BFDImageProvider.Instance.totalPicturesCount` → `ImageService.TotalPicturesCount`
- `BFDImageProvider.Instance.GetImagePath(i)` → `ImageService.GetImagePath(i)`
- `BFDImageProvider.Instance.initialPictureCount` (in loop) → `ImageService.InitialPictureCount`
- `BFDImageProvider.Instance.CheckIfDefaultImage(...)` → `ImageService.CheckIfDefaultImage(...)`
- etc.

**IMPORTANT**: BFDScrapbook accesses `initialPictureCount` and `totalPicturesCount` as PUBLIC FIELDS on BFDImageProvider. The IBFDImageService interface exposes them as PROPERTIES (`InitialPictureCount`, `TotalPicturesCount`). The explicit interface implementation added in 05-01 handles this. When accessed via `IBFDImageService`, properties are used. When accessed via `BFDImageProvider.Instance`, fields still work.

#### BFDStudioManager.cs (1 ref)
Add:
```csharp
[Inject] private IBFDImageService _imageService;
private IBFDImageService ImageService => _imageService ?? (IBFDImageService)BFDImageProvider.Instance;
```
Replace: `BFDImageProvider.Instance.AddImage(...)` → `ImageService.AddImage(...)`

#### BFDUILongPressItem.cs (1 ref)
Add:
```csharp
[Inject] private IBFDImageService _imageService;
private IBFDImageService ImageService => _imageService ?? (IBFDImageService)BFDImageProvider.Instance;
```
Replace: `BFDImageProvider.Instance.GetSprite_FromPath(myPath)` → `ImageService.GetSprite_FromPath(myPath)`

**NOTE**: BFDUILongPressItem may be dynamically instantiated (long press items in scrapbook list). If VContainer doesn't auto-inject, the fallback to `BFDImageProvider.Instance` kicks in. This is safe.

#### BFDEthnicitySelection.cs (destroy pattern — DO NOT CHANGE)
Lines 125-128 destroy `BFDImageProvider.Instance` on exit. This is Kiddopia-specific cleanup. Leave as-is.

### BFDStickersManager Migration

BFDStickersManager is scene-specific (Studio scene only), registered in BFDStudioScope.

**Consumers:**

#### BFDStudioManager.cs (1 ref)
Add:
```csharp
[Inject] private BFDStickersManager _stickersManager;
private BFDStickersManager StickersManager => _stickersManager != null ? _stickersManager : BFDStickersManager.Instance;
```
Replace: `BFDStickersManager.Instance.PictureClickSetup()` → `StickersManager.PictureClickSetup()`

#### BFDStickers.cs (7+ refs)
This is a component attached to individual sticker GameObjects, instantiated dynamically via `Instantiate()` in BFDStickersManager.AddSticker_OnPolaroid(). VContainer will NOT auto-inject into dynamically instantiated objects.

**Decision**: For BFDStickers.cs, keep using `BFDStickersManager.Instance` directly. The fallback pattern handles this, but since BFDStickers is ALWAYS dynamically instantiated, there's no point adding [Inject] — it will never be populated. Leave BFDStickers.cs unchanged.

#### BFDStickersHandle.cs (2 refs)
BFDStickersHandle is a serialized reference on BFDStickersManager (set in Inspector). It exists in the scene hierarchy. VContainer CAN inject into it.

Add:
```csharp
[Inject] private BFDStickersManager _stickersManager;
private BFDStickersManager StickersManager => _stickersManager != null ? _stickersManager : BFDStickersManager.Instance;
```
Replace:
- `BFDStickersManager.Instance.GetPictureContainer()` → `StickersManager.GetPictureContainer()`
- `BFDStickersManager.Instance.IsCenterPointInside(...)` → `StickersManager.IsCenterPointInside(...)`

### Verify
1. Project compiles with zero errors
2. Play GamePlayMain → Studio: take photo, add stickers, drag stickers, delete stickers
3. Studio → ScrapBook: scroll through images, long-press to delete, verify image count
4. Return to GamePlayMain from ScrapBook — no null refs
5. Repeat scene transitions 5 times — no memory leaks in Profiler

### Commit
```
feat(05-03): migrate BFDImageProvider and BFDStickersManager to DI injection

- BFDScrapbook, BFDStudioManager, BFDUILongPressItem use IBFDImageService injection
- BFDStudioManager, BFDStickersHandle use BFDStickersManager injection
- BFDStickers.cs unchanged (dynamically instantiated, cannot inject)
- BFDItemLockManager unchanged (pure static utility, nothing to inject)
- Dual-access fallback preserved for all migrated consumers
```

---

## Sub-Plan 05-04: Remove BFDSoundManager + BFDVOManager Instance Properties

### Objective
Remove the `Instance` / `instance` static properties from BFDSoundManager and BFDVOManager. This is safe because:

1. **BFDSoundManager**: Since Phase 2, ALL sound playback goes through `BFDGameEvents.RaiseSFX()`. No consumer calls `BFDSoundManager.Instance.PlaySFX()`. The remaining `BFDSoundManager.Instance` references are ONLY for accessing AudioClip fields (e.g., `BFDSoundManager.Instance.curtainClose`) which are passed to `BFDGameEvents.RaiseSFX()`.

2. **BFDVOManager**: Since Phase 2, most VO playback goes through events. BUT there are still 4 direct `BFDVOManager.instance` calls in BFDPopupBarbie and 1 in BFDSplashScript and 1 in BFDGameManager that use methods like `Get_Random_VoiceOver_Index()`, `Get_VoiceOver_Length()`, `Get_Random_Encouragement_VO()`, and `LoadAll_AudioClips()`.

### Strategy for BFDSoundManager.Instance Removal

The `BFDSoundManager.Instance` references are used ONLY to access public AudioClip fields, then pass them to `BFDGameEvents.RaiseSFX()`. Example:
```csharp
BFDGameEvents.RaiseSFX(BFDSoundManager.Instance.curtainClose);
```

**Approach**: Create a static accessor or keep a minimal static reference for the AudioClip fields. Two options:

**Option A (Recommended): Keep Instance BUT mark as internal/deprecated**
```csharp
// Mark the Instance as deprecated but keep for AudioClip field access
[System.Obsolete("Use BFDGameEvents.RaiseSFX() for playback. Instance only for clip references.")]
public static BFDSoundManager Instance;
```
This acknowledges that the Instance is still needed for clip access but not for method calls. Full removal happens when we create a proper SFX clip registry (future work).

**Option B: Create a SFX clip registry ScriptableObject**
Move all AudioClip references to a `BFDSFXLibrary` ScriptableObject, inject it via VContainer. This is the "right" solution but adds scope to Phase 5.

**Decision: Go with Option A** — mark Instance as `[Obsolete]` but keep it. The 26 references to `BFDSoundManager.Instance.someClip` are ALL AudioClip field accesses passed to events. Removing Instance would require either:
- Injecting BFDSoundManager into every consumer (defeats the purpose of event decoupling)
- Creating an SFX library SO (new scope)

Neither is worth it in Phase 5. The `[Obsolete]` warning ensures Phase 6 or future work addresses this.

### Strategy for BFDVOManager.instance Removal

BFDVOManager has DIRECT method calls (not just field access):

| File | Call | Purpose |
|------|------|---------|
| BFDPopupBarbie.cs:48 | `BFDVOManager.instance.Get_Random_VoiceOver_Index(voEnum)` | Get random VO index |
| BFDPopupBarbie.cs:49 | `BFDVOManager.instance.Get_VoiceOver_Length(voEnum, randomVOIndex)` | Get VO clip length for animation sync |
| BFDPopupBarbie.cs:110 | `BFDVOManager.instance.Get_Random_Encouragement_VO()` | Get random encouragement enum |
| BFDSplashScript.cs:91 | `BFDVOManager.instance.LoadAll_AudioClips()` | Load audio clips from bundle |
| BFDGameManager.cs:139 | `BFDVOManager.instance.Get_VoiceOver_Length(...)` | Get VO length for random outfit animation |

These calls use IBFDVOService methods. We can inject `IBFDVOService` into these consumers.

### Files Modified
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSoundManager.cs` (add [Obsolete] to Instance)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDVOManager.cs` (remove instance property)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDPopupBarbie.cs` (inject IBFDVOService)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDSplashScript.cs` (inject IBFDVOService)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Manager/BFDGameManager.cs` (inject IBFDVOService)
- `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/BFDEthnicitySelection.cs` (update destroy pattern)

### Task 1: Mark BFDSoundManager.Instance as Obsolete

In BFDSoundManager.cs, change:
```csharp
public static BFDSoundManager Instance;
```
to:
```csharp
[System.Obsolete("Phase 5: Use IBFDSoundService via DI for playback methods. Instance retained for AudioClip field access only.")]
public static BFDSoundManager Instance;
```

The Awake/OnDestroy stay the same. Instance is still set and used for clip field access.

### Task 2: Inject IBFDVOService into consumers and remove BFDVOManager.instance

**BFDPopupBarbie.cs:**
Add:
```csharp
using VContainer;

[Inject] private IBFDVOService _voService;
private IBFDVOService VOService => _voService ?? (IBFDVOService)BFDVOManager.instance;
```

Replace:
- Line 48: `BFDVOManager.instance.Get_Random_VoiceOver_Index(voEnum)` → `VOService.Get_Random_VoiceOver_Index(voEnum)`
- Line 49: `BFDVOManager.instance.Get_VoiceOver_Length(voEnum, randomVOIndex)` → `VOService.Get_VoiceOver_Length(voEnum, randomVOIndex)`
- Line 110: `BFDVOManager.instance.Get_Random_Encouragement_VO()` → use `VOService.PlayRandomEncouragementVO()` instead

Wait — `Get_Random_Encouragement_VO()` is NOT on the `IBFDVOService` interface. Let me check... IBFDVOService has `PlayRandomEncouragementVO()` and `PlayRandomEncouragementVO_NonFrequent()`, but NOT `Get_Random_Encouragement_VO()`.

BFDPopupBarbie.PlayEncouragementVO() does:
```csharp
VO_Enum encouragement = BFDVOManager.instance.Get_Random_Encouragement_VO();
PlayPopupAnimation_WithAudio(encouragement, false);
```

This gets a random encouragement VO enum, then plays animation+audio for it. The `PlayPopupAnimation_WithAudio` method itself calls `BFDVOManager.instance.Get_Random_VoiceOver_Index(voEnum)` and `BFDVOManager.instance.Get_VoiceOver_Length(voEnum, randomVOIndex)`.

**Solution**: Add `Get_Random_Encouragement_VO()` to IBFDVOService interface:
```csharp
public interface IBFDVOService
{
    void Play_VoiceOver(VO_Enum voType, int index = -1);
    int Get_Random_VoiceOver_Index(VO_Enum voType);
    float Get_VoiceOver_Length(VO_Enum voType, int index = 0);
    void PlayRandomEncouragementVO();
    void PlayRandomEncouragementVO_NonFrequent();
    VO_Enum Get_Random_Encouragement_VO(); // ADD THIS
}
```

Also add `LoadAll_AudioClips()` to IBFDVOService for BFDSplashScript:
```csharp
void LoadAll_AudioClips(); // ADD THIS
```

**Updated IBFDVOService.cs:**
```csharp
namespace BarbieFashionDesigner
{
    public interface IBFDVOService
    {
        void Play_VoiceOver(VO_Enum voType, int index = -1);
        int Get_Random_VoiceOver_Index(VO_Enum voType);
        float Get_VoiceOver_Length(VO_Enum voType, int index = 0);
        void PlayRandomEncouragementVO();
        void PlayRandomEncouragementVO_NonFrequent();
        VO_Enum Get_Random_Encouragement_VO();
        void LoadAll_AudioClips();
    }
}
```

**BFDSplashScript.cs:**
Add:
```csharp
using VContainer;

[Inject] private IBFDVOService _voService;
private IBFDVOService VOService => _voService ?? (IBFDVOService)BFDVOManager.instance;
```

Replace line 91: `BFDVOManager.instance.LoadAll_AudioClips()` → `VOService.LoadAll_AudioClips()`

**IMPORTANT — BFDSplashScript scene (BarbieFashionDesigner/Splash scene):**
This scene runs BEFORE GamePlayMain. Does it have a LifetimeScope? It doesn't need one if BFDProjectScope is DDO and already alive. But BFDProjectScope lives in the first scene that creates it.

**Question**: Which scene does BFDProjectScope's GameObject live in? If it's in the Splash scene, then BFDSplashScript can receive injection. If BFDProjectScope is in GamePlayMain, then BFDSplashScript runs BEFORE the scope exists, and injection won't work — the fallback to `BFDVOManager.instance` is critical.

**Resolution**: Put BFDProjectScope in the Splash (BarbieFashionDesigner) scene. That's where BFDSoundManager, BFDVOManager, BFDImageProvider GameObjects are created (they have DDO so they persist). BFDProjectScope should be in the same scene to register them.

**BFDGameManager.cs:**
Already has [Inject] fields from 05-02 (for BFDPopupBarbie). Add:
```csharp
[Inject] private IBFDVOService _voService;
private IBFDVOService VOService => _voService ?? (IBFDVOService)BFDVOManager.instance;
```

Replace line 139: `BFDVOManager.instance.Get_VoiceOver_Length(...)` → `VOService.Get_VoiceOver_Length(...)`

### Task 3: Remove BFDVOManager.instance static field

After ALL consumers are updated, modify BFDVOManager.cs:

Change:
```csharp
public static BFDVOManager instance;
```
to:
```csharp
[System.Obsolete("Phase 5: Use IBFDVOService via DI. Instance retained for BFDEthnicitySelection exit cleanup only.")]
public static BFDVOManager instance;
```

**Why not fully remove?** BFDEthnicitySelection.LoadScene_BackToHome() (lines 113-116) still does:
```csharp
if (BFDVOManager.instance != null)
{
    Destroy(BFDVOManager.instance.gameObject);
    BFDVOManager.instance = null;
}
```
This is inside `#if KIDDOPIA` and is the exit-to-home cleanup. We cannot change this without a Kiddopia-specific DI cleanup strategy. Mark as obsolete, keep the field.

### Task 4: Update IBFDVOService interface file

As described above, add `Get_Random_Encouragement_VO()` and `LoadAll_AudioClips()` to the interface.

File: `Assets/com.paperboatapps.barbiefashiondesigner/Runtime/Scripts/Infrastructure/Interfaces/IBFDVOService.cs`

### Verify
1. Project compiles with zero errors (Obsolete warnings are OK and expected)
2. Play from Splash scene through full flow: Splash → Ethnicity → BodyType → GamePlayMain → Studio → ScrapBook
3. Verify audio: button clicks, curtain sounds, clothing switch sounds in every scene
4. Verify voice-overs: intro VO on splash, welcome VO on ethnicity, encouragement VOs during customization, popup Barbie lip sync matches VO length
5. Scene reload stress test: GamePlayMain → Studio → GamePlayMain → Studio (10 cycles) — zero null refs, zero console errors
6. Memory profiler: no growth across 10 scene transitions

### Commit
```
feat(05-04): inject IBFDVOService into consumers, mark Instance properties obsolete

- Add Get_Random_Encouragement_VO() and LoadAll_AudioClips() to IBFDVOService
- BFDPopupBarbie, BFDSplashScript, BFDGameManager inject IBFDVOService
- BFDSoundManager.Instance marked [Obsolete] (retained for AudioClip field access)
- BFDVOManager.instance marked [Obsolete] (retained for Kiddopia exit cleanup)
- All direct .instance method calls replaced with injected service
- Zero behavior changes — audio plays identically
```

---

## Summary of All Changes by File

| File | 05-01 | 05-02 | 05-03 | 05-04 |
|------|-------|-------|-------|-------|
| BFDProjectScope.cs | Register services | - | - | - |
| BFDGamePlayScope.cs | Register components | - | - | - |
| BFDStudioScope.cs | Register components | - | - | - |
| BFDScrapbookScope.cs | Register components | - | - | - |
| BFDSoundManager.cs | `: IBFDSoundService` | - | - | `[Obsolete]` Instance |
| BFDVOManager.cs | `: IBFDVOService` | - | - | `[Obsolete]` instance |
| BFDImageProvider.cs | `: IBFDImageService` + props | - | - | - |
| IBFDVOService.cs | - | - | - | Add 2 methods |
| BFDEthnicitySelection.cs | - | [Inject] 3 singletons | - | - |
| BFDCharacterSelection.cs | - | [Inject] 3 singletons | - | - |
| BFDUIManager.cs | - | [Inject] 2 singletons | - | - |
| BFDStudioManager.cs | - | [Inject] 2 singletons | [Inject] 2 services | - |
| BFDGameManager.cs | - | [Inject] PopupBarbie | - | [Inject] IBFDVOService |
| BFDSpriteButton.cs | - | [Inject] ScreenBlocker | - | - |
| BFDScrapbook.cs | - | [Inject] 2 singletons | [Inject] IBFDImageService | - |
| BFDClothingHandler.cs | - | [Inject] PopupBarbie | - | - |
| BFDStickersHandle.cs | - | - | [Inject] StickersManager | - |
| BFDUILongPressItem.cs | - | - | [Inject] IBFDImageService | - |
| BFDPopupBarbie.cs | - | - | - | [Inject] IBFDVOService |
| BFDSplashScript.cs | - | - | - | [Inject] IBFDVOService |

## Unity Editor Manual Steps (Required After Code Changes)

These steps MUST be done in Unity Editor and cannot be automated by Claude:

### After 05-01:
1. **Splash/BarbieFashionDesigner scene**: Create `BFDProjectScope` GameObject, add component, wire serialized references to BFDSoundManager/BFDVOManager/BFDImageProvider GameObjects
2. **GamePlayMain scene**: Create `BFDGamePlayScope` GameObject, add component, set parent to BFDProjectScope
3. **Studio scene**: Create `BFDStudioScope` GameObject, add component, set parent to BFDProjectScope
4. **ScrapBook scene**: Create `BFDScrapbookScope` GameObject, add component, set parent to BFDProjectScope

### Parent Scope Wiring:
Add this to each scene scope (BFDGamePlayScope, BFDStudioScope, BFDScrapbookScope):
```csharp
protected override void Awake()
{
    var projectScope = FindObjectOfType<BFDProjectScope>();
    if (projectScope != null)
    {
        Parent = projectScope;
    }
    base.Awake();
}
```
This finds the DDO BFDProjectScope at runtime and sets it as parent, so scene scopes can resolve project-lifetime services.

## Risk Mitigation

1. **Fallback pattern**: Every [Inject] field has a `?? Instance` fallback. If VContainer fails to inject (scope missing, wrong scene, dynamic instantiation), the existing singleton pattern kicks in. Zero breakage.

2. **Incremental**: Each sub-plan adds injection to a small group. If 05-02 breaks, only low-dep singletons are affected. Roll back one commit.

3. **No Instance removal for scene singletons**: BFDScreenBlocker, BFDCurtains, BFDPopupBarbie keep their Instance properties. Only audio managers get `[Obsolete]` markers.

4. **Kiddopia exit path preserved**: The destroy-and-null pattern in BFDEthnicitySelection.LoadScene_BackToHome() is not touched.

5. **Dynamic instantiation handled**: BFDStickers.cs and potentially BFDSpriteButton/BFDUILongPressItem use fallback to Instance when VContainer can't inject.
