using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private string secondarySceneName = "Secondary";

    void Start()
    {
        if (!SceneManager.GetSceneByName(secondarySceneName).isLoaded)
        {
            SceneManager.LoadScene(
                secondarySceneName,
                LoadSceneMode.Additive
            );
        }
    }
}