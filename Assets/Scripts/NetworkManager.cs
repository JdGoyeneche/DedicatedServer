using UnityEngine;
using System.Collections;

public class NetworkManager : MonoBehaviour
{
    public ApiClient apiClient;

    public string gameId = "1";
    public string playerId = "0";

    public Transform player;

    public float interval = 0.2f;

    void Start()
    {
        StartCoroutine(SendLoop());
        StartCoroutine(GetLoop());
    }

    IEnumerator SendLoop()
    {
        while (true)
        {
            ServerData data = new ServerData();
            data.posX = player.position.x;
            data.posY = player.position.y;
            data.posZ = player.position.z;

            yield return apiClient.PostPlayerData(gameId, playerId, data);
            yield return new WaitForSeconds(interval);
        }
    }

    IEnumerator GetLoop()
    {
        while (true)
        {
            string otherPlayerId = playerId == "0" ? "1" : "0";
yield return apiClient.GetPlayerData(gameId, otherPlayerId);
            yield return new WaitForSeconds(interval);
        }
    }
}