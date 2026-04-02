using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace pblib
{
	public static class AppConfigExtension
	{
		public static bool CanShowFreeSticker(this PBAppConfig appConfig)
		{
#if UNITY_EDITOR
			return true;
#else
			return appConfig.BoolValueForKeyWithDefault("ShowFreeStickerOverIconsV2", true);
#endif
		}
		public static ulong NumDaysFromInstallForAds(this PBAppConfig appConfig)
		{
			return (ulong)appConfig.IntValueForKeyWithDefault("Ads_NumDaysFromAppInstall", 1);
		}

		public static ulong NumLaunchCountForAds(this PBAppConfig appConfig)
		{
			return (ulong)appConfig.IntValueForKeyWithDefault("Ads_LaunchCount", 1);
		}

		public static bool IsAdsEnabled(this PBAppConfig appConfig) {
#if UNITY_EDITOR
			return false;
#endif
			ulong NumSecondsInADay = (ulong)(PBAnalytics.Instance.IsSandbox() ? 30 : 60 * 60 * 24);
			ulong numDaysSinceInstall = PBAnalytics.Instance.GetNumSecondsSinceInstall() / NumSecondsInADay;
			if (appConfig.BoolValueForKeyWithDefault("Ads_Enabled", false) &&
				numDaysSinceInstall >= appConfig.NumDaysFromInstallForAds() &&
				PBAnalytics.Instance.GetLaunchCount() >= appConfig.NumLaunchCountForAds()) {
				return true;
			}
			return false;
		}

		public static bool lockAllGames(this PBAppConfig appConfig)
		{
#if UNITY_EDITOR
			return false;
#else
			PBLogger.log($"[PBAppConfig::lockAllGames] : " + appConfig.BoolValueForKeyWithDefault("NoFreeStuff", false));
			return appConfig.BoolValueForKeyWithDefault("NoFreeStuff", false);
#endif

		}

		public static bool DebugPanelEnabled(this PBAppConfig appConfig)
		{
#if UNITY_EDITOR
			return true;
#else
			return appConfig.BoolValueForKeyWithDefault("DebugPanelEnabled", false);
#endif
		}

		public static bool IsVideoInfoPopupEnabled(this PBAppConfig appConfig)
		{
#if UNITY_EDITOR
		return true;
#else
		return appConfig.BoolValueForKeyWithDefault("VideoInfoPopupEnabled", false);
#endif
		}

/// <summary>
/// It will always return true from v8.12.1 as we are removing the old home screen.
/// </summary>
/// <param name="appConfig"></param>
/// <returns></returns>
		public static bool IsNewKiddopiaHomeScreenEnabled(this PBAppConfig appConfig) {
#if UNITY_EDITOR
			return true;
#else
			return appConfig.BoolValueForKeyWithDefault("Kiddopia_NewHomeScreen_Enabled", true);
#endif
		}

		public static ulong NumDaysFromInstallForCrossPromo(this PBAppConfig appConfig) {
			return (ulong)appConfig.IntValueForKeyWithDefault("CrossPromo_NumDaysFromAppInstall", 15);
		}

		public static ulong NumLaunchCountForCrossPromo(this PBAppConfig appConfig) {
			return (ulong)appConfig.IntValueForKeyWithDefault("CrossPromo_LaunchCount", 10);
		}

		public static string KHomeScreenCrossPromoOrderList(this PBAppConfig appConfig)
		{
#if UNITY_EDITOR
			return "{\"appStoreDetails\":[\"jrchef\",\"pixiedust\",\"stylecity\",\"alex\",\"jrchef2\",\"coloringpad\",\"abcanimals\",\"buzzle\",\"ktown\"]}";
#else
			return appConfig.StringValueForKeyWithDefault("CrossPromo_OrderList", "");
#endif
		}

		public static bool IsCrossPromoEnabled(this PBAppConfig appConfig)
		{
#if UNITY_EDITOR
			return true;
#else
			if(DeviceInfo.IsAmazonAppStore()) return false;
			ulong NumSecondsInADay = (ulong)(PBAnalytics.Instance.IsSandbox() ? 30 : 60 * 60 * 24);
			ulong numDaysSinceInstall = PBAnalytics.Instance.GetNumSecondsSinceInstall() / NumSecondsInADay;
			if (appConfig.BoolValueForKeyWithDefault("CrossPromo_Enabled", false) &&
				numDaysSinceInstall >= appConfig.NumDaysFromInstallForCrossPromo() &&
				PBAnalytics.Instance.GetLaunchCount() >= appConfig.NumLaunchCountForCrossPromo()) {
				return true;
			}
			return false;
#endif
		}

		public static bool IsCrossPromoCyclingEnabled(this PBAppConfig appConfig)
		{
#if UNITY_EDITOR
			return true;
#else
			return appConfig.BoolValueForKeyWithDefault("CrossPromo_Cycling_Enabled", false);
#endif
		}

		public static bool IsLittleAngelEnabled(this PBAppConfig appConfig) {
#if UNITY_EDITOR
			return true;
#else
			return appConfig.BoolValueForKeyWithDefault("LittleAngel_Enabled", false);
#endif
		}

		public static bool IsAppUpdateEnabled(this PBAppConfig appConfig) {
#if UNITY_EDITOR
			return true;
#else
			return appConfig.BoolValueForKeyWithDefault("AppUpdate_Enabled", false);
#endif
		}

		public static string AppUpdateImageURL(this PBAppConfig appConfig) {
			return appConfig.StringValueForKeyWithDefault("AppUpdate_ImageURL", "https://storage.googleapis.com/kiddopia-asset-bundles/app-updates/kiddopia/littleangels_9_1_1.png");
		}

		public static string AppUpdateInfo(this PBAppConfig appConfig) {
			return appConfig.StringValueForKeyWithDefault("AppUpdate_Info", "{\n \"version\":\"9_1_1\",\n  \"image\": \"https://storage.googleapis.com/kiddopia-asset-bundles/app-updates/kiddopia/littleangels_9_1_1.png\",\n  \"audio\": \"https://storage.googleapis.com/kiddopia-asset-bundles/app-updates/kiddopia/littleangels_9_1_1.mp3\"\n}");
		}

		public static int AppUpdateImagePopupAppearCount(this PBAppConfig appConfig) {
			return appConfig.IntValueForKeyWithDefault("AppUpdate_AppearCount", 3);
		}

		public static bool MandatorySignUpEnabled(this PBAppConfig appConfig) {
#if UNITY_EDITOR
			return true;
#else
			return appConfig.BoolValueForKeyWithDefault("MandatorySignUp_Enabled", false);
#endif
		}
	}
}

