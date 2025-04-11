using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BarbieFashionDesinger
{
    public class Scrapbook : MonoBehaviour
    {
        void Start()
        {
            if (BFDCharacter.Instance != null)
            {
                Destroy(BFDCharacter.Instance.gameObject);
            }
        }
        public void BackToHome()
        {
            SceneManager.LoadScene(BFDConstants.Scene_CharacterSelection);
        }
    }
}
