using VContainer;
using VContainer.Unity;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Scene-lifetime VContainer scope for the ScrapBook scene.
    /// Registers:
    ///   - BFDScrapbook
    ///
    /// This scope inherits from BFDProjectScope (set via Inspector parent reference).
    ///
    /// NOTE: Phase 0 — registrations are empty placeholders.
    /// Actual bindings will be added in Phases 5-6.
    /// </summary>
    public class BFDScrapbookScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            // Phase 0: Infrastructure only (no runtime registrations yet)
            // Phase 5-6 will add:
            // builder.RegisterComponentInHierarchy<BFDScrapbook>();
        }
    }
}
