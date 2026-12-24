using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

public class NicknameMenu : MonoBehaviour
{
    public TMP_InputField nicknameInput;

    public GameObject errorText;

    private const string REGISTER_URL =
        "https://pixeltop.ru/api/register_player.php";

    public void StartGame()
    {
        string nickname =
            nicknameInput.text.Trim();

        if (string.IsNullOrEmpty(nickname))
        {
            errorText.SetActive(true);
            return;
        }

        StartCoroutine(
            RegisterPlayer(nickname)
        );
    }

    private IEnumerator RegisterPlayer(
        string nickname
    )
    {
        RegisterRequest requestData =
            new RegisterRequest();

        requestData.nickname =
            nickname;

        string json =
            JsonUtility.ToJson(
                requestData
            );

        UnityWebRequest request =
            new UnityWebRequest(
                REGISTER_URL,
                "POST"
            );

        byte[] body =
            Encoding.UTF8.GetBytes(json);

        request.uploadHandler =
            new UploadHandlerRaw(body);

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
            Debug.LogError(
                request.error
            );

            yield break;
        }

        RegisterResponse response =
            JsonUtility.FromJson<RegisterResponse>(
                request.downloadHandler.text
            );

        if (!response.success)
        {
            Debug.LogError(
                response.error
            );

            yield break;
        }

        PlayerData.PlayerId =
            response.playerId;

        PlayerData.Nickname =
            nickname;

        Debug.Log(
            "Player ID: " +
            response.playerId
        );

        SceneManager.LoadScene(
            "MainMenu"
        );
    }
}