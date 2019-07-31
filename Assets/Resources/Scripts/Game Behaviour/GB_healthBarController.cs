using UnityEngine;
using UnityEngine.UI;

public class GB_healthBarController : MonoBehaviour
{

    public GOD_SpaceObject spaceObect;
    private Slider slider;

    private void Start()
    {
        slider = gameObject.GetComponent<Slider>();
        slider.maxValue = spaceObect.HP;
        slider.value = spaceObect.HP;
    }

    private void Update()
    {
        slider.value = spaceObect.HP;
    }
}