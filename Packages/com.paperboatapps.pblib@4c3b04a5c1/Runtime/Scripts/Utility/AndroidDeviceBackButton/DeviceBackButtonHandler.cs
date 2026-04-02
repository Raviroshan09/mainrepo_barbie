using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace pblib {
    public class DeviceBackButtonHandler : MonoBehaviour {
        public delegate void DeviceBackButtonPressed();
        Stack<DeviceBackButtonEvent> backButtonPressedList = new Stack<DeviceBackButtonEvent>();
        static DeviceBackButtonHandler instance;
        public static DeviceBackButtonHandler Instance {
            get=>instance;
		}

        void Awake() {
            if(instance == null) {
                instance = this;
			}
        }

        // Update is called once per frame
        void Update() {
			if (Input.GetKeyUp(KeyCode.Escape)) {
                Debug.Log("Device Back button invoked");
                if(backButtonPressedList.Count != 0) {
					try {
                        backButtonPressedList.Peek().OnBackButtonPressed();
                    } catch (Exception e) {
                        PBLogger.log("DeviceBackButtonHandler::BackButtonPressed" + e.ToString());
					}
                }
            }
        }

		public void Reset() {
            backButtonPressedList.Clear();
		}

        public void Pop() {
            if(backButtonPressedList.Count != 0) {
                backButtonPressedList.Pop();
            }
        }

        public void Push(DeviceBackButtonEvent backEventComponet) {
            backButtonPressedList.Push(backEventComponet);
		}
	}
}
