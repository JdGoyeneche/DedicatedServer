using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuLoader : MonoBehaviour
{
    [SerializeField] private string secondaryMenuName = "MenuSecondary";

    void Start()
    {
        
        if (!SceneManager.GetSceneByName(secondaryMenuName).isLoaded)
        {
            SceneManager.LoadScene(secondaryMenuName, LoadSceneMode.Additive);
        }
    }
}