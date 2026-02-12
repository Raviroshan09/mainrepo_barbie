using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace BarbieFashionDesigner.Tests
{
    [TestFixture]
    public class BFDJsonPersistenceTests
    {
        private string _tempFilePath;
        private BFDJsonPersistence _persistence;

        /// <summary>
        /// Creates a BFDJsonPersistence instance with _filePath redirected to a temp file.
        /// The default constructor sets _filePath to Application.persistentDataPath/bfd_save.json,
        /// so we use reflection to override it after construction.
        /// </summary>
        private BFDJsonPersistence CreatePersistenceWithTempPath()
        {
            var instance = new BFDJsonPersistence();

            // Override _filePath to point to our temp file
            FieldInfo filePathField = typeof(BFDJsonPersistence).GetField("_filePath",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(filePathField, "_filePath field should exist");
            filePathField.SetValue(instance, _tempFilePath);

            // Clear any data loaded from the real path
            instance.DeleteAll();

            return instance;
        }

        [SetUp]
        public void SetUp()
        {
            _tempFilePath = Path.Combine(Path.GetTempPath(),
                "BFDJsonPersistenceTests_" + System.Guid.NewGuid().ToString("N") + ".json");
            _persistence = CreatePersistenceWithTempPath();
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_tempFilePath))
            {
                File.Delete(_tempFilePath);
            }
        }

        #region Int Tests

        [Test]
        public void SetInt_GetInt_RoundTrips()
        {
            _persistence.SetInt("key", 42);
            Assert.AreEqual(42, _persistence.GetInt("key"));
        }

        [Test]
        public void GetInt_DefaultValue_WhenMissing()
        {
            Assert.AreEqual(99, _persistence.GetInt("missing", 99));
        }

        #endregion

        #region String Tests

        [Test]
        public void SetString_GetString_RoundTrips()
        {
            _persistence.SetString("key", "value");
            Assert.AreEqual("value", _persistence.GetString("key"));
        }

        [Test]
        public void GetString_DefaultValue_WhenMissing()
        {
            Assert.AreEqual("def", _persistence.GetString("missing", "def"));
        }

        #endregion

        #region Float Tests

        [Test]
        public void SetFloat_GetFloat_RoundTrips()
        {
            _persistence.SetFloat("key", 3.14f);
            Assert.AreEqual(3.14f, _persistence.GetFloat("key"), 0.001f);
        }

        #endregion

        #region HasKey Tests

        [Test]
        public void HasKey_ReturnsTrue_WhenKeyExists()
        {
            _persistence.SetInt("exists", 1);
            Assert.IsTrue(_persistence.HasKey("exists"));
        }

        [Test]
        public void HasKey_ReturnsFalse_WhenKeyMissing()
        {
            Assert.IsFalse(_persistence.HasKey("missing"));
        }

        #endregion

        #region DeleteKey Tests

        [Test]
        public void DeleteKey_RemovesKey()
        {
            _persistence.SetInt("toDelete", 10);
            Assert.IsTrue(_persistence.HasKey("toDelete"));

            _persistence.DeleteKey("toDelete");
            Assert.AreEqual(0, _persistence.GetInt("toDelete", 0));
            Assert.IsFalse(_persistence.HasKey("toDelete"));
        }

        #endregion

        #region DeleteAll Tests

        [Test]
        public void DeleteAll_ClearsAllData()
        {
            _persistence.SetInt("intKey", 1);
            _persistence.SetString("strKey", "val");
            _persistence.SetFloat("floatKey", 1.0f);

            _persistence.DeleteAll();

            Assert.AreEqual(0, _persistence.GetInt("intKey", 0));
            Assert.AreEqual("", _persistence.GetString("strKey", ""));
            Assert.AreEqual(0f, _persistence.GetFloat("floatKey", 0f), 0.001f);
        }

        #endregion

        #region Save / Persistence Tests

        [Test]
        public void Save_CreatesJsonFile()
        {
            // Delete the file first if it exists from CreatePersistenceWithTempPath
            if (File.Exists(_tempFilePath))
                File.Delete(_tempFilePath);

            _persistence.SetInt("trigger_save", 1);
            _persistence.Save();

            Assert.IsTrue(File.Exists(_tempFilePath), "JSON file should exist on disk after explicit Save()");
        }

        [Test]
        public void Persistence_SurvivesReload()
        {
            _persistence.SetInt("persistedInt", 123);
            _persistence.SetString("persistedStr", "hello");
            _persistence.SetFloat("persistedFloat", 9.81f);
            _persistence.Save();

            // Create a NEW instance pointing to the same temp file
            var reloaded = new BFDJsonPersistence();
            FieldInfo filePathField = typeof(BFDJsonPersistence).GetField("_filePath",
                BindingFlags.NonPublic | BindingFlags.Instance);
            filePathField.SetValue(reloaded, _tempFilePath);

            // Force reload from disk
            MethodInfo loadMethod = typeof(BFDJsonPersistence).GetMethod("Load",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsNotNull(loadMethod, "Load method should exist");
            loadMethod.Invoke(reloaded, null);

            Assert.AreEqual(123, reloaded.GetInt("persistedInt"));
            Assert.AreEqual("hello", reloaded.GetString("persistedStr"));
            Assert.AreEqual(9.81f, reloaded.GetFloat("persistedFloat"), 0.001f);
        }

        #endregion

        #region Migration Tests

        [Test]
        public void IsMigrated_InitiallyFalse()
        {
            Assert.IsFalse(_persistence.IsMigrated());
        }

        [Test]
        public void SetMigrated_ThenIsMigrated_ReturnsTrue()
        {
            _persistence.SetMigrated();
            Assert.IsTrue(_persistence.IsMigrated());
        }

        #endregion
    }
}
