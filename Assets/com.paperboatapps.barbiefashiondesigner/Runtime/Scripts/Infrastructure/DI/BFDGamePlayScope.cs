using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Scene-lifetime VContainer scope for the GamePlayMain scene.
    /// Registers scene-specific components:
    ///   - BFDScreenBlocker, BFDCurtains, BFDPopupBarbie
    ///
    /// Inherits from BFDProjectScope via runtime parent resolution.
    ///
    /// IMPORTANT (Unity Editor manual step):
    /// Create a BFDGamePlayScope GameObject in the GamePlayMain scene
    /// and add this component.
    /// </summary>
    public class BFDGamePlayScope : LifetimeScope
    {
        protected override void Awake()
        {
            var projectScope = FindObjectOfType<BFDProjectScope>();
            if (projectScope != null)
            {
                Parent = projectScope;
            }
            base.Awake();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<BFDScreenBlocker>();
            builder.RegisterComponentInHierarchy<BFDCurtains>();
            builder.RegisterComponentInHierarchy<BFDPopupBarbie>();
        }
    }
}
