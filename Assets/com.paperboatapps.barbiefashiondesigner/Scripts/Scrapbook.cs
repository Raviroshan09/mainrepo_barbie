using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BarbieFashionDesinger
{
    public class Scrapbook : MonoBehaviour
    {
        public void BackToHome()
        {
            SceneManager.LoadScene(Constants.Scene_CharacterSelection);
        }
    }
}
