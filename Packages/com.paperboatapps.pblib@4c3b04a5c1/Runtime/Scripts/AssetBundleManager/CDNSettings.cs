using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace pblib
{
	[CreateAssetMenu(fileName = "CDNSettings", menuName = "New Unity Cloud Settings")]
	public class CDNSettings : ScriptableObject
	{
		[System.Serializable]
		public class BucketInfo
		{
			public string bucketId;
			public string releaseId;
			public string accessToken;
		}

		[System.Serializable]
		public class EnvironmentInfo
		{
			public string environmentId;
			public BucketInfo iOSBucketInfo;
			public BucketInfo androidBucketInfo;
		}

		public string projectId;
		public EnvironmentInfo devEnvironmentInfo;
		public EnvironmentInfo prodEnvironmentInfo;


		public EnvironmentInfo GetEnvironmentInfo() {
			return PBAnalytics.Instance.IsSandbox() ? devEnvironmentInfo : prodEnvironmentInfo;
		}

		public BucketInfo GetBucketInfo () {
			EnvironmentInfo environmentInfo = GetEnvironmentInfo();
#if UNITY_IOS
			BucketInfo bucketInfo = environmentInfo.iOSBucketInfo;
#elif UNITY_ANDROID
			BucketInfo bucketInfo = environmentInfo.androidBucketInfo;
#endif
			return bucketInfo;
		}
		public string GetBaseURL() {
			EnvironmentInfo environmentInfo = GetEnvironmentInfo();
			BucketInfo bucketInfo = GetBucketInfo();
			return $"https://{projectId}.client-api.unity3dusercontent.com/client_api/v1/environments/{environmentInfo.environmentId}/buckets/{bucketInfo.bucketId}/releases/{bucketInfo.releaseId}/entry_by_path/content/?path=";

		}

		/// <summary>
		/// Returns the access token for the current environment and platform
		/// If accessToken is not empty it appends a colon at the beginning to be used in the Authorization header
		/// As unity cloud requires the token to be sent in the format "username:password"
		/// where username is empty and password is the access token
		/// </summary>
		/// <returns>empty or access token</returns>
		public string GetAccessToken() {
			BucketInfo bucketInfo = GetBucketInfo();
			return string.IsNullOrEmpty(bucketInfo.accessToken) ? "" : $":{bucketInfo.accessToken}";
		}
	}
}
