
using AYellowpaper.SerializedCollections;
using UnityEngine;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ContentDelivery
{

    [CreateAssetMenu(menuName = "ContentDelivery/ContentInfoCollection")]
    public class ContentInfoCollection : ScriptableObject {
        [SerializeField] public SerializedDictionary<string, ContentInfo> contentInfos;
    }
}