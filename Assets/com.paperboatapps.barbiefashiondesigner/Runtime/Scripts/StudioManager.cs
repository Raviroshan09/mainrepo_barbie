using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BarbieFashionDesinger
{
    public class StudioManager : MonoBehaviour
    {
        public Image background;

        [Header("Panels")]
        [SerializeField] private GameObject clickPicturePanel;
        [SerializeField] private GameObject addStickerPanel;


        [SerializeField] private Animation flashAnim;

        void Start()
        {
            clickPicturePanel.SetActive(true);
            addStickerPanel.SetActive(false);
        }

        public void BackToEditing()
        {
            SceneManager.LoadScene(BFDConstants.Scene_GamePlayMain);
        }

        public void ChangeBackground()
        {
            background.color = new Color(Random.value, Random.value, Random.value);
        }

        public void ClickPicture()
        {
            StartCoroutine(ClickPictureCoroutine());
        }

        IEnumerator ClickPictureCoroutine()
        {
            flashAnim.Play();
            yield return new WaitForSeconds(.1f);

            clickPicturePanel.SetActive(false);
            addStickerPanel.SetActive(true);
        }

        public void ClickPictureAgain()
        {
            clickPicturePanel.SetActive(true);
            addStickerPanel.SetActive(false);
        }






        //Add Sticker

        public void SavePicture()
        {


            SceneManager.LoadScene(BFDConstants.Scene_ScrapBook);
        }



    }
}
