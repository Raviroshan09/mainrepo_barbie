using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace pblib {
    public class DeviceBackButtonEvent : MonoBehaviour {

        [Serializable]
        /// <summary>
        /// Function definition for a button back event.
        /// </summary>
        public class BackButtonEvent : UnityEvent { }

        // Event delegates triggered on device back button click.
        [FormerlySerializedAs("onBack")]
        [SerializeField]
        private BackButtonEvent m_OnBack = new BackButtonEvent();

        public BackButtonEvent onBack {
            get { return m_OnBack; }
            set { m_OnBack = value; }
        }

        private void OnEnable() {
#if UNITY_ANDROID
            PBLogger.log("DeviceBackButtonEvent::OnEnable : " + gameObject.name);
            DeviceBackButtonHandler.Instance.Push(this);
#endif
		}
		private void OnDisable() {
#if UNITY_ANDROID
            PBLogger.log("DeviceBackButtonEvent::OnDisable : " + gameObject.name);
			DeviceBackButtonHandler.Instance.Pop();
#endif
		}

        public void OnBackButtonPressed() {
            m_OnBack.Invoke();
		}
	}
}
