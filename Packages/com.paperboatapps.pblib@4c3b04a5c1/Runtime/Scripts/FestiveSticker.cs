using pblib;
using UnityEngine;

public class FestiveSticker : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if (ThemeManager.GetCurrentTheme() != ThemeManager.kChristmasTheme)
        {
            Destroy(this.gameObject);
        }
    }
}
