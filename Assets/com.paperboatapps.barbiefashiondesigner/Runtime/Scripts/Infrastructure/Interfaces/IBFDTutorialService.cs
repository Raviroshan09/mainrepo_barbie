using UnityEngine;

namespace BarbieFashionDesigner
{
    /// <summary>
    /// Abstraction for the tutorial system.
    /// Implemented by BFDTutorialManager. Allows tutorial triggers
    /// to be raised via events without direct singleton access.
    /// </summary>
    public interface IBFDTutorialService
    {
        void ShowTutorial_ClickOnTops();
        void ShowTutorial_ClickOnColorPellet(RectTransform targetUI);
        void ShowTutorial_ClickOnPattern(RectTransform targetUI);
        void ShowTutorial_ChangeBG();
        void ShowTutorial_ClickOnRandomOutfit();
    }
}
