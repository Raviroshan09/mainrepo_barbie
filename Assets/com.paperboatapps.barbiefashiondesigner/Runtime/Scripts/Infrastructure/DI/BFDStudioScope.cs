using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Scene-lifetime VContainer scope for the Studio scene.
    /// Registers:
    ///   - BFDStickersManager, BFDScreenBlocker, BFDCurtains
    ///   - BFDStudioManager, BFDTutorialManager
    ///
    /// Inherits from BFDProjectScope via runtime parent resolution.
    ///
    /// IMPORTANT (Unity Editor manual step):
    /// Create a BFDStudioScope GameObject in the Studio scene
    /// and add this component.
    /// </summary>
    public class BFDStudioScope : LifetimeScope
    {
        protected override void Awake()
        {
            var projectScope = FindObjectOfType<BFDProjectScope>();
            if (projectScope != null)
            {
                parentReference.Object = projectScope;
            }
            base.Awake();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<BFDStickersManager>();
            builder.RegisterComponentInHierarchy<BFDScreenBlocker>();
            builder.RegisterComponentInHierarchy<BFDCurtains>();

            // Phase 6: Studio scene singletons
            builder.RegisterComponentInHierarchy<BFDStudioManager>();
            builder.RegisterComponentInHierarchy<BFDTutorialManager>();
        }
    }
}
