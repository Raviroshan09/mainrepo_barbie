using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace pblib
{
	[System.Serializable]
	[CreateAssetMenu(fileName = "CrossPromoConfig", menuName = "Kiddopia/CrossPromoConfig", order = 1)]
	public class CrossPromoConfig : ScriptableObject
	{

		[SerializeField]
		public List<string> appStoreDetails;
		[SerializeField] public List<string> playStoreDetails;
		public string ToJson()
		{
			return JsonUtility.ToJson(this);
		}

		public void UpdateOrderListFromConfig()
		{
			string jsonString = PBAppConfig.Instance.KHomeScreenCrossPromoOrderList();
			if (!string.IsNullOrEmpty(jsonString)) {
				PBLogger.log($" Updating cross promo icon order list to : {jsonString}");
				JsonUtility.FromJsonOverwrite(jsonString, this);
			}
		}
	}
}
