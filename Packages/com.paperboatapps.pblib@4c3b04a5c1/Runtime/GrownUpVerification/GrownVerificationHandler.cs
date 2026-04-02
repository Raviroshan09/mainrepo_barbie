using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using DG.Tweening;
using pblib;

namespace pblib
{
    public delegate void OnVerificationSuccessCallBack();

    public class GrownVerificationHandler : MonoBehaviour
    {
        int currentIndex;
        bool keysAllowed;
        [SerializeField]
        Canvas grownUpCanvas;

        public Transform panelParent;
        public List<TextMeshProUGUI> inputFieldList;
        public GameObject inputFieldParent;
        public GameObject keypadParent;
        public Animator successAnimation;

		[Header("Audio")]
		public AudioSource keypadSfx;
		public AudioSource correctSfx;
		public AudioSource wrongSfx;
		public AudioSource slideDownSfx;

        OnVerificationSuccessCallBack _onSuccessCallback;
        OnVerificationSuccessCallBack _onDeclineCallback;

        bool enableBackButton = true;

        public static void Create(GameObject verificationGameObject, OnVerificationSuccessCallBack callback, OnVerificationSuccessCallBack onDeclineCallback = null)
        {
            GrownVerificationHandler obj = Instantiate(verificationGameObject).GetComponent<GrownVerificationHandler>();
            obj._onSuccessCallback = callback;
            obj._onDeclineCallback = onDeclineCallback;
        }

        /// <summary>
		/// Call this function to invoke it in stand alone games.
		/// </summary>
		/// <param name="callback"></param>
        public static void Create(OnVerificationSuccessCallBack callback, OnVerificationSuccessCallBack onDeclineCallback = null) {
            string path = $"Packages/com.paperboatapps.pblib/Runtime/GrownUpVerification/{(Screen.height < Screen.width ? "GrownUpVerificationLandscape.prefab": "GrownUpVerificationPortrait.prefab")}";
            
            GameObject verificationGameObject = PBAssetBundleManager._Instance.LoadAsset<GameObject>(KConstants.kBaseAppName, KConstants.kBaseBundleName, path);
            GrownVerificationHandler obj = Instantiate(verificationGameObject).GetComponent<GrownVerificationHandler>();
            obj._onSuccessCallback = callback;
            obj._onDeclineCallback = onDeclineCallback;
        }
        
        private void Start()
        {
            //grownUpCanvas.worldCamera = Camera.main;
            currentIndex = -1;
            keysAllowed = true;
            successAnimation.gameObject.SetActive(false);

            panelParent.DOLocalMoveY(0, 0.2f);
        }

        public void OnKeyPressed(string key)
        {
			keypadSfx.Play();
            if (!keysAllowed || currentIndex >= 3)
                return;

            if(key == "kBackSpace")
            {
                if(currentIndex >= 0)
                {
                    keysAllowed = false;
                    inputFieldList[currentIndex].text = "";
                    currentIndex--;
                }

                keysAllowed = true;
                return;
            }
            else
            {
                keysAllowed = false;

                currentIndex++;
                inputFieldList[currentIndex].text = key;
            }


            if(currentIndex == 3)
            {
                bool allCorrect = false;

                int thousands = int.Parse(inputFieldList[0].text) * 1000;
                int hundreds = int.Parse(inputFieldList[1].text) * 100;
                int tens = int.Parse(inputFieldList[2].text) * 10;
                int ones = int.Parse(inputFieldList[3].text);

                int answeredYear = thousands + hundreds + tens + ones;

                allCorrect = isAgeValid(answeredYear);


                if (allCorrect)
                {
                    keysAllowed = false;
                    enableBackButton = false;
                    // switch to next scene
                    Invoke("OnEntryComplete", 0.1f);
                }
                else
                {
                    keysAllowed = false;
					wrongSfx.Play();
                    inputFieldParent.transform.DOShakePosition(0.5f, new Vector3(10,0,0), 15, 0, false, false).OnComplete(() =>
                         {
                             foreach (TextMeshProUGUI current in inputFieldList)
                             {
                                 current.text = "";
                             }
                             currentIndex = -1;
                             keysAllowed = true;
                         });
                }
                return;
            }
            else
            {
                keysAllowed = true;
            }
            Debug.Log("key pressed: " + key);
        }

        public void OnSuccessfulEntry()
        {
            _onSuccessCallback();
        }

        private void OnEntryComplete()
        {
            inputFieldParent.SetActive(false);
            keypadParent.SetActive(false);
            successAnimation.gameObject.SetActive(true);
            float waitTime = successAnimation.runtimeAnimatorController.animationClips[0].length + 0.3f;
            Invoke("OnCloseButtonPressed", waitTime);
            Invoke("OnSuccessfulEntry", waitTime);
			correctSfx.Play();
        }


        private bool isAgeValid(int answeredYear)
        {
            DateTime dateTime = DateTime.Now;
            int currentYear = dateTime.Year;
            int maxValid = currentYear - 13;
            int minValid = currentYear - 100;

            if (answeredYear > minValid && answeredYear < maxValid)
            {
                return true;
            }
            return false;
        }

        public void OnCloseButtonPressed()
        {
			if (_onDeclineCallback != null) {
                _onDeclineCallback();
			}
			slideDownSfx.Play();
            //Add a slide out animation.
            PBLogger.log("GrownupVerificationHandler::OnClosePressed");
            panelParent.DOLocalMoveY(-panelParent.GetComponent<RectTransform>().rect.size.y, 0.2f).OnComplete(()=>
            {
                Destroy(gameObject);
            });

        }

        public void OnBackButtonPressed() {
			if (enableBackButton) {
                OnCloseButtonPressed();
			}
		}
    }
}
