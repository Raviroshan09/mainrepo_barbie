using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BarbieFashionDesinger
{
    public class CharacterSelection : MonoBehaviour
    {
        public static CharacterSelection Instance { get; private set; }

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
            Constants.CURRENT_CHARACTER = index;
            LoadGamePlayScene();
        }

        void LoadGamePlayScene()
        {
            SceneManager.LoadScene(Constants.Scene_GamePlayMain);
        }

        public void OpenScrapbook()
        {
            SceneManager.LoadScene(Constants.Scene_ScrapBook);
        }



    }
}
