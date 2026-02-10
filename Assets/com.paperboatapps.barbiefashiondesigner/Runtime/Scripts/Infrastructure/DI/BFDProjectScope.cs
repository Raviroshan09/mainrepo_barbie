using VContainer;
using VContainer.Unity;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Project-lifetime VContainer scope (DontDestroyOnLoad).
    /// Registers services that persist across all scenes:
    ///   - Audio (BFDSoundManager, BFDVOManager)
    ///   - Persistence (BFDJsonPersistence)
    ///   - Image I/O (BFDImageProvider)
    ///   - Game Config (BFDGameConfig)
    ///
    /// Attach this MonoBehaviour to a GameObject in the first scene.
    /// Scene-specific scopes (BFDGamePlayScope, BFDStudioScope, etc.)
    /// should set this as their parent scope.
    ///
    /// NOTE: Phase 0 — registrations are empty placeholders.
    /// Actual bindings will be added in Phase 5 when singletons
    /// are migrated to DI.
    /// </summary>
    public class BFDProjectScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            // Phase 0: Infrastructure only (no runtime registrations yet)
            // Phase 5+ will add:
            // builder.Register<BFDGameConfig>(Lifetime.Singleton);
            // builder.Register<IBFDPersistenceService, BFDJsonPersistence>(Lifetime.Singleton);
            // builder.RegisterComponentInHierarchy<BFDSoundManager>().As<IBFDSoundService>();
            // builder.RegisterComponentInHierarchy<BFDVOManager>().As<IBFDVOService>();
            // builder.RegisterComponentInHierarchy<BFDImageProvider>().As<IBFDImageService>();
        }
    }
}
