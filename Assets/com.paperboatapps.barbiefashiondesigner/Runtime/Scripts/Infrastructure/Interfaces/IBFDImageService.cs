using UnityEngine;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Abstraction for scrapbook image I/O.
    /// Implemented by BFDImageProvider. Provides image loading, saving,
    /// and deletion tracking for the scrapbook feature.
    /// </summary>
    public interface IBFDImageService
    {
        int TotalPicturesCount { get; }
        int InitialPictureCount { get; }
        Sprite GetSprite(int index);
        Sprite GetSprite_FromPath(int index);
        Sprite GetSprite_FromPath(string filePath);
        string GetImagePath(int index);
        void AddImage(string imageName, string imagePath, Texture2D tex);
        bool CheckIfDefaultImage(string imageName);
        void SetupImageProvider();
    }
}
