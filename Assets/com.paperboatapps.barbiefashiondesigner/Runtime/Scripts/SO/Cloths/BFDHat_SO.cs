using UnityEngine;

namespace BarbieFashionDesigner
{
    [CreateAssetMenu(fileName = "Hat", menuName = "Barbie Fashion Designer/Clothing/Hat")]
    public class BFDHat_SO : BFDWearableBaseSO
    {
        [SerializeField] private Sprite hatSprite;
        [SerializeField] private Sprite hatSprite_back;

        [Space]
        public bool hide_African_HairBun = false;


        public Sprite Get_HatSprite()
        {
            return hatSprite;
        }
        public Sprite Get_HatSprite_Back()
        {
            return hatSprite_back;
        }
    }
}
