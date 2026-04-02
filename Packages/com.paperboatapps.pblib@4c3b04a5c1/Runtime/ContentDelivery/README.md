# ContentDelivery

The `ContentDelivery` namespace contains classes and methods for managing and delivering content within the application. This includes loading asset bundles, managing content metadata, and handling different content delivery types.

## Classes

### `ContentManager` Class

The `ContentManager` class is responsible for managing content metadata and loading asset bundles. It follows the Singleton pattern to ensure only one instance exists.

#### Methods

- **`LoadContent(string contentName)`**
  - Starts loading the bundles asynchronously for the specified content.

- **`LoadBundle(string contentName, string bundleName, System.Action<bool> callback)`**
  - Loads the specified asset bundle. If the bundle is not downloaded, it initiates the download.

#### Example Usage

```csharp
List<ContentInfo.AssetBundleInfo> loadAsyncBundles = contentInfo.GetBundlesForLoadMode(ContentInfo.BundleLoadMode.LoadAsync);
for (int i = 0; i < loadAsyncBundles.Count; i++) {
    StartCoroutine(LoadBundle(contentName, loadAsyncBundles[i].bundleName, null));
}

public IEnumerator LoadBundle(string contentName, string bundleName, System.Action<bool> callback) {
    if (ContentInfos.TryGetValue(contentName, out ContentInfo contentInfo)) {
        var config = contentInfo.GetConfig();
        string platform = "iOS";
#if UNITY_ANDROID
        platform = "Android";
#endif
        string path = "";

        if (isEditorMode) {
            path = $"{Application.dataPath}/ContentDelivery/{contentInfo.ContentName}/{contentInfo.GameName}/{platform}/{bundleName}";
        } else {
            if (config.DeliveryType == ContentInfo.ContentDeliveryType.Bundled ||
                config.DeliveryType == ContentInfo.ContentDeliveryType.ODR ||
                config.DeliveryType == ContentInfo.ContentDeliveryType.PAD) {
                
                // For Bundled/ODR/PAD, load from ContentDelivery folder
                if (Application.platform == RuntimePlatform.OSXEditor) {
                    path = $"{Application.dataPath}/ContentDelivery/{contentInfo.ContentName}/{contentInfo.GameName}/{platform}/{bundleName}";
                } else {
                    if (config.DeliveryType == ContentInfo.ContentDeliveryType.Bundled) {
                        path = $"{Application.streamingAssetsPath}/{contentInfo.GameName}/{platform}/{bundleName}";
                    } else if (config.DeliveryType == ContentInfo.ContentDeliveryType.ODR || config.DeliveryType == ContentInfo.ContentDeliveryType.PAD) {
#if UNITY_IOS
                        path = $"res://{bundleName}";
#else
                        path = $"{PBODRManager.Instance.GetResourcesPath(config.Tag)}/{contentInfo.GameName}/Android/{bundleName}";
#endif
                    }
                }
            } else if (config.DeliveryType == ContentInfo.ContentDeliveryType.CDN) {
                path = $"{Application.persistentDataPath}/{config.Tag}/{contentInfo.GameName}/{platform}/{bundleName}";
            } else {
                Debug.LogError($"[ContentManager::LoadBundle] Content delivery type not supported: {contentInfo.GetConfig().DeliveryType}");
            }
        }

        bool success = false;
        if (!string.IsNullOrEmpty(path)) {
            Debug.Log($"[ContentManager::LoadBundle] Loading bundle from path: {path}");
            yield return PBAssetBundleManager._Instance.LoadBundleFromAbsolutePath(path, contentInfo.GameName, bundleName, (isSuccess) => {
                success = isSuccess;
                Debug.Log($"[ContentManager::LoadBundle] {bundleName} loaded : {success}");
                callback?.Invoke(success);
            });
        }
    } else {
        Debug.LogError($"[ContentManager::LoadBundle] Content not found: {contentName}");
        callback?.Invoke(false);
    }
}

# ContentInfo Documentation

The `ContentInfo` class represents the information about a content item. It includes details such as the content name, game name, and associated asset bundles. This documentation covers the properties, methods, and related classes within the `ContentDelivery` system.

---

## `ContentInfo` Class

### Properties

- **ContentName**: The name of the content item.
- **GameName**: The name of the game associated with the content item.
- **AssetBundles**: A list of asset bundles associated with this content.

### Methods

- **`GetBundlesForLoadMode(BundleLoadMode loadMode)`**  
  Retrieves the asset bundles associated with the specified load mode.

- **`GetConfig()`**  
  Retrieves the content configuration for this item.

---

## `ContentConfig` Class

The `ContentConfig` class represents the configuration for a content item. It includes settings such as the delivery type and associated tags.

### Properties

- **DeliveryType**: The type of content delivery. Options include:
  - **Bundled**: Content is bundled directly with the application.
  - **ODR**: On-Demand Resources.
  - **PAD**: Play Asset Delivery.
  - **CDN**: Content Delivery Network.

- **Tag**: The tag associated with the content item.

---

## Content Delivery Types

These are the available types of content delivery methods:

- **Bundled**: Content included within the initial application package.
- **ODR (On-Demand Resources)**: Resources that are downloaded as needed.
- **PAD (Play Asset Delivery)**: Assets delivered through Google Play Asset Delivery.
- **CDN (Content Delivery Network)**: Assets are downloaded from a CDN as needed.

---

## Editor Methods

The `ContentManager` class includes editor-specific methods to assist with content management:

- **`OnRefreshButtonClick()`**  
  Refreshes content information by clearing the current data and reloading it from the available assets.

---

## Example Usage

```csharp
// Example of loading asset bundles asynchronously
ContentManager.Instance.LoadBundlesForContent("ExampleContent");
