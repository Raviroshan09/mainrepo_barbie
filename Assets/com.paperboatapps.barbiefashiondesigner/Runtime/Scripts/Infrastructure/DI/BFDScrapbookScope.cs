using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Scene-lifetime VContainer scope for the ScrapBook scene.
    /// Registers:
    ///   - BFDScreenBlocker, BFDCurtains
    ///
    /// Inherits from BFDProjectScope via runtime parent resolution.
    ///
    /// IMPORTANT (Unity Editor manual step):
    /// Create a BFDScrapbookScope GameObject in the ScrapBook scene
    /// and add this component.
    /// </summary>
    public class BFDScrapbookScope : LifetimeScope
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
            builder.RegisterComponentInHierarchy<BFDScreenBlocker>();
            builder.RegisterComponentInHierarchy<BFDCurtains>();
        }
    }
}
