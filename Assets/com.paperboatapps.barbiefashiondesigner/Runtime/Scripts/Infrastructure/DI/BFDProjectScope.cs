using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Project-lifetime VContainer scope (DontDestroyOnLoad).
    /// Registers services that persist across all scenes:
    ///   - Audio (BFDSoundManager as IBFDSoundService)
    ///   - Voice-over (BFDVOManager as IBFDVOService)
    ///   - Persistence (BFDJsonPersistence as IBFDPersistenceService)
    ///   - Image I/O (BFDImageProvider as IBFDImageService)
    ///   - Game state (BFDGameState as IBFDGameState)
    ///
    /// Attach this MonoBehaviour to a GameObject in the Splash scene.
    /// Scene-specific scopes use code-based parent resolution to inherit
    /// from this scope at runtime.
    ///
    /// IMPORTANT (Unity Editor manual step):
    /// Wire the serialized references (soundManager, voManager, imageProvider)
    /// to the corresponding GameObjects in the scene Inspector.
    /// </summary>
    public class BFDProjectScope : LifetimeScope
    {
        [SerializeField] private BFDSoundManager soundManager;
        [SerializeField] private BFDVOManager voManager;
        [SerializeField] private BFDImageProvider imageProvider;

        protected override void Awake()
        {
            DontDestroyOnLoad(gameObject);
            base.Awake();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            // Pure C# services (not MonoBehaviours)
            builder.Register<BFDJsonPersistence>(Lifetime.Singleton).As<IBFDPersistenceService>();
            builder.Register<BFDGameState>(Lifetime.Singleton).As<IBFDGameState>();
            builder.Register<BFDCharacterProvider>(Lifetime.Singleton);

            // DDO MonoBehaviour services — registered via serialized references
            // (these are separate DDO GameObjects, so RegisterComponentInHierarchy won't find them)
            builder.RegisterComponent(soundManager).As<IBFDSoundService>();
            builder.RegisterComponent(voManager).As<IBFDVOService>();
            builder.RegisterComponent(imageProvider).As<IBFDImageService>();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                BFDPlayerPrefManager.FlushToDisk();
            }
        }

        private void OnApplicationQuit()
        {
            BFDPlayerPrefManager.FlushToDisk();
        }

        private void OnDestroy()
        {
            BFDPlayerPrefManager.FlushToDisk();
        }
    }
}
