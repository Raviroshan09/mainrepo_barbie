using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Scene-lifetime VContainer scope for the GamePlayMain scene.
    /// Registers scene-specific components:
    ///   - BFDScreenBlocker, BFDCurtains, BFDPopupBarbie
    ///   - BFDGameManager, BFDUIManager, BFDClothingHandler (as IBFDClothingHandler)
    ///   - BFDTutorialManager, BFDCameraScript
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
                parentReference.Object = projectScope;
            }
            base.Awake();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponentInHierarchy<BFDScreenBlocker>();
            builder.RegisterComponentInHierarchy<BFDCurtains>();
            builder.RegisterComponentInHierarchy<BFDPopupBarbie>();

            // Phase 6: Game logic singletons
            builder.RegisterComponentInHierarchy<BFDGameManager>();
            builder.RegisterComponentInHierarchy<BFDUIManager>();
            builder.RegisterComponentInHierarchy<BFDClothingHandler>().As<IBFDClothingHandler>().As<IBFDClothingData>();
            builder.RegisterComponentInHierarchy<BFDTutorialManager>();
            builder.RegisterComponentInHierarchy<BFDCameraScript>();
        }
    }
}
