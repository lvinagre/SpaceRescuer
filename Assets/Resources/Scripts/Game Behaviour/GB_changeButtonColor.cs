using UnityEngine;
using UnityEngine.UI;

public class GB_changeButtonColor : MonoBehaviour
{

    public Color activeColor, deactiveColor;
    private Button myButton;

    private void Start()
    {
        myButton = gameObject.GetComponent<Button>();
    }

    public void ActiveColor()
    {
        ColorBlock newColorBlock = myButton.colors;
        newColorBlock.normalColor = activeColor;
        myButton.colors = newColorBlock;
    }

    public void DeactiveColor()
    {
        ColorBlock newColorBlock = myButton.colors;
        newColorBlock.normalColor = deactiveColor;
        myButton.colors = newColorBlock;
    }
}
