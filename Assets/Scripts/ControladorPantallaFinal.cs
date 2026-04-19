using UnityEngine;
using UnityEngine.UI;

public class ControladorPantallaFinal : MonoBehaviour
{
    public GameObject imagenAlien;
    public GameObject imagenHumano;

    void Start()
    {
        imagenAlien.SetActive(false);
        imagenHumano.SetActive(false);

        if (GameManager.ganadorTipo == "Alien")
        {
            imagenAlien.SetActive(true);
        }
        else if (GameManager.ganadorTipo == "Humano")
        {
            imagenHumano.SetActive(true);
        }
    }
}