using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using pblib;

namespace pblib {
	[SerializeField]
	public class PlanScreenInfo {
		public enum PlanScreenType {
			Subscription,
			Prepaid
		}
		public enum PlanType {
			Yearly,
			Quarterly,
			Monthly
		}
		[SerializeField] public string planScreenType;
		[SerializeField] public List<string> planList;
		public PlanScreenType GetPlanScreenTypeEnum() {
			if (Enum.TryParse(planScreenType, true, out PlanScreenType result)) {
				return result;
			} else {
				throw new ArgumentException($"Invalid plan screen type: {planScreenType}");
			}
		}

		public PlanType GetPlanTypeEnum(string planType) {
			if (Enum.TryParse(planType, true, out PlanType result)) {
				return result;
			} else {
				throw new ArgumentException($"Invalid plan type: {planType}");
			}
		}
	}
	public class PBPurchaseManager : MonoBehaviour {
		public static PBPurchaseManager Instance;

		public bool enableDiscount = false;
		private PlanScreenInfo planScreenInfo;

		const float timerLimit = 30;
		float timer;

		public PlanScreenInfo PlanScreenInfoConfig {
			get => planScreenInfo;
			set => planScreenInfo = value;
		}

		private bool playPurchaseWallVo = true;
		public bool PlayPurchaseWallVO {
			get => playPurchaseWallVo;
			set => playPurchaseWallVo = value;
		}

		public string CTAButtonText {
			get {
				return purchaseHelper.UpgradeButtonText;
			}
		}

		public bool IsTrialAvailable {
			get => purchaseHelper.IsTrialAvailable;
		}

		public bool IsRecurring {
			get => purchaseHelper.IsRecurring;
		}

		public bool IsEligibleForDiscount {
			get => purchaseHelper.IsEligibleForDiscount;
		}

		public string ManageSubscriptionUrl {
			get => purchaseHelper.ManageSubscriptionUrl;
		}

		public string UpgradeButtonText {
			get => purchaseHelper.UpgradeButtonText;
		}

		public bool IsDiscountedFromStandardPrice {
			get => purchaseHelper.IsDiscountedFromStandardPrice;
		}

		public string SubscriptionStatus {
			get => purchaseHelper.SubscriptionStatus;
		}

		public string StorePageVO
        {
			get
			{
				if (IsTrialAvailable)
				{
					if (IsDiscountedFromStandardPrice) {
						return "Pitch_Try_For_Free_Special_Offer";
					} else {
						return "Pitch_Try_For_Free";
					}
				}
				else if (IsEligibleForDiscount)
				{
					return "Pitch_WinBack_Offer";
				}
				else if(User.Instance.WasMember)
				{
					return "Pitch_Expired_User";
				}
				else
				{
					return "Pitch_UnlockEverything_Tiny_Fee";
				}
			}
        }

		public bool ShowOnlyDeepDiscountedOffering {
			get => purchaseHelper.ShowOnlyDeepDiscountedOffering;
			set => purchaseHelper.ShowOnlyDeepDiscountedOffering = value;
		}

		IAPHelper purchaseHelper;

		public delegate void InitDidComplete();

		InitDidComplete initCompletionCallback;
		public InitDidComplete InitCompletionCallback {
			set {
				initCompletionCallback = value;
			}
		}

		private void Awake() {
			if (Instance == null) {
				Instance = this;
			} else {
				Destroy(this);
			}

			//PBLogger.log($"[IAPRevenueCat::FetchCurrentOffering] installDate : {PBPlayerPrefs.GetString("PBA.InstallationDate")}");
			//DateTime installDate = DateTime.Parse(PBPlayerPrefs.GetString("PBA.InstallationDate"), CultureInfo.InvariantCulture);
			//PBLogger.log($"[IAPRevenueCat::FetchCurrentOffering] installDate :{installDate.ToLocalTime()}");

		}

		/// <summary>
		/// Initialses the Purchase Manager with default
		/// </summary>
		public void Initialise() {
			StartCoroutine(_Initialise());
		}

		public void SetPurchaseReference(ref IAPHelper helper) {
			purchaseHelper = helper;
		}

		IEnumerator _Initialise() {
			// if (PBGameManager.Instance.isPurchaseManagerProduction) {
			// 	purchaseHelper = gameObject.AddComponent<IAPRevenueCat>();
			// } else {
			// 	purchaseHelper = IAPHelper.Create(gameObject.transform);
			// 	purchaseHelper.IsEligibleForDiscount = enableDiscount;

			// 	purchaseHelper.InvokeRepeating("CheckMembership",0,30);
			// }

			yield return purchaseHelper.Initialise();
			if(initCompletionCallback is not null) {
				initCompletionCallback();
			}
		}

		public void CheckMembership() {
			purchaseHelper.CheckMembership();
		}

		#region IAP Product Details.

		public IEnumerator FetchCurrentOffering(Action onComplete) {

			yield return purchaseHelper.FetchCurrentOffering();
			onComplete();
		}

		public PBOffering GetCurrentOffering() {
			return purchaseHelper.GetCurrentOffering();
		}

		public IEnumerator Refresh() {
			yield return purchaseHelper.Refresh();
		}

		public void BuyProduct(PBPackage package, OnPurchaseSuccessCallback _onSuccess, OnPurchaseCancelCallback _onCancelled, OnPurchaseErrorCallback _onError) {
			purchaseHelper.BuyPackage(package, _onSuccess, _onCancelled, _onError);
		}

		public void RestorePurchase(Action onComplete) {
			PBLogger.log("[PBPurchaseManager::RestorePurchase]");
			purchaseHelper.RestorePurchases(() => {
				onComplete();
			});
		}

		public void ManageSubscription() {
			PBLogger.log("[PBPurchaseManager::ManageSubscription]");
			if (purchaseHelper.ManageSubscriptionUrl is not null) {
				DeviceInfo.OpenURL(purchaseHelper.ManageSubscriptionUrl);
			}
		}

		public void ManagePayment() {
			PBLogger.log("[PBPurchaseManager::ManagePayment]");
			DeviceInfo.OpenURL("https://apps.apple.com/account/billing");
		}

		public int GetRemainingDaysToExpire() {
			PBLogger.log("[PBPurchaseManager::RemainingDaysToExpire]");
			return purchaseHelper.RemainingDaysToExpire;
		}

		public void Login(string userId, string email = null, string phoneNumber = null, string userName = null, Action<bool> onLoginResult = null) {
			purchaseHelper.Login(userId, email, phoneNumber, userName, onLoginResult);
		}

		public void Logout(Action<bool> onResult) {
			purchaseHelper.Logout(onResult);
		}

		public void FetchMembership() {
			purchaseHelper.FetchMembership();
		}

		#endregion

		private void OnEnable() {
			PBStore.ShowStoreEvent += ShowPitchScreenListener;
		}

		private void OnDisable() {
			PBStore.ShowStoreEvent -= ShowPitchScreenListener;
		}

		private void ShowPitchScreenListener(bool playVo) {
			playPurchaseWallVo = playVo;
			PBSceneManager.Instance.PushSceneWithTransition(new SceneInfoWrapper(KConstants.kPitchSceneLandscape, false));
		}

		public bool IsSubscriptionCancelled() {
			/*bool cancelled = false;
			purchaseHelper.CheckForCancelledSubscription((cancelledStatus) => {
				cancelled = cancelledStatus;
			});
			return cancelled;*/
			return purchaseHelper.UserCancelledSubscription();
		}

		public bool HasDetectedPaymentIssue() {
			return purchaseHelper.UserDetectedPaymentIssue();
		}

		public string GetAppStoreReceipt() {
			return purchaseHelper.GetAppStoreReceipt();
		}

		public void TrackConversionValue(int value) {
			purchaseHelper.TrackConversionValue(value);
		}

		public void SetRCAttributes(Dictionary<string, string> attributes) 
		{
			purchaseHelper.SetRCAttributes(attributes);
		}
	}
}
