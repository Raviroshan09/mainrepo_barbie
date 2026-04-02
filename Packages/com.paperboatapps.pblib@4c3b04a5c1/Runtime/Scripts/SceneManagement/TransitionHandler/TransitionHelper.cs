using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace pblib {
	public class TransitionHelper : MonoBehaviour {
		int count = 0;
		private void OnRectTransformDimensionsChange () {
			count++;
			if(TransitionHandler.Instance != null && TransitionHandler.Instance.isTransitingScene) {
				if(count == 3) {
					count = 0;
					//StartCoroutine(TransitionHandler.Instance.TransitScene());
					RectTransform rect = GetComponent<RectTransform>();
				}

			}
			else {
				count = 0;
			}

		}
	}
}

