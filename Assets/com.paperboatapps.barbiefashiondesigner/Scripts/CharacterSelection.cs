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

        [SerializeField] private string gameplayScene = "GamePlayMain";

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }

        public void SelectCharacterFn(int index)
        {
            PlayerPrefManager.SetInt(Constants.SELECTED_CHARACTER, index);
            LoadGamePlayScene();
        }

        void LoadGamePlayScene()
        {
            SceneManager.LoadScene(gameplayScene);
        }



    }
}
