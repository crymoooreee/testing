using TMPro;
using UnityEngine;

public class NoteUIManager : MonoBehaviour
{
    public static NoteUIManager Instance;

    public GameObject panel;

    public TMP_Text titleText;

    public TMP_Text contentText;

    private void Awake()
    {
        Instance = this;

        panel.SetActive(false);
    }

    public void ShowNote(
        string title,
        string content
    )
    {
        panel.SetActive(true);

        titleText.text = title;

        contentText.text = content;

        Cursor.lockState =
            CursorLockMode.None;

        Cursor.visible = true;

        Time.timeScale = 0f;
    }

    public void CloseNote()
    {
        panel.SetActive(false);

        Cursor.lockState =
            CursorLockMode.Locked;

        Cursor.visible = false;

        Time.timeScale = 1f;
    }
}