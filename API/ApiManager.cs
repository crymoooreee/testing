using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiManager : MonoBehaviour
{
    public static ApiManager Instance;

    private const string API_URL = "http://89.253.220.71/api/save_stats.php";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveStats()
    {
        StartCoroutine(SendStats());
    }

    private IEnumerator SendStats()
    {
        SaveRequest requestData = new SaveRequest
        {
            playerId = PlayerData.PlayerId,
            playTime = Mathf.RoundToInt(PlayerData.PlayTime),
            notesFound = PlayerData.NotesFound,
            deaths = PlayerData.Deaths,
            monsterEncounters = PlayerData.MonsterEncounters
        };

        string json = JsonUtility.ToJson(requestData);

        UnityWebRequest request =
            new UnityWebRequest(API_URL, "POST");

        byte[] body = Encoding.UTF8.GetBytes(json);

        request.uploadHandler =
            new UploadHandlerRaw(body);

        request.downloadHandler =
            new DownloadHandlerBuffer();

        request.SetRequestHeader(
            "Content-Type",
            "application/json"
        );

        yield return request.SendWebRequest();

        Debug.Log("Request Result: " + request.result);

        if (request.result ==
            UnityWebRequest.Result.Success)
        {
            Debug.Log(
                "Saved: " +
                request.downloadHandler.text
            );
        }
        else
        {
            Debug.LogError(
                "Save failed: " +
                request.error
            );
        }
    }
}