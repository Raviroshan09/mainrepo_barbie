namespace pblib {
	public static class KConstants {
		//Scene list
		public const string kSplashScene = "SplashScene";
		public const string kTransitionScene = "TransitionScene";
		public const string kPitchScenePortrait = "PitchScenePortrait";
		public const string kPitchSceneLandscape = "PitchSceneLandscape";
		public const string kSettingsScene = "SettingsScene";
		public const string kPlanScene = "PlanScene";
		public const string kPlanSceneLandscape = "PlanSceneLandscape";
		public const string kSignInScene = "SignInScene";
		public const string kSignUpScene = "SignUpScene";
		public const string kWelcomeScene = "Welcome";
		public const string kReportAProblem = "ReportAProblem"; // Updated constant

		//public const string kHomeScreen = "DevLayoutBrowser";//"KiddopiaHomeScreen";
		public static string kHomeScreen {
			get {
				return "KiddopiaHomeScreenNew";
			}
		}

		public const string kLaunchCountKey = "PBA.LaunchCount";
		public const string kIntroVideoPlayCount = "PBA.IntroVideoPlayCount";

		#region MerchConstanst key
		//Remote config keys
		public const string kMerchThemeType = "Merch_ThemeType";
		public const string kMerchPopupType = "Merch_PopupType";
		public const string kConfigMerchLaunchCount = "Merch_AfterLaunchCount";
		public const string kConfigMerchDiscountAvailable = "Merch_DiscountAvailable";
		public const string kConfigIsMerchEnabled = "Merch_Enabled";
		public const string kConfigMerchDownloadImageUrl = "Merch_PopUpImageUrl";
		public const string kConfigMerchDownloadImageUrlV2 = "Merch_PopUpImageUrlV2";
		public const string kConfigMerchDownloadImageUrlV3 = "Merch_PopUpImageUrlV3";
		//public const string kShowPopUpWithBothMerch = "Merch_PopUpWithPlushieAndTee";//old firebase config key
		public const string kConfigMerchProduct1RedirectUrl = "Merch_Product_1_StoreUrl";
		public const string kConfigMerchProduct2RedirectUrl = "Merch_Product_2_StoreUrl";
		public const string kConfigMerchProduct3RedirectUrl = "Merch_Product_3_StoreUrl";
		public const string kConfigShowMerchForcefully = "Merch_ShowForcefully";
		public const string kConfigDoShowForcedPopup = "Merch_ShowForcedPopUp";

		public const string kSavedForcedMerch = "SavedForcedMerch";
		public const string kDontShowMerchAgain = "DontShowMerchAgainV3";
		public const string kMerchPopupShown = "MerchPopUpShown";
		public const string kDefautMerchProduct1URL = "https://www.amazon.com/dp/B09MZ5HMCS";
		public const string kDefautMerchProduct2URL = "https://www.amazon.com/dp/B0CS3LRQ6V";
		public const string kDefautMerchProduct3URL = "https://www.amazon.com/Kiddopia-Educational-Preschoolers-Toddlers-Activities/dp/B0D35KP53D?ref_=ast_sto_dp";
		public const string kSavedMerchURL = "SavedMerchURL";
		public const string kMerchImageDownloaded = "MerchImageDownloaded";
		public const string kDefaultMerchImageURL = "https://app-assets.kiddopia.com/merch-upsell/latest/merchPlushAndTee.png";
		#endregion

		#region CrossSellConstanst Keys
		//Remote config keys
		public const string kConfigCrossSellLaunchCount = "CrossSell_AfterLaunchCount";
		public const string kConfigIsCrossSellEnabled = "CrossSell_Enabled";
		public const string kConfigCrossSellDownloadImageUrl = "CrossSell_PopUpImageUrl";
		public const string kConfigCrossSellRedirectUrl = "CrossSell_StoreUrl";
		public const string kConfigCrossSellEnabledForAllMembers = "CrossSell_EnabledForAllMembers";

		public const string kDontShowCrossSellAgain = "DontShowCrossSellAgain";
		public const string kCrossSellPopupShown = "CrossSellPopUpShown";
		public const string kDefaultCrossSellURL = "https://www.amazon.com/dp/B08PFHW3R5";
		public const string kSavedCrossSellURL = "SavedCrossSellURL";
		public const string kCrossSellImageDownloaded = "CrossSellImageDownloaded";
		public const string kDefaultCrossSellImageURL = "https://app-assets.kiddopia.com/cross-sell/skillmaticsV2.png";
		#endregion

		#region Animal Jam Constants
		public const string kConfigAnimalJamLaunchCount = "AnimalJam_AfterLaunchCount";
		public const string kConfigIsAnimalJamEnabled = "AnimalJam_Enabled";
		public const string kConfigAnimalJamDownloadImageUrl = "AnimalJam_PopUpImageUrl";
		public const string kConfigAnimalJamEnabledForAllMembers = "AnimalJam_EnabledForAllMembers";
		public const string kConfigAnimalJamLaunchURL = "AnimalJam_LaunchURL";

		public const string kDontShowAnimalJamAgain = "DontShowAnimalJamAgain";
		public const string kAnimalJamPopupShown = "AnimalJamPopUpShown";
		public const string kAnimalJamLaunchURL = "playwild://start";
		public const string kSavedAnimalJamURL = "SavedAnimalJamURL";
		public const string kAnimalJamImageDownloaded = "AnimalJamImageDownloaded";
		public const string kDefaultAnimalJamImageURL = "https://app-assets.kiddopia.com/animal-jam/animaljamV1.png";
		public const string kAnimalJamProductURL = "https://apps.apple.com/app/apple-store/id1003820457?pt=12447&ct=Kiddopia2024&mt=8";
		public const string kAnimalJamProductID = "1003820457";
		#endregion

		#region CKSeries Constants key
		//Remote config keys
		public const string kConfigIsCKSeriesEnabled = "CKSeries_Enabled";
		public const string kConfigCKSeriesDownloadImageUrl = "CKSeries_PopUpImageUrl";
		public const string kConfigCKSeriesRedirectUrl = "CKSeries_YTUrl";

		public const string kDontShowCKSeriesAgain = "DontShowCKSeriesAgain";
		public const string kCKSeriesPopupShown = "YoutubePopUpShown";
		public const string kDefaultCKSeriesURL = "https://bit.ly/46krupw";
		public const string kPreviousCKSeriesURL = "PreviousCKSeriesURL";
		public const string kSavedCKSeriesURL = "SavedCKSeriesURL";
		public const string kCKSeriesImageDownloaded = "CKSeriesImageDownloaded";
		public const string kDefaultCKSeriesImageURL = "https://app-assets.kiddopia.com/ckseries/ckseriesV2.png";
		public const string kForceShowCKSeriesPopup = "ForceShowCKSeriesPopup";
		#endregion

		#region RemoteConfig Keys
		public const string kStoreLayout = "StoreLayout";
		public const string kSinglePlan = "SinglePlan";
		public const string kMultiPlan = "MultiPlan";
		public const string kShowMonthlyPriceForYearlyPlan = "ShowMonthlyPriceForYearlyPlan";
		public const string kShouldSelectYearlyByDefault = "ShouldSelectYearlyByDefault";
		public const string kDiscountedScreenTitleKey = "DiscountedScreenTitle";
		#endregion

		#region Cross Promo Keys
		public const string kCrossPromoIconClickedEvent = "CrossPromoIconClicked";
		public const string kCrossPromoAppInstalledEvent = "CrossPromoAppInstalled";

		public const string kABCAnimalsLaunchURL = "pba-fta://start";
		public const string kABCAnimalsProductURL = "https://apps.apple.com/us/app/abc-animal-toddler-adventures/id500099457";
		public const string kABCAnimalsProductID = "500099457";
		public const string kJrChefLaunchURL = "pba-jrchef://start";
		public const string kJrChefProductURL = "https://apps.apple.com/us/app/cooking-games-kids-jr-chef/id950594073";
		public const string kJrChefProductID = "950594073";
		public const string kPixieDustLaunchURL = "pba-salon://start";
		public const string kPixieDustProductURL = "https://apps.apple.com/gb/app/makeup-salon-girls-pixie-dust/id1139724918";
		public const string kPixieDustProductID = "1139724918";
		#endregion

		#region Offering id's
		public const string kSingleOfferings = "singleOffering";
		public const string kMultiofferings = "multiOfferings";
		public const string kMonthlyProductId = "kiddopia.monthly";
		public const string kYearlyProductId = "kiddopia.yearly";
		#endregion

		public const string ReturningUser = "kiddopia.ReturningUser";
		public const string NewUser = "kiddopia.NewUser";

		public const string kSubscriptionEndTime = "SubscriptionEndTime";

		public const string kTermsNConditionURL = "https://kiddopia.com/terms-of-use.html";
		public const string kPrivacyPolicyURL = "https://kiddopia.com/privacy-policy-ios.html";
		public const string kPrivacyPolicyAndroidURL = "https://kiddopia.com/privacy-policy.html";
		public const string kPlayStoreURL = "market://details?id=com.paperboatapps.google.kiddopia";
		public const string kAppStoreURL = "https://apps.apple.com/us/app/kiddopia-abc-toddler-games/id1223397201";

		public const string kSettingMusicIsOn = "PBSetting.MusicOn";
		public const string kIsMember = "Kiddopia_isMember";

		public const string kBaseAppName = "kiddopia";
		public const string kBaseBundleName = "kiddopiabase";
		public const string kHomeSceneBundleName = "kiddopia_homescreen";

		public const string kLastReviewLaunchCount = "LastReviewLaunchCount";
		public const string kUserCancelledReview = "UserCancelledReview";
		public const string kUserDidReview = "UserDidReview";
		public const string kInitialLaunchCountForReview = "KiddopiaInitialLaunchCountForReview";
		public const string kLaunchCountAfterCancelledReview = "KiddopiaLaunchCountAfterCancelledReview";
		public const string kReviewPromptEnabled = "KiddopiaReviewPromptEnabled";
		public const string StandardOffering = "StandardOffering";

		public const string UnlockEveythingTableKey = "Home_Unlock_Everything";
		public const string StartFreeTrialTableKey = "Home_Start_Free_Trial";
		public const string RestartSubscriptionTableKey = "Home_Restart_Subscription";

        #region PreDefined String
        public const string standardErrorMsg = "Something went wrong please try again!";
		public const string defaultDiscountedTitle = "Special Discount\njust for you!";
		#endregion PreDefined String

		#region MoreGamesKey
		public const string kMoreAppsButtonClickedEvent = "MoreApps";
		public const string kMoreAppsInstalledEvent = "MoreAppInstalled";
		public const string kMoreAppsIconClickedEvent = "MoreAppsIconClicked";
		public const string kShowParentalGate = "ShowParentalGate";

		#endregion MoreGamesKey

		#region Firebase Properties key and Events
		public const string kPlanScreenShownProperty = "PlanSelectionScreenShown";
		#endregion
	}
}
