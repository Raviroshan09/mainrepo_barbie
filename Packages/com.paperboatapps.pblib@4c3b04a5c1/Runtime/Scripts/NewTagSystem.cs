using UnityEngine;
using System;

namespace pblib {
	public class NewTagSystem : MonoBehaviour {
		const int TAP_COUNT = 3;

		/// <summary>
		/// Returns new key by appending _PlayCount.newtag to the key
		/// </summary>
		/// <param name="key">key associated with new tag</param>
		/// <returns>{key}_PlayCount.newtag</returns>
		public static string GetPlayCountKeyFor(string key) {
			return key + "_PlayCount.newtag";
		}

		/// <summary>
		/// Returns true if tap count of given key is less then {TAP_COUNT}
		/// </summary>
		/// <param name="key"> string key </param>
		/// <returns>true/false</returns>
		public static bool CanShowNewTagForKey(string key) {
			string playCountKey = GetPlayCountKeyFor(key);
			if (PBPlayerPrefs.GetInt(playCountKey, 0) < TAP_COUNT) {
				return true;
			}

			return false;
		}

		public static void IncrementPlayCount(string key) {
			string playCountKey = GetPlayCountKeyFor(key);
			PBPlayerPrefs.SetInt(playCountKey, PBPlayerPrefs.GetInt(playCountKey, 0) + 1);
		}

	}
}
