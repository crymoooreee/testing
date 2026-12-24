using UnityEngine;

public class AutoSave : MonoBehaviour
{
    private float timer;

    private void Start()
    {
        PlayerData.PlayTime = 999;
        PlayerData.NotesFound = 7;
        PlayerData.Deaths = 2;
        PlayerData.MonsterEncounters = 12;

        ApiManager.Instance.SaveStats();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 30f) {
            timer = 0f;
            ApiManager.Instance.SaveStats();
        }
    }

    private void OnApplicationQuit(){
        if (ApiManager.Instance != null) {
            ApiManager.Instance.SaveStats();
        }
    }
}
