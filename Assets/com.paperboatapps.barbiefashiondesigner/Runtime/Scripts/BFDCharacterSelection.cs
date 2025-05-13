using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BarbieFashionDesinger
{
    public class BFDCharacterSelection : MonoBehaviour
    {
        public static BFDCharacterSelection Instance { get; private set; }

        //[SerializeField] private CharacterSO[] characterSO;


        private void Awake()
        {
            Application.targetFrameRate = 60;
            if (Instance == null)
            {
                Instance = this;
            }
        }

        public void SelectEthnicity(int index)
        {
            BFDConstants.CURRENT_ETHNICITY = (BFDConstants.Ethnicity)index;
            LoadScene_BodyType();
        }

        public void SelectBodyType(int index)
        {
            BFDConstants.CURRENT_BODY_TYPE = (BFDConstants.BodyType)index;
            LoadScene_GamePlay();
        }


        public void LoadScene_Ethnicity()
        {
            SceneManager.LoadScene(BFDConstants.Scene_Ethnicity);
        }

        void LoadScene_BodyType()
        {
            SceneManager.LoadScene(BFDConstants.Scene_BodyType);
        }

        void LoadScene_GamePlay()
        {
            SceneManager.LoadScene(BFDConstants.Scene_GamePlayMain);
        }

        public void LoadScene_Scrapbook()
        {
            SceneManager.LoadScene(BFDConstants.Scene_ScrapBook);
        }

        public void LoadScene_BackToHome()
        {
            SceneManager.LoadScene(BFDConstants.Scene_Home);
        }
    }
}
