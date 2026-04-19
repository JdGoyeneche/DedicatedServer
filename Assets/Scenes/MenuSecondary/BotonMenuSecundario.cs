using UnityEngine;

public class BotonMenuSecundario : MonoBehaviour
{
    public void ConfirmarListo()
    {
        
        GlobalMenuManager manager = Object.FindFirstObjectByType<GlobalMenuManager>();

        if (manager != null)
        {
            manager.SetJ2Listo();
            Debug.Log("J2 avisó al Manager Global");
            gameObject.SetActive(false); 
        }
        else
        {
            Debug.LogError("No se encontró el GlobalMenuManager");
        }
    }
}