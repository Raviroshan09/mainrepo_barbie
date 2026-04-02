using UnityEngine;

namespace pblib {
	public delegate void OnMembershipStatusChanged ();
	public class User {
		private static string kIsMember = "Kiddopia_isMember";
		private static string kWasMember = "Kiddopia_wasMember";
		private static string kUserAge = "Kiddopia_UserAge";

		protected static User instance;
		public bool isDebugMemberFromSettings = false;

		public enum AgeGroup {
			Unknown,
            Two_or_under,
            Three,
            Four,
            Five,
			Six,
            Seven_and_above
        };

		private AgeGroup age = AgeGroup.Unknown;
		public AgeGroup Age {
			get {
				age = (AgeGroup)PBPlayerPrefs.GetInt(kUserAge,(int)AgeGroup.Unknown);
				return age;
			}
			set {
				PBPlayerPrefs.SetInt(kUserAge,(int)value);
				age = value;
			}
		}

		public static User Instance {
			get {
				if(instance is null) {
					instance = new User();
				}
				return instance;
			}
		}

		protected User () {
			isMember = PBPlayerPrefs.GetBool(kIsMember, false);
			wasMember = PBPlayerPrefs.GetBool(kWasMember, false);
#if KIDDOPIA
			PBAnalytics.Instance.SetUserProperty("isMember", isMember ? "true" : "false");
			PBAnalytics.Instance.SetUserProperty("age", Age.ToReadableString());
			PBLogger.log($"[User::init] Age : {Age.ToReadableString()}");
			PBLogger.log($"[User::init] isMember : {isMember}");
#endif
		}

		protected bool isMember;
		public virtual bool IsMember {
			get { return isMember; }
			set {
				if (isDebugMemberFromSettings)
					return;

				Debug.Log($"[User::IsMember] old value {isMember} new value {value}");
				if(isMember != value) {
					Debug.Log($"[User::IsMember] update value to {value}");
					isMember = value;
					PBPlayerPrefs.SetBool(kIsMember, isMember);
					membershipStatusChanged?.Invoke();
					PBLogger.log($"[User::IsMember] Update membership status to {isMember}");
#if KIDDOPIA
					PBAnalytics.Instance.SetUserProperty("isMember", isMember ? "true" : "false");
#endif
				}
			}
		}

		protected bool wasMember = false;
		public bool WasMember {
			get => wasMember;
			set {
				wasMember = value;
				PBPlayerPrefs.SetBool(kWasMember, wasMember);
				PBLogger.log($"[User::WasMember] : {isMember}");
#if KIDDOPIA
				PBAnalytics.Instance.SetUserProperty("wasMember", wasMember ? "true" : "false");
#endif
			}
		}

		private string userId;
		public string UserId {
			get { return userId; }
			set { userId = value; }
		}

		private bool isSignedIn;
		public bool IsSignedIn {
			get { return isSignedIn; }
			set { isSignedIn = value; }
		}

		private string name;
		public string Name {
			get => name;
		}

		string email;
		public string Email {
			get => email;
		}

		string phoneNumber;
		public string PhoneNumber {
			get => phoneNumber;
		}

		public OnMembershipStatusChanged membershipStatusChanged;

		public virtual void Login (string userId, string name, string email, string phoneNumber) {
			this.userId = userId;
			this.name = name;
			this.email = email;
			this.phoneNumber = phoneNumber;
			isSignedIn = true;

#if KIDDOPIA
			PBAnalytics.Instance.SetUserId(userId);
			PBAnalytics.Instance.SetUserEmail(email);
			PBAnalytics.Instance.SetUserName(name);
			PBAnalytics.Instance.SetPhoneNumber(phoneNumber);
#endif
		}

		public void Logout () {
			userId = name = email = phoneNumber = null;
			isSignedIn = false;
		}
	}

	public static class AgeSelectionExtension
	{
		public static string ToReadableString(this User.AgeGroup age)
		{
			switch(age)
			{
				case User.AgeGroup.Unknown:
					return "Unknown";
				case User.AgeGroup.Two_or_under:
					return "2 or under";
				case User.AgeGroup.Three:
					return "3";
				case User.AgeGroup.Four:
					return "4";
				case User.AgeGroup.Five:
					return "5";
				case User.AgeGroup.Six:
					return "6";
				case User.AgeGroup.Seven_and_above:
					return "7 & above";
				default:
					return "Unknown";
			}
		}
	}
}
