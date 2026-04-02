using System.Runtime.CompilerServices;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace pblib {

	public delegate void OnPurchaseSuccessCallback();
	public delegate void OnPurchaseErrorCallback(string msg);
	public delegate void OnPurchaseCancelCallback();

	public struct SignInMembership {
		public bool isSignedIn;
		public bool isMember;
		public bool wasMember;
		public long subscriptionEndTime;
	}

	public struct PBPackage {
		public int numOfTrialDays;
		public string offeringId;
		public string packageId;
		public string productType;
		public string productId;
		public string planType;
		public string currency;

		public float standardPrice;
		public string standardPriceString;

		public float price;
		public string priceString;

		public string effectiveMonthlyPrice;
		public int effectiveDiscount;

		public bool isRecurring;
		public bool isTrialAvailable;

		public float winbackPrice;
		public string winbackPriceString;
		public string effectiveWinbackMonthlyPrice;
		public int winbackDiscount;
		public string winbackDiscountId;

		public void SetDiscount(float _discountedPrice, string _discountedPriceString, string _discountId) {
			winbackPrice = _discountedPrice;
			winbackPriceString = winbackPrice.FormatCurrency(currency);
			effectiveWinbackMonthlyPrice = (winbackPrice / 12.0f).FormatCurrency(currency);
			winbackDiscountId = _discountId;
			PBLogger.log($"[IAPRevenueCat::Package] SetDiscount : winbackDiscountId : {winbackDiscountId}");
		}

		public override string ToString() {
			return $"[IAPRevenueCat::PBPackage] offeringId : {offeringId} packageId : {packageId} productType : {productType} productID : {productId} planType : {planType} currency : {currency} standardPrice : {standardPrice} standardPriceString : {standardPriceString} price : {price} priceString : {priceString} effectiveMonthlyPrice : {effectiveMonthlyPrice} effectiveDiscount : {effectiveDiscount} isRecurring : {isRecurring} isTrialAvailable : {isTrialAvailable} winbackPrice : {winbackPrice} winbackPriceString : {winbackPriceString} effectiveWinbackMonthlyPrice : {effectiveWinbackMonthlyPrice} winbackDiscount : {winbackDiscount} winbackDiscountId : {winbackDiscountId}";
		}
	}

	public class PBOffering {
		public List<PBPackage> packages = new List<PBPackage>();
		public PBPackage? monthly;
		public PBPackage? threeMonths;
		public PBPackage? yearly;
		public bool isRecurring;
		public bool isTrialAvailable;
		public bool isDiscountedFromStandardPrice;
		public bool isWinbackOffer;
		/// <summary>
		/// Returns the number of days for the trial period. If 0, then no trial period is available.
		/// </summary>
		public int numOfTrialDays;

		public void AddMonthlyPackage(PBPackage pkg) {
			monthly = pkg;
			packages.Add(monthly.Value);
		}

		public void AddYearlyPackage(PBPackage pkg) {
			yearly = pkg;
			packages.Add(yearly.Value);
		}

		public void AddThreeMonthsPackage(PBPackage pkg) {
			threeMonths = pkg;
			packages.Add(threeMonths.Value);
		}
	}

	public class IAPHelper : MonoBehaviour {
		const int monthlyTime = 60;
		const int yearlyTime = 300;
		GameObject purchasePopUp;
		protected Dictionary<string, PBOffering> offeringList;
		public bool subscriptionCancelled;
		public bool hasPaymentIssue;
		public bool isDiscountedOfferingEnabled;
		protected bool showOnlyDeepDiscountedOffering = false; // Changed to protected

		public bool ShowOnlyDeepDiscountedOffering {
			get => showOnlyDeepDiscountedOffering;
			set => showOnlyDeepDiscountedOffering = value;
		}

		public bool IsRecurring {
			get {
				PBOffering offering = GetCurrentOffering();
				if (offering is not null) {
					return offering.isRecurring;
				}
				return true;
			}
		}

		public bool IsTrialAvailable {
			get {
				PBOffering offering = GetCurrentOffering();
				if (offering is not null) {
					return offering.isTrialAvailable;
				} else if (User.Instance.WasMember)
					return false;
				return true;
			}
		}

		public int GetNumDaysOfTrial {
			get {
				PBOffering offering = GetCurrentOffering();
				if(offering is not null) {
					return offering.numOfTrialDays;
				}
				return 0;
			}
		}

		protected string upgradeButtonText = "";
		public string UpgradeButtonText {
			get {
				upgradeButtonText = KConstants.UnlockEveythingTableKey;
				if (PBPurchaseManager.Instance.IsRecurring && PBPurchaseManager.Instance.IsTrialAvailable) {
					upgradeButtonText = KConstants.StartFreeTrialTableKey;
				}
				return upgradeButtonText;
			}
		}

		string _manageSubscriptionUrl = null;
		public string ManageSubscriptionUrl {
			get {
				return _manageSubscriptionUrl;
			}
			set {
				_manageSubscriptionUrl = value;
			}
		}

		int _remainingDaysToExpire = 0;
		public int RemainingDaysToExpire {
			get {
				return _remainingDaysToExpire;
			}
			set {
				_remainingDaysToExpire = value;
			}
		}

		protected string _subscriptionStatus = null;
		public string SubscriptionStatus {
			get {
				return _subscriptionStatus;
			}
		}

		protected bool isEligibleForDiscount = false;
		public bool IsEligibleForDiscount {
			get => isEligibleForDiscount;
			set {
				isEligibleForDiscount = value;
			}
		}

		public bool IsDiscountedFromStandardPrice {
			get {
				PBOffering offering = GetCurrentOffering();
				if (offering is not null) {
					return offering.isDiscountedFromStandardPrice;
				}
				return false;
			}
		}

		protected PBOffering _currentOffering;

		public SignInMembership signInMembershipDetails;

		public static IAPHelper Create(Transform parent) {
			GameObject obj = new GameObject();
			obj.transform.parent = parent;
			obj.name = "IAPHelper";
			return obj.AddComponent<IAPHelper>();
		}

		public IAPHelper() {
			offeringList = new Dictionary<string, PBOffering>();
		}

		protected virtual IEnumerator Start() {
			//set dummy Monthly and yearly Price
			// offeringList.Add(KConstants.kSingleOfferings,
			// 	new Offering {
			// 		packages = new List<Package>
			// 		{
			// 			new Package { offeringId = "SingleOffering", packageId = "kiddopia.yearly", productType = "nonrenewing", price = 499.0f, currency = "₹", priceString = "499", effectiveMonthlyPrice = "42", yearlySavings = "" }
			// 		},
			// 		isRecurring = false,
			// 	});
			// ;

			// offeringList.Add(KConstants.kMultiofferings,
			// 	new Offering {
			// 		packages = new List<Package>
			// 		{
			// 			new Package { offeringId = "MultiOffering", packageId = "kiddopia.monthly", productType = "nonrenewing", price = 7.99f, currency = "USD", priceString = "$7.99", effectiveMonthlyPrice = "$7.99", yearlySavings = "" },
			// 			new Package { offeringId = "MultiOffering", packageId = "kiddopia.yearly", productType = "nonrenewing", price = 64.99f, currency = "USD", priceString = "$64.99", effectiveMonthlyPrice = "$5.4", yearlySavings = "" }
			// 		},
			// 		isRecurring = true
			// 	});

			offeringList.Add("StandardSubscriptionWithTrial",
				new PBOffering {
					packages = new List<PBPackage>
					{
			 			new PBPackage { offeringId = "StandardSubscriptionWithTrial", packageId = "kiddopia.monthly", productType = "nonrenewing", productId = "", planType = "MonthlyType", price = 7.99f, currency = "USD", priceString = "$7.99", standardPrice = 7.99f,  effectiveMonthlyPrice = "$7.99"},
						new PBPackage { offeringId = "StandardSubscriptionWithTrial", packageId = "kiddopia.quarterly", productType = "nonrenewing", productId = "", planType = "QuarterlyType", price = 23.97f, currency = "USD", priceString = "$23.97",standardPrice = 23.97f, effectiveMonthlyPrice = "$7.99", effectiveDiscount = 32},
			 			new PBPackage { offeringId = "StandardSubscriptionWithTrial", packageId = "kiddopia.yearly", productType = "nonrenewing", productId = "", planType = "YearlyType", price = 69.99f, currency = "USD", priceString = "$64.99", effectiveMonthlyPrice = "$5.4", effectiveDiscount = 32}
					},
					isRecurring = true,
					isTrialAvailable = true
				});
			offeringList.Add("StandardSubscriptionWithoutTrial",
				new PBOffering {
					packages = new List<PBPackage>
					{
			 						new PBPackage { offeringId = "StandardSubscriptionWithTrial", packageId = "kiddopia.monthly", productType = "nonrenewing", productId = "", planType = "MonthlyType", price = 7.99f, currency = "USD", priceString = "$7.99", standardPrice = 7.99f,  effectiveMonthlyPrice = "$7.99"},
			 						new PBPackage { offeringId = "StandardSubscriptionWithTrial", packageId = "kiddopia.yearly", productType = "nonrenewing", productId = "", planType = "YearlyType", price = 69.99f, currency = "USD", priceString = "$64.99", effectiveMonthlyPrice = "$5.4", effectiveDiscount = 32}
					},
					isRecurring = true,
					isTrialAvailable = false
				});
			offeringList.Add("DiscountedSubscriptionWithTrial",
				new PBOffering {
					packages = new List<PBPackage>
					{
			 			new PBPackage { offeringId = "DiscountedSubscriptionWithTrial", packageId = "kiddopia.monthly", productType = "nonrenewing", price = 4.99f, priceString = "$4.99", standardPrice = 7.99f, standardPriceString = "$7.99", currency = "USD", effectiveMonthlyPrice = "$4.99", effectiveDiscount = 38},
						new PBPackage { offeringId = "StandardSubscriptionWithTrial", packageId = "kiddopia.quarterly", productType = "nonrenewing", price = 14.97f, currency = "USD", priceString = "$14.97",standardPrice = 23.97f, effectiveMonthlyPrice = "$4.99", effectiveDiscount = 38},
			 			new PBPackage { offeringId = "DiscountedSubscriptionWithTrial", packageId = "kiddopia.yearly", productType = "nonrenewing", price =49.99f, priceString = "$49.99", standardPrice = 79.99f, standardPriceString = "$79.99", currency = "USD", effectiveMonthlyPrice = "$4.16", effectiveDiscount = 48}
					},
					isRecurring = true,
					isDiscountedFromStandardPrice = true,
					isTrialAvailable = true
				});
			offeringList.Add("DiscountedSubscriptionWithoutTrial",
				new PBOffering {
					packages = new List<PBPackage>
					{
			 			new PBPackage { offeringId = "DiscountedSubscriptionWithoutTrial", packageId = "kiddopia.monthly", productType = "nonrenewing", price = 4.99f, priceString = "$4.99", standardPrice = 7.99f, standardPriceString = "$7.99", currency = "USD", effectiveMonthlyPrice = "$4.99", effectiveDiscount = 38},
			 			new PBPackage { offeringId = "DiscountedSubscriptionWithoutTrial", packageId = "kiddopia.yearly", productType = "nonrenewing", price =49.99f, priceString = "$49.99", standardPrice = 79.99f, standardPriceString = "$79.99", currency = "USD", effectiveMonthlyPrice = "$4.16", effectiveDiscount = 48},
						new PBPackage { offeringId = "DiscountedSubscriptionWithoutTrial", packageId = "kiddopia.quarterly", productType = "nonrenewing", price =49.99f, priceString = "$49.99", standardPrice = 79.99f, standardPriceString = "$79.99", currency = "USD", effectiveMonthlyPrice = "$4.16", effectiveDiscount = 48}

					},
					isRecurring = true,
					isDiscountedFromStandardPrice = true,
					isTrialAvailable = false
				});
			offeringList.Add("StandardNonRenewingSubscription",
				new PBOffering {
					packages = new List<PBPackage>
					{
						new PBPackage { offeringId = "StandardNonRenewingSubscription", packageId = "kiddopia.monthly", productType = "nonrenewing", price = 7.99f, currency = "USD", priceString = "$7.99", standardPrice = 7.99f,  effectiveMonthlyPrice = "$7.99"},
			 			new PBPackage { offeringId = "StandardNonRenewingSubscription", packageId = "kiddopia.1year", productType = "nonrenewing", price = 64.99f, currency = "USD", priceString = "$64.99", effectiveMonthlyPrice = "$5.4"},
						new PBPackage { offeringId = "StandardNonRenewingSubscription", packageId = "kiddopia.quarterly", productType = "nonrenewing", price = 64.99f, currency = "USD", priceString = "$64.99", effectiveMonthlyPrice = "$5.4"}

					},
					isRecurring = false
				});

			offeringList.Add("WinbackRenewingSubscription",
				new PBOffering {
					packages = new List<PBPackage>
					{
			 			new PBPackage { offeringId = "WinbackRenewingSubscription", packageId = "kiddopia.monthly", productType = "nonrenewing", price = 4.99f, priceString = "$4.99", standardPrice = 7.99f, standardPriceString = "$4.99", currency = "USD", effectiveMonthlyPrice = "$4.99", winbackDiscount = 38},
			 			new PBPackage { offeringId = "WinbackRenewingSubscription", packageId = "kiddopia.yearly", productType = "nonrenewing", price = 49.99f, priceString = "$49.99", standardPrice = 89.99f, standardPriceString = "$89.99", currency = "USD", effectiveMonthlyPrice = "$4.16", winbackDiscount = 48},
						new PBPackage { offeringId = "WinbackRenewingSubscription", packageId = "kiddopia.quarterly", productType = "nonrenewing", price = 49.99f, priceString = "$49.99", standardPrice = 89.99f, standardPriceString = "$89.99", currency = "USD", effectiveMonthlyPrice = "$4.16", winbackDiscount = 48}

					},
					isRecurring = true,
					isWinbackOffer = true,
					isTrialAvailable = false,
					isDiscountedFromStandardPrice = false,
				});
			// Loop to set monthly and yearly package for easier access
			foreach (PBOffering offering in offeringList.Values) {
				foreach (PBPackage package in offering.packages) {
					if (package.packageId.Contains("month", StringComparison.InvariantCultureIgnoreCase)) {
						offering.monthly = package;
					} else if (package.packageId.Contains("year", StringComparison.InvariantCultureIgnoreCase)) {
						offering.yearly = package;
					} else if (package.packageId.Contains("quarterly", StringComparison.InvariantCultureIgnoreCase)) {
						offering.threeMonths = package;
					}
				}
			}

			signInMembershipDetails.isMember = false;
			signInMembershipDetails.wasMember = false;
			signInMembershipDetails.subscriptionEndTime = 0;


			CheckMembership();

			yield return 0;
		}

		public virtual IEnumerator Initialise() {
			Debug.Log("[IAPHelper::Initialise] Start");
			yield return new WaitForSeconds(1);
			Debug.Log("[IAPHelper::Initialise] Done");
		}

		public virtual void CheckMembership() {
			//Dev Overides
			//isEligibleForDiscount = true;//To show 'WinBack' purchase screen
			PBPlayerPrefs.SetString(KConstants.kStoreLayout, KConstants.kMultiPlan);
			PBPlayerPrefs.SetBool("ShouldOfferOnlyYearlyPlan", false);
			//--------------

			string endTime = PlayerPrefs.GetString(KConstants.kSubscriptionEndTime, "0");
			long subcriptionExpirationTime = long.Parse(endTime);

			if(subcriptionExpirationTime != 0) {
				User.Instance.WasMember = true;
			}
			if ((subcriptionExpirationTime != 0 && subcriptionExpirationTime > DateTime.Now.Ticks) ||
				(signInMembershipDetails.isMember && signInMembershipDetails.subscriptionEndTime != 0 && signInMembershipDetails.subscriptionEndTime > DateTime.Now.Ticks)) {
				User.Instance.IsMember = true;
				Debug.Log("User Details updated.");
			} else {
				User.Instance.IsMember = false;
			}
		}

		public virtual bool UserCancelledSubscription() {
			return subscriptionCancelled;
		}

		public virtual bool UserDetectedPaymentIssue() {
			return hasPaymentIssue;
		}

		public virtual void CheckForCancelledSubscription(Action<bool> onResult) {
			onResult(true);
		}

		public virtual IEnumerator FetchCurrentOffering() {
			yield return null;
		}
		public virtual PBOffering GetCurrentOffering() {
			if (offeringList.Count <= 0)
				return null;

			if (showOnlyDeepDiscountedOffering) {
				return offeringList["DeepDiscountedSubscriptionWithTrial"];
			}

			if (isDiscountedOfferingEnabled) {
				if (User.Instance.WasMember) {
					_currentOffering = offeringList["DiscountedSubscriptionWithoutTrial"];
					return offeringList["DiscountedSubscriptionWithoutTrial"];
				} else {
					_currentOffering = offeringList["DiscountedSubscriptionWithTrial"];
					return offeringList["DiscountedSubscriptionWithTrial"];
				}

			}

			if (IsEligibleForDiscount) {
				return offeringList["WinbackRenewingSubscription"];
			}

			//string offeringId = PBAppConfig.Instance.StringValueForKeyWithDefault(KConstants.StandardOffering, "StandardNonRenewingSubscription");
			//string offeringId = PBAppConfig.Instance.StringValueForKeyWithDefault(KConstants.StandardOffering, "StandardSubscriptionWithTrial");
			//if (offeringList.ContainsKey(offeringId))
			//	return offeringList[offeringId];

			if (PBPlayerPrefs.GetString(KConstants.kStoreLayout) == KConstants.kMultiPlan) {
				if (User.Instance.WasMember) {
					if (offeringList.ContainsKey("StandardSubscriptionWithoutTrial"))
						return offeringList["StandardSubscriptionWithoutTrial"];
				} else {
					if (offeringList.ContainsKey("StandardSubscriptionWithTrial"))
						return offeringList["StandardSubscriptionWithTrial"];
				}
			} else {
				if (offeringList.ContainsKey("StandardNonRenewingSubscription"))
					return offeringList["StandardNonRenewingSubscription"];
			}
			return null;
		}

		public virtual IEnumerator GetCurrentOffering(Action<PBOffering> onResult) {
			onResult(GetCurrentOffering());
			yield return 0;
		}


		public virtual void BuyPackage(PBPackage package, OnPurchaseSuccessCallback _onSuccess, OnPurchaseCancelCallback _onCancelled, OnPurchaseErrorCallback _onError) {
			purchasePopUp = (GameObject)Instantiate(Resources.Load("Sandbox/PurchaseHandler/PurchaserOverlay"));

			purchasePopUp.GetComponent<SandboxPurchaser>().UpdatePopup(package.priceString, package.offeringId, () => {
				purchasePopUp.GetComponent<SandboxPurchaser>().buttonText.text = "";
				purchasePopUp.GetComponent<SandboxPurchaser>().loader.gameObject.SetActive(true);
				StartCoroutine(PurchaseOperation(package, _onSuccess, _onCancelled, _onError));
			}, () => {
				_onError("An error occured. Please try again");
			});
		}

		IEnumerator PurchaseOperation(PBPackage package, OnPurchaseSuccessCallback _onSuccess, OnPurchaseCancelCallback _onCancelled, OnPurchaseErrorCallback _onError) {
			yield return new WaitForSeconds(3);

			Destroy(purchasePopUp);

			DateTime subscriptionEndTime = DateTime.Now;
			if (package.packageId == KConstants.kMonthlyProductId) {
				int planTime = package.productType == "renewing" ? monthlyTime * 5 : monthlyTime;
				subscriptionEndTime = subscriptionEndTime.AddSeconds(planTime);

			} else {
				int planTime = package.productType == "renewing" ? yearlyTime * 5 : yearlyTime;
				subscriptionEndTime = subscriptionEndTime.AddSeconds(planTime);
			}

			PlayerPrefs.SetString(KConstants.kSubscriptionEndTime, (subscriptionEndTime.Ticks.ToString()));
			PlayerPrefs.SetInt(KConstants.ReturningUser, 1);
			PlayerPrefs.Save();
			User.Instance.IsMember = true;
			User.Instance.WasMember = true;
			_onSuccess();
		}

		public virtual void Login(string userId, string email, string phoneNumber, string userName, Action<bool> onLoginResult) {
			onLoginResult(true);
		}

		public virtual void Logout(Action<bool> onResult) {
			User.Instance.Logout();
			onResult(true);
		}

		public void FetchMembership() {
			DateTime subscriptionEndTime = DateTime.Now;


			int planTime = monthlyTime * 4;
			signInMembershipDetails.subscriptionEndTime = subscriptionEndTime.AddSeconds(planTime).Ticks;
			signInMembershipDetails.isMember = true;
			signInMembershipDetails.wasMember = true;

			User.Instance.IsMember = true;
		}

		public virtual void RestorePurchases(Action onComplete) {
			onComplete();
		}

		public virtual string GetAppStoreReceipt() {
			return "";
		}

		public virtual IEnumerator Refresh() {
			yield return 0;
		}

		public virtual void TrackConversionValue(int value) {

		}

		public virtual void SetRCAttributes(Dictionary<string, string> attributes)
		{
			
		}
	}
}

