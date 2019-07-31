using UnityEngine;
using UnityEngine.SceneManagement;

public class GB_bootStrap : MonoBehaviour
{

    private void Start()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
