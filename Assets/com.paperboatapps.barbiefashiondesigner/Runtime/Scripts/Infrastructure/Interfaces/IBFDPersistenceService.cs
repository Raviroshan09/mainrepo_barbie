namespace BarbieFashionDesigner
{
    /// <summary>
    /// Abstraction for persistent data storage.
    /// Replaces direct PlayerPrefs/PBPlayerPrefs usage with a testable,
    /// swappable backend (JSON file, in-memory for tests, etc.).
    /// </summary>
    public interface IBFDPersistenceService
    {
        void SetInt(string key, int value);
        int GetInt(string key, int defaultValue = 0);

        void SetString(string key, string value);
        string GetString(string key, string defaultValue = "");

        void SetFloat(string key, float value);
        float GetFloat(string key, float defaultValue = 0f);

        bool HasKey(string key);
        void DeleteKey(string key);
        void DeleteAll();
        void Save();
    }
}
