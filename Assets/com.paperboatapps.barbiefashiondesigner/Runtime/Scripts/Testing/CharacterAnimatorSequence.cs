using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
namespace BarbieFashionDesinger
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

        private int currentCharacterIndex = 0;
        private int currentAnimationIndex = 0;
        private List<string> currentAnimations = new List<string>();

        void Start()
        {
            UpdateCharacter(0);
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
            characters[currentCharacterIndex].character.SetActive(false);

            currentCharacterIndex = (currentCharacterIndex + 1) % characters.Count;

            UpdateCharacter(currentCharacterIndex);
        }

        private void UpdateCharacter(int index)
        {
            characters[index].character.SetActive(true);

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
                characterNameText.text = characters[index].characterName;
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

    }
}