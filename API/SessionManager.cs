using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class SessionManager : MonoBehaviour
{
    private const string SESSION_URL =
        "https://pixeltop.ru/api/create_session.php";

    private void Start()
    {
        StartCoroutine(CreateSession());
    }

    private IEnumerator CreateSession()
    {
        Debug.Log("PlayerId = " + PlayerData.PlayerId);

        SessionRequest requestData =
            new SessionRequest();

        requestData.playerId =
            PlayerData.PlayerId;

        requestData.difficulty =
            PlayerData.Difficulty;

        string json =
            JsonUtility.ToJson(requestData);

        UnityWebRequest request =
            new UnityWebRequest(
                SESSION_URL,
                "POST"
            );

        request.uploadHandler =
            new UploadHandlerRaw(
                Encoding.UTF8.GetBytes(json)
            );

        request.downloadHandler =
            new DownloadHandlerBuffer();

        request.SetRequestHeader(
            "Content-Type",
            "application/json"
        );

        yield return request.SendWebRequest();

        if (request.result !=
            UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            yield break;
        }

        SessionResponse response =
            JsonUtility.FromJson<SessionResponse>(
                request.downloadHandler.text
            );

        PlayerData.SessionId =
            response.sessionId;

        Debug.Log(
            "Session ID: " +
            response.sessionId
        );
    }
}