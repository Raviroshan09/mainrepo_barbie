using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
namespace BarbieFashionDesigner
{
    public class CharacterAnimatorSequence : MonoBehaviour
    {

        [System.Serializable]
        public class CharacterData
        {
            public string characterName;
            public GameObject character;
            public Animator animator;
        }

        public List<CharacterData> characters;

        public TextMeshProUGUI animationNameText;
        public TextMeshProUGUI characterNameText;
        public TextMeshProUGUI ethnicityText;

        private int currentCharacterIndex = 0;
        private int currentAnimationIndex = 0;
        private List<string> currentAnimations = new List<string>();
        public int ethnicityIndex = 0;

        public BFDConstants.Ethnicity[] ethnicities;
        public string[] characterEthnicity;

        void Start()
        {
#if UNITY_EDITOR
            Application.targetFrameRate = 60;
#endif
            UpdateCharacter(0);

            Invoke(nameof(PlayCurrentAnimation), .1f);
        }

        public void PlayCurrentAnimation()
        {
            var animator = GetCurrentAnimator();
            string stateName = currentAnimations[currentAnimationIndex];

            // Play the animation from the beginning (force restart)
            animator.Play(stateName, 0, 0f);
            animator.Update(0f); // Ensure the animation updates immediately

            UpdateAnimationText();
        }

        public void PlayNextAnimation()
        {
            currentAnimationIndex = (currentAnimationIndex + 1) % currentAnimations.Count;
            PlayCurrentAnimation();
        }

        public void PlayPreviousAnimation()
        {
            currentAnimationIndex = (currentAnimationIndex - 1 + currentAnimations.Count) % currentAnimations.Count;
            PlayCurrentAnimation();
        }

        public void SwitchCharacter()
        {
            Vector3 pos = characters[currentCharacterIndex].character.transform.position;
            pos.x = 40;
            characters[currentCharacterIndex].character.transform.position = pos;

            currentCharacterIndex = (currentCharacterIndex + 1) % characters.Count;

            UpdateCharacter(currentCharacterIndex);
        }

        private void UpdateCharacter(int index)
        {
            Vector3 pos = characters[index].character.transform.position;
            pos.x = 0;
            characters[index].character.transform.position = pos;

            // Get list of animation clips from the Animator Controller
            Animator animator = characters[index].animator;
            RuntimeAnimatorController controller = animator.runtimeAnimatorController;

            currentAnimations.Clear();
            foreach (var clip in controller.animationClips)
            {
                if (!currentAnimations.Contains(clip.name)) // Avoid duplicates
                    currentAnimations.Add(clip.name);
            }

            currentAnimationIndex = 0;

            // Update character name text
            if (characterNameText != null)
            {
                characterNameText.text = "Body:" + characters[index].characterName;
            }

            PlayCurrentAnimation();
        }

        private Animator GetCurrentAnimator()
        {
            return characters[currentCharacterIndex].animator;
        }

        private void UpdateAnimationText()
        {
            string name = currentAnimations[currentAnimationIndex];
            if (animationNameText) animationNameText.text = $"{name} ({currentAnimationIndex + 1}/{currentAnimations.Count})";
        }

        public void ChangeEthnicity()
        {
            ethnicityIndex++;
            if (ethnicityIndex >= ethnicities.Length)
                ethnicityIndex = 0;

            ethnicityText.text = characterEthnicity[ethnicityIndex];

            for (int i = 0; i < characters.Count; i++)
            {
                characters[i].character.GetComponent<BFDBarbieAppearance>().SwitchEthnicity(ethnicities[ethnicityIndex]);
            }
        }
    }
}