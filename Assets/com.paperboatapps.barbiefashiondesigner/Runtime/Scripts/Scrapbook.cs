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
            if (Character.Instance != null)
            {
                Destroy(Character.Instance.gameObject);
            }
        }
        public void BackToHome()
        {
            SceneManager.LoadScene(Constants.Scene_CharacterSelection);
        }
    }
}
