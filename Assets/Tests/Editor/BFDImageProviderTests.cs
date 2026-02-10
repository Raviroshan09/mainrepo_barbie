using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace BarbieFashionDesigner.Tests
{
    [TestFixture]
    public class BFDImageProviderTests
    {
        private GameObject _providerGO;
        private BFDImageProvider _provider;
        private string _tempDir;

        [SetUp]
        public void SetUp()
        {
            _providerGO = new GameObject("ImageProvider");
            _provider = _providerGO.AddComponent<BFDImageProvider>();

            _tempDir = Path.Combine(Path.GetTempPath(), "BFDImageProviderTests_" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_providerGO);

            if (Directory.Exists(_tempDir))
            {
                Directory.Delete(_tempDir, true);
            }
        }

        /// <summary>
        /// Sets the private serialized 'defaultPictures' field via reflection.
        /// </summary>
        private void SetDefaultPictures(Texture2D[] textures)
        {
            FieldInfo field = typeof(BFDImageProvider).GetField("defaultPictures",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(field, "defaultPictures field should exist");
            field.SetValue(_provider, textures);
        }

        /// <summary>
        /// Creates a minimal valid PNG file at the given path (a 1x1 white pixel).
        /// </summary>
        private string CreateTempPng(string fileName)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            byte[] pngData = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);

            string filePath = Path.Combine(_tempDir, fileName);
            File.WriteAllBytes(filePath, pngData);
            return filePath;
        }

        #region CheckIfDefaultImage Tests

        [Test]
        public void CheckIfDefaultImage_MatchingName_ReturnsTrue()
        {
            var tex = new Texture2D(1, 1);
            tex.name = "testImg";
            SetDefaultPictures(new[] { tex });

            Assert.IsTrue(_provider.CheckIfDefaultImage("testImg"));

            Object.DestroyImmediate(tex);
        }

        [Test]
        public void CheckIfDefaultImage_NonMatchingName_ReturnsFalse()
        {
            var tex = new Texture2D(1, 1);
            tex.name = "testImg";
            SetDefaultPictures(new[] { tex });

            Assert.IsFalse(_provider.CheckIfDefaultImage("other"));

            Object.DestroyImmediate(tex);
        }

        [Test]
        public void CheckIfDefaultImage_CaseInsensitive()
        {
            // CheckIfDefaultImage uses string.Compare(tex.name, imageName, true) → case-insensitive
            var tex = new Texture2D(1, 1);
            tex.name = "testImg";
            SetDefaultPictures(new[] { tex });

            Assert.IsTrue(_provider.CheckIfDefaultImage("TESTIMG"));

            Object.DestroyImmediate(tex);
        }

        #endregion

        #region GetSprite_FromPath Tests

        [Test]
        public void GetSprite_FromPath_ValidFile_ReturnsSprite()
        {
            string filePath = CreateTempPng("valid_test.png");
            Sprite sprite = _provider.GetSprite_FromPath(filePath);

            Assert.IsNotNull(sprite, "Should return a valid Sprite for an existing PNG file");

            Object.DestroyImmediate(sprite.texture);
            Object.DestroyImmediate(sprite);
        }

        [Test]
        public void GetSprite_FromPath_MissingFile_ReturnsNull()
        {
            string nonExistentPath = Path.Combine(_tempDir, "does_not_exist.png");
            Sprite sprite = _provider.GetSprite_FromPath(nonExistentPath);

            Assert.IsNull(sprite, "Should return null for a non-existent file");
        }

        #endregion

        #region AddImage Tests

        [Test]
        public void AddImage_IncrementsTotalCount()
        {
            SetDefaultPictures(new Texture2D[0]);

            int initialCount = _provider.totalPicturesCount;
            var tex = new Texture2D(1, 1);
            string imagePath = Path.Combine(_tempDir, "newImage.png");

            _provider.AddImage("newImage", imagePath, tex);

            Assert.AreEqual(initialCount + 1, _provider.totalPicturesCount);

            Object.DestroyImmediate(tex);
        }

        [Test]
        public void AddImage_InsertsAtBeginning()
        {
            SetDefaultPictures(new Texture2D[0]);

            var tex = new Texture2D(1, 1);
            string imagePath = Path.Combine(_tempDir, "firstImage.png");

            _provider.AddImage("firstImage", imagePath, tex);

            Assert.AreEqual(imagePath, _provider.GetImagePath(0));

            Object.DestroyImmediate(tex);
        }

        [Test]
        public void AddImage_NullTexture_ReturnsEarly()
        {
            SetDefaultPictures(new Texture2D[0]);

            int initialCount = _provider.totalPicturesCount;

            // Calling AddImage with null texture should log an error and return early
            LogAssert.Expect(LogType.Error, "Texture is null. Cannot add image.");
            _provider.AddImage("nullImg", "somePath", null);

            Assert.AreEqual(initialCount, _provider.totalPicturesCount,
                "Total count should not change when texture is null");
        }

        #endregion
    }
}
