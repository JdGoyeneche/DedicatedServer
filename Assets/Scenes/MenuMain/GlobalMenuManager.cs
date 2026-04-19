using UnityEngine;
using UnityEngine.SceneManagement;

public class GlobalMenuManager : MonoBehaviour
{
    private bool j1Listo = false;
    private bool j2Listo = false;

    public void SetJ1Listo()
    {
        j1Listo = true;
        Debug.Log("Jugador 1 LISTO");
        CheckBothReady();
    }

    public void SetJ2Listo()
    {
        j2Listo = true;
        Debug.Log("Jugador 2 LISTO");
        CheckBothReady();
    }

    private void CheckBothReady()
    {
        
        if (j1Listo && j2Listo)
        {
            Debug.Log("Ambos confirmados Cargando Main...");
            SceneManager.LoadScene("Main");
        }
    }
}