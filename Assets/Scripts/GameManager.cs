using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private ApiClient api;
    [SerializeField] private List<PlayerController> players = new List<PlayerController>();
    public string gameId;

    public float timeLeft = 60f;
    public Text timerText;
    public Text resultText;

    public int chaserId = 0;
    private bool gameEnded = false;

    public static string ganadorTipo = "";

    public void Start()
    {
        api.OnDataReceived += OnDataReceived;
        if (timerText != null) timerText.text = "Cargando...";
    }

    public void RegisterPlayer(PlayerController newPlayer)
    {
        if (!players.Contains(newPlayer))
        {
            players.Add(newPlayer);
            Debug.Log("Jugador registrado. Total: " + players.Count);

            if (players.Count == 2)
            {
                AssignRandomRole();
            }
        }
    }

    void AssignRandomRole()
    {
        chaserId = Random.Range(0, 2);
        Debug.Log("JUEGO INICIADO. El perseguidor es: " + chaserId);

        foreach (PlayerController p in players)
        {
            bool esElPerseguidor = (p.GetPlayerId() == chaserId);
            p.ConfigurarRol(esElPerseguidor);
        }

        if (resultText != null)
        {
            string rolMensaje = (chaserId == 0) ? "J1 Persigue" : "J2 Persigue";
            resultText.text = "A JUGAR " + rolMensaje;
            Invoke("ClearResultText", 3f);
        }
    }

    void ClearResultText()
    {
        if (!gameEnded) resultText.text = "";
    }

    void Update()
    {
        if (players.Count < 2 || gameEnded) return;

        timeLeft -= Time.deltaTime;
        timerText.text = "Tiempo: " + Mathf.Ceil(timeLeft);

        if (timeLeft <= 0)
        {
            ganadorTipo = "Humano";
            EndGame("Escapaste");
        }
    }

    public void OnDataReceived(int playerId, ServerData data)
    {
        if (playerId < players.Count)
        {
            Vector3 position = new Vector3(data.posX, data.posY, data.posZ);
            players[playerId].MovePlayer(position);
        }
    }

    public void CheckCollision(int playerA, int playerB)
    {
        if (gameEnded) return;
        if ((playerA == chaserId || playerB == chaserId) && playerA != playerB)
        {
            ganadorTipo = "Alien";
            EndGame("Lo Atrapaste");
        }
    }

    void EndGame(string message)
    {
        gameEnded = true;
        if (resultText != null) resultText.text = message;
        Debug.Log(message);
        timeLeft = 0;

        Invoke("CambiarAEscenaFinal", 2f);
    }

    void CambiarAEscenaFinal()
    {
        SceneManager.LoadScene("GameOver");
    }

    public int GetPlayerCount() => players.Count;
    public bool IsGameEnded() => gameEnded;
}