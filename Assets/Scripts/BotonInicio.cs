using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonInicio : MonoBehaviour {
    public void VolverAlMenu() {
        SceneManager.LoadScene("MenuMain");
    }
}