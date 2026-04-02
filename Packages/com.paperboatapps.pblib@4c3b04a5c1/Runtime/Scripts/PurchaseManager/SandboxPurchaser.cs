using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using DG.Tweening;

namespace pblib {
	public class SandboxPurchaser : MonoBehaviour
	{
		public Transform popup;
		public TextMeshProUGUI priceText;
		public TextMeshProUGUI productText;
		public Button subscribeButton;
		public Button closeButton;
		public TextMeshProUGUI buttonText;
		public Image loader;

		private void Start()
		{
			popup.DOMoveY(0, 0.2f);
			loader.rectTransform.DOLocalRotate(new Vector3(0, 0, -360), 5, RotateMode.FastBeyond360).SetLoops(-1, LoopType.Restart).SetEase(Ease.Linear);
		}
		public void UpdatePopup(string price, string productDetail, UnityAction subButtonEvent, UnityAction closeButtonEvent)
		{
			priceText.text = "Price: " + price;
			productText.text = "Product: " + productDetail;
			subscribeButton.onClick.AddListener(subButtonEvent);
			closeButton.onClick.AddListener(closeButtonEvent);
		}

		public void ClosePopup()
		{
			Destroy(gameObject);
		}

	}
}
