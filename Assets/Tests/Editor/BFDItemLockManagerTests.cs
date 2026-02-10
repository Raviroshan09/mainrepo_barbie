using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace BarbieFashionDesigner.Tests
{
    [TestFixture]
    public class BFDItemLockManagerTests
    {
        private GameObject _clothBtn;
        private GameObject _randomOutfitBtn;
        private GameObject _stickerBtn;
        private GameObject _changeBGBtn;

        /// <summary>
        /// Creates a button GameObject with the hierarchy expected by BFDItemLockManager:
        /// - Parent: Button + BFDUIButton components
        /// - Child[0]: first child (theme icon for cloth/pattern, lock icon for random/sticker/changeBG)
        /// - Child[1]: second child (lock icon for cloth/pattern)
        /// </summary>
        private GameObject CreateClothButtonHierarchy()
        {
            var parent = new GameObject("ClothButton");
            parent.AddComponent<Button>();
            parent.AddComponent<BFDUIButton>();

            var child0 = new GameObject("ThemeIcon");
            child0.transform.SetParent(parent.transform);

            var child1 = new GameObject("LockIcon");
            child1.transform.SetParent(parent.transform);

            return parent;
        }

        /// <summary>
        /// Creates a button with a single child at index 0 (lock icon).
        /// Used by RandomOutfit, Stickers, and ChangeBG toggle methods.
        /// </summary>
        private GameObject CreateSingleChildButtonHierarchy()
        {
            var parent = new GameObject("Button");
            parent.AddComponent<Button>();
            parent.AddComponent<BFDUIButton>();

            var child0 = new GameObject("LockIcon");
            child0.transform.SetParent(parent.transform);

            return parent;
        }

        [SetUp]
        public void SetUp()
        {
            _clothBtn = CreateClothButtonHierarchy();
            _randomOutfitBtn = CreateSingleChildButtonHierarchy();
            _stickerBtn = CreateSingleChildButtonHierarchy();
            _changeBGBtn = CreateSingleChildButtonHierarchy();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_clothBtn);
            Object.DestroyImmediate(_randomOutfitBtn);
            Object.DestroyImmediate(_stickerBtn);
            Object.DestroyImmediate(_changeBGBtn);
        }

        #region ToggleLock_Cloths Tests

        [Test]
        public void ToggleLock_Cloths_Locked_SetsLockIconActive()
        {
            BFDItemLockManager.ToggleLock_Cloths(_clothBtn, true);
            Assert.IsTrue(_clothBtn.transform.GetChild(1).gameObject.activeSelf);
        }

        [Test]
        public void ToggleLock_Cloths_Locked_SetsButtonNotInteractable()
        {
            BFDItemLockManager.ToggleLock_Cloths(_clothBtn, true);
            Assert.IsFalse(_clothBtn.GetComponent<Button>().interactable);
        }

        [Test]
        public void ToggleLock_Cloths_Locked_SetsShowLockPopup()
        {
            BFDItemLockManager.ToggleLock_Cloths(_clothBtn, true);
            Assert.IsTrue(_clothBtn.GetComponent<BFDUIButton>().showLockPopupOnClick);
        }

        [Test]
        public void ToggleLock_Cloths_Unlocked_SetsLockIconInactive()
        {
            // First lock, then unlock to verify state change
            BFDItemLockManager.ToggleLock_Cloths(_clothBtn, true);
            BFDItemLockManager.ToggleLock_Cloths(_clothBtn, false);
            Assert.IsFalse(_clothBtn.transform.GetChild(1).gameObject.activeSelf);
        }

        [Test]
        public void ToggleLock_Cloths_Unlocked_SetsButtonInteractable()
        {
            BFDItemLockManager.ToggleLock_Cloths(_clothBtn, false);
            Assert.IsTrue(_clothBtn.GetComponent<Button>().interactable);
        }

        [Test]
        public void ToggleLock_Cloths_Unlocked_ClearsShowLockPopup()
        {
            BFDItemLockManager.ToggleLock_Cloths(_clothBtn, true);
            BFDItemLockManager.ToggleLock_Cloths(_clothBtn, false);
            Assert.IsFalse(_clothBtn.GetComponent<BFDUIButton>().showLockPopupOnClick);
        }

        #endregion

        #region ToggleLock_Patterns Tests

        [Test]
        public void ToggleLock_Patterns_Locked_BehavesLikeCloths()
        {
            var patternBtn = CreateClothButtonHierarchy();
            BFDItemLockManager.ToggleLock_Patterns(patternBtn, true);

            Assert.IsTrue(patternBtn.transform.GetChild(1).gameObject.activeSelf, "Lock icon should be active");
            Assert.IsFalse(patternBtn.GetComponent<Button>().interactable, "Button should not be interactable");
            Assert.IsTrue(patternBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be true");

            Object.DestroyImmediate(patternBtn);
        }

        [Test]
        public void ToggleLock_Patterns_Unlocked_BehavesLikeCloths()
        {
            var patternBtn = CreateClothButtonHierarchy();
            BFDItemLockManager.ToggleLock_Patterns(patternBtn, true);
            BFDItemLockManager.ToggleLock_Patterns(patternBtn, false);

            Assert.IsFalse(patternBtn.transform.GetChild(1).gameObject.activeSelf, "Lock icon should be inactive");
            Assert.IsTrue(patternBtn.GetComponent<Button>().interactable, "Button should be interactable");
            Assert.IsFalse(patternBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be false");

            Object.DestroyImmediate(patternBtn);
        }

        #endregion

        #region ToggleLock_RandomOutfit Tests

        [Test]
        public void ToggleLock_RandomOutfit_Locked_SetsCanAnimateFalse()
        {
            BFDItemLockManager.ToggleLock_RandomOutfit(_randomOutfitBtn, true);

            Assert.IsTrue(_randomOutfitBtn.transform.GetChild(0).gameObject.activeSelf, "Lock icon should be active");
            Assert.IsFalse(_randomOutfitBtn.GetComponent<Button>().interactable, "Button should not be interactable");
            Assert.IsTrue(_randomOutfitBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be true");
        }

        [Test]
        public void ToggleLock_RandomOutfit_Unlocked_SetsCanAnimateTrue()
        {
            BFDItemLockManager.ToggleLock_RandomOutfit(_randomOutfitBtn, true);
            BFDItemLockManager.ToggleLock_RandomOutfit(_randomOutfitBtn, false);

            Assert.IsFalse(_randomOutfitBtn.transform.GetChild(0).gameObject.activeSelf, "Lock icon should be inactive");
            Assert.IsTrue(_randomOutfitBtn.GetComponent<Button>().interactable, "Button should be interactable");
            Assert.IsFalse(_randomOutfitBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be false");
        }

        #endregion

        #region ToggleLock_RandomOutfit_Category Tests

        [Test]
        public void ToggleLock_RandomOutfit_Category_Locked_SetsCanPlayClickSoundFalse()
        {
            var catBtn = CreateSingleChildButtonHierarchy();
            BFDItemLockManager.ToggleLock_RandomOutfit_Category(catBtn, true);

            Assert.IsTrue(catBtn.transform.GetChild(0).gameObject.activeSelf, "Lock icon should be active");
            Assert.IsFalse(catBtn.GetComponent<Button>().interactable, "Button should not be interactable");
            Assert.IsTrue(catBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be true");

            Object.DestroyImmediate(catBtn);
        }

        [Test]
        public void ToggleLock_RandomOutfit_Category_Unlocked_SetsCanPlayClickSoundTrue()
        {
            var catBtn = CreateSingleChildButtonHierarchy();
            BFDItemLockManager.ToggleLock_RandomOutfit_Category(catBtn, true);
            BFDItemLockManager.ToggleLock_RandomOutfit_Category(catBtn, false);

            Assert.IsFalse(catBtn.transform.GetChild(0).gameObject.activeSelf, "Lock icon should be inactive");
            Assert.IsTrue(catBtn.GetComponent<Button>().interactable, "Button should be interactable");
            Assert.IsFalse(catBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be false");

            Object.DestroyImmediate(catBtn);
        }

        #endregion

        #region ToggleLock_Stickers Tests

        [Test]
        public void ToggleLock_Stickers_Locked_SetsCorrectState()
        {
            BFDItemLockManager.ToggleLock_Stickers(_stickerBtn, true);

            Assert.IsTrue(_stickerBtn.transform.GetChild(0).gameObject.activeSelf, "Lock icon should be active");
            Assert.IsFalse(_stickerBtn.GetComponent<Button>().interactable, "Button should not be interactable");
            Assert.IsTrue(_stickerBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be true");
        }

        [Test]
        public void ToggleLock_Stickers_Unlocked_SetsCorrectState()
        {
            BFDItemLockManager.ToggleLock_Stickers(_stickerBtn, true);
            BFDItemLockManager.ToggleLock_Stickers(_stickerBtn, false);

            Assert.IsFalse(_stickerBtn.transform.GetChild(0).gameObject.activeSelf, "Lock icon should be inactive");
            Assert.IsTrue(_stickerBtn.GetComponent<Button>().interactable, "Button should be interactable");
            Assert.IsFalse(_stickerBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be false");
        }

        #endregion

        #region ToggleLock_ChangeBG Tests

        [Test]
        public void ToggleLock_ChangeBG_Locked_SetsCorrectState()
        {
            BFDItemLockManager.ToggleLock_ChangeBG(_changeBGBtn, true);

            Assert.IsTrue(_changeBGBtn.transform.GetChild(0).gameObject.activeSelf, "Lock icon should be active");
            Assert.IsFalse(_changeBGBtn.GetComponent<Button>().interactable, "Button should not be interactable");
            Assert.IsTrue(_changeBGBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be true");
        }

        [Test]
        public void ToggleLock_ChangeBG_Unlocked_SetsCorrectState()
        {
            BFDItemLockManager.ToggleLock_ChangeBG(_changeBGBtn, true);
            BFDItemLockManager.ToggleLock_ChangeBG(_changeBGBtn, false);

            Assert.IsFalse(_changeBGBtn.transform.GetChild(0).gameObject.activeSelf, "Lock icon should be inactive");
            Assert.IsTrue(_changeBGBtn.GetComponent<Button>().interactable, "Button should be interactable");
            Assert.IsFalse(_changeBGBtn.GetComponent<BFDUIButton>().showLockPopupOnClick, "showLockPopupOnClick should be false");
        }

        #endregion
    }
}
