using NUnit.Framework;
using UnityEngine;

namespace BarbieFashionDesigner.Tests
{
    [TestFixture]
    public class BFDCharacterProviderTests
    {
        private BFDCharacterProvider _provider;

        [SetUp]
        public void SetUp()
        {
            _provider = new BFDCharacterProvider();
        }

        #region Initial State

        [Test]
        public void Character_InitiallyNull()
        {
            Assert.IsNull(_provider.Character);
        }

        #endregion

        #region SetCharacter

        [Test]
        public void SetCharacter_StoresCharacter()
        {
            var mock = new MockCharacter();
            _provider.SetCharacter(mock);
            Assert.AreSame(mock, _provider.Character);
        }

        [Test]
        public void SetCharacter_OverwritesPrevious()
        {
            var first = new MockCharacter();
            var second = new MockCharacter();
            _provider.SetCharacter(first);
            _provider.SetCharacter(second);
            Assert.AreSame(second, _provider.Character);
        }

        [Test]
        public void SetCharacter_Null_ClearsCharacter()
        {
            var mock = new MockCharacter();
            _provider.SetCharacter(mock);
            _provider.SetCharacter(null);
            Assert.IsNull(_provider.Character);
        }

        #endregion

        #region ClearCharacter

        [Test]
        public void ClearCharacter_SetsToNull()
        {
            var mock = new MockCharacter();
            _provider.SetCharacter(mock);
            _provider.ClearCharacter();
            Assert.IsNull(_provider.Character);
        }

        [Test]
        public void ClearCharacter_WhenAlreadyNull_NoError()
        {
            Assert.DoesNotThrow(() => _provider.ClearCharacter());
            Assert.IsNull(_provider.Character);
        }

        #endregion

        #region Interface Contract

        [Test]
        public void IBFDCharacter_HasAllExpectedMembers()
        {
            // Verify the interface has the expected method signatures
            var type = typeof(IBFDCharacter);

            Assert.IsNotNull(type.GetMethod("WearCloths"), "WearCloths method missing");
            Assert.IsNotNull(type.GetMethod("RemoveCloths"), "RemoveCloths method missing");
            Assert.IsNotNull(type.GetMethod("WearPattern"), "WearPattern method missing");
            Assert.IsNotNull(type.GetMethod("RemovePattern"), "RemovePattern method missing");
            Assert.IsNotNull(type.GetMethod("GetItems_PivotPosition"), "GetItems_PivotPosition method missing");
            Assert.IsNotNull(type.GetMethod("GetCharacterBody"), "GetCharacterBody method missing");
            Assert.IsNotNull(type.GetMethod("GetBFDBarbieAnimation"), "GetBFDBarbieAnimation method missing");
            Assert.IsNotNull(type.GetMethod("GetBFDBarbieAppearance"), "GetBFDBarbieAppearance method missing");
            Assert.IsNotNull(type.GetMethod("PauseCharacterAnimation"), "PauseCharacterAnimation method missing");
            Assert.IsNotNull(type.GetMethod("SetNewItemEquippedFalse"), "SetNewItemEquippedFalse method missing");
            Assert.IsNotNull(type.GetMethod("IsNewItemEquipped"), "IsNewItemEquipped method missing");
            Assert.IsNotNull(type.GetProperty("IsLongFrock"), "IsLongFrock property missing");
            Assert.IsNotNull(type.GetMethod("DestroyCharacter"), "DestroyCharacter method missing");
        }

        [Test]
        public void IBFDClothingData_HasAllExpectedMembers()
        {
            var type = typeof(IBFDClothingData);

            Assert.IsNotNull(type.GetMethod("GetLayerOffset"), "GetLayerOffset method missing");
            Assert.IsNotNull(type.GetMethod("GetLayerOffsetRuntimePattern"), "GetLayerOffsetRuntimePattern method missing");
            Assert.IsNotNull(type.GetMethod("GetReferenceDimension"), "GetReferenceDimension method missing");
            Assert.IsNotNull(type.GetMethod("GetTopMaskAndOffset"), "GetTopMaskAndOffset method missing");
            Assert.IsNotNull(type.GetMethod("GetItems"), "GetItems method missing");
        }

        #endregion

        #region Mock Implementation

        /// <summary>
        /// Minimal mock for IBFDCharacter — proves the interface can be implemented
        /// outside of MonoBehaviour, enabling testability.
        /// </summary>
        private class MockCharacter : IBFDCharacter
        {
            public void WearCloths(BFDConstants.CustomizableItemsEnum itemEnum, ScriptableObject itemSO) { }
            public void RemoveCloths(BFDConstants.CustomizableItemsEnum itemEnum) { }
            public void WearPattern(BFDConstants.CustomizableItemsEnum itemEnum, ScriptableObject itemSO) { }
            public void RemovePattern(BFDConstants.CustomizableItemsEnum itemEnum) { }
            public Vector2 GetItems_PivotPosition(BFDConstants.CustomizableItemsEnum itemEnum) => Vector2.zero;
            public BFDCharacterBody GetCharacterBody() => null;
            public BFDBarbieAnimation GetBFDBarbieAnimation() => null;
            public BFDBarbieAppearance GetBFDBarbieAppearance() => null;
            public void PauseCharacterAnimation(bool pause) { }
            public void SetNewItemEquippedFalse() { }
            public bool IsNewItemEquipped(BFDConstants.CustomizableItemsEnum itemEnum) => false;
            public bool IsLongFrock => false;
            public void DestroyCharacter() { }
        }

        #endregion
    }
}
