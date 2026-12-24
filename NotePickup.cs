using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class NotePickup : MonoBehaviour
{
    public int noteId = 1;

    private const string URL =
        "http://89.253.220.71/api/get_note.php";

    private void OnTriggerEnter(
        Collider other
    )
    {
        if(other.CompareTag("Player"))
        {
            StartCoroutine(
                LoadNote()
            );
        }
    }

    private IEnumerator LoadNote()
    {
        NoteRequest requestData =
            new NoteRequest();

        requestData.noteId =
            noteId;

        string json =
            JsonUtility.ToJson(
                requestData
            );

        UnityWebRequest request =
            new UnityWebRequest(
                URL,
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

        if(request.result !=
            UnityWebRequest.Result.Success)
        {
            yield break;
        }

        NoteResponse response =
            JsonUtility.FromJson<NoteResponse>(
                request.downloadHandler.text
            );

        if(response.success)
        {
            PlayerData.NotesFound++;

            NoteUIManager.Instance.ShowNote(
                response.title,
                response.content
            );

            Destroy(gameObject);
        }
    }
}