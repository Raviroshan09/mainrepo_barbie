using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// JSON file-based persistence backend, replacing PlayerPrefs/PBPlayerPrefs.
    /// Data is stored at Application.persistentDataPath/bfd_save.json.
    ///
    /// On first use, if PlayerPrefs data exists, it migrates existing values
    /// to JSON and sets a migration flag to prevent re-migration.
    ///
    /// Thread-safe for single-threaded Unity usage. Save() writes to disk.
    /// </summary>
    public class BFDJsonPersistence : IBFDPersistenceService
    {
        private const string FILE_NAME = "bfd_save.json";
        private const string MIGRATION_KEY = "_migrated";

        private BFDSaveData _data;
        private string _filePath;
        private bool _dirty;

        public BFDJsonPersistence()
        {
            _filePath = Path.Combine(Application.persistentDataPath, FILE_NAME);
            Load();
        }

        public void SetInt(string key, int value)
        {
            _data.intValues[key] = value;
            _dirty = true;
            Save();
        }

        public int GetInt(string key, int defaultValue = 0)
        {
            if (_data.intValues.TryGetValue(key, out int value))
                return value;
            return defaultValue;
        }

        public void SetString(string key, string value)
        {
            _data.stringValues[key] = value;
            _dirty = true;
            Save();
        }

        public string GetString(string key, string defaultValue = "")
        {
            if (_data.stringValues.TryGetValue(key, out string value))
                return value;
            return defaultValue;
        }

        public void SetFloat(string key, float value)
        {
            _data.floatValues[key] = value;
            _dirty = true;
            Save();
        }

        public float GetFloat(string key, float defaultValue = 0f)
        {
            if (_data.floatValues.TryGetValue(key, out float value))
                return value;
            return defaultValue;
        }

        public bool HasKey(string key)
        {
            return _data.intValues.ContainsKey(key)
                || _data.stringValues.ContainsKey(key)
                || _data.floatValues.ContainsKey(key);
        }

        public void DeleteKey(string key)
        {
            bool removed = false;
            removed |= _data.intValues.Remove(key);
            removed |= _data.stringValues.Remove(key);
            removed |= _data.floatValues.Remove(key);
            if (removed)
            {
                _dirty = true;
                Save();
            }
        }

        public void DeleteAll()
        {
            _data = new BFDSaveData();
            _dirty = true;
            Save();
        }

        public void Save()
        {
            if (!_dirty) return;

            try
            {
                // JsonUtility.ToJson does NOT call ISerializationCallbackReceiver.OnBeforeSerialize,
                // so we must manually sync the parallel key/value lists before serializing.
                _data.intValues.OnBeforeSerialize();
                _data.stringValues.OnBeforeSerialize();
                _data.floatValues.OnBeforeSerialize();

                string json = JsonUtility.ToJson(_data, true);
                File.WriteAllText(_filePath, json);
                _dirty = false;
            }
            catch (Exception e)
            {
                Debug.LogError($"[BFDJsonPersistence] Failed to save: {e.Message}");
            }
        }

        private void Load()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    string json = File.ReadAllText(_filePath);
                    _data = JsonUtility.FromJson<BFDSaveData>(json) ?? new BFDSaveData();

                    // JsonUtility.FromJson does NOT call ISerializationCallbackReceiver.OnAfterDeserialize,
                    // so we must manually populate the Dictionary base from the deserialized key/value lists.
                    _data.intValues.OnAfterDeserialize();
                    _data.stringValues.OnAfterDeserialize();
                    _data.floatValues.OnAfterDeserialize();
                }
                catch (Exception e)
                {
                    Debug.LogError($"[BFDJsonPersistence] Failed to load save file: {e.Message}");
                    _data = new BFDSaveData();
                }
            }
            else
            {
                _data = new BFDSaveData();
            }
        }

        /// <summary>
        /// Checks if migration from PlayerPrefs has already been done.
        /// </summary>
        public bool IsMigrated()
        {
            return _data.intValues.ContainsKey(MIGRATION_KEY) && _data.intValues[MIGRATION_KEY] == 1;
        }

        /// <summary>
        /// Marks the migration as complete.
        /// </summary>
        public void SetMigrated()
        {
            _data.intValues[MIGRATION_KEY] = 1;
            _dirty = true;
            Save();
        }
    }

    /// <summary>
    /// Serializable data container for JSON persistence.
    /// Uses SerializableDictionary wrappers since Unity's JsonUtility
    /// does not serialize Dictionary directly.
    /// </summary>
    [Serializable]
    public class BFDSaveData
    {
        public SerializableDictionary<string, int> intValues = new SerializableDictionary<string, int>();
        public SerializableDictionary<string, string> stringValues = new SerializableDictionary<string, string>();
        public SerializableDictionary<string, float> floatValues = new SerializableDictionary<string, float>();
    }

    /// <summary>
    /// Minimal serializable dictionary for JsonUtility.
    /// JsonUtility cannot serialize Dictionary<K,V> directly, so we use
    /// parallel lists of keys and values.
    /// </summary>
    [Serializable]
    public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
    {
        [SerializeField] private List<TKey> _keys = new List<TKey>();
        [SerializeField] private List<TValue> _values = new List<TValue>();

        public void OnBeforeSerialize()
        {
            _keys.Clear();
            _values.Clear();
            foreach (var kvp in this)
            {
                _keys.Add(kvp.Key);
                _values.Add(kvp.Value);
            }
        }

        public void OnAfterDeserialize()
        {
            Clear();
            int count = Math.Min(_keys.Count, _values.Count);
            for (int i = 0; i < count; i++)
            {
                this[_keys[i]] = _values[i];
            }
        }
    }
}
