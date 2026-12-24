using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public TMP_Text nicknameText;
    public TMP_Text playTimeText;
    public TMP_Text notesText;
    public TMP_Text deathsText;

    public GameObject statisticsPanel;

    private void Start()
    {
        nicknameText.text = PlayerData.Nickname;

        statisticsPanel.SetActive(false);
    }

    public void Play()
    {
        SceneManager.LoadScene("Main");
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void OpenStatistics()
    {
        nicknameText.text = PlayerData.Nickname;

        playTimeText.text =
            System.TimeSpan.FromSeconds(PlayerData.PlayTime)
            .ToString(@"hh\:mm\:ss");

        notesText.text = PlayerData.NotesFound.ToString();

        deathsText.text = PlayerData.Deaths.ToString();

        statisticsPanel.SetActive(true);
    }

    public void CloseStatistics()
    {
        statisticsPanel.SetActive(false);
    }
}