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

        public void SelectCharacterFn(int index)
        {
            BFDConstants.CURRENT_CHARACTER = index;
            LoadGamePlayScene();
        }

        void LoadGamePlayScene()
        {
            SceneManager.LoadScene(BFDConstants.Scene_GamePlayMain);
        }

        public void OpenScrapbook()
        {
            SceneManager.LoadScene(BFDConstants.Scene_ScrapBook);
        }

        public void BackToHome()
        {
            SceneManager.LoadScene(BFDConstants.Scene_Home);
        }

    }
}
