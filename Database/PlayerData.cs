using UnityEngine;

public static class PlayerData
{
    public static int PlayerId
    {
        get => PlayerPrefs.GetInt("PlayerId", 0);
        set => PlayerPrefs.SetInt("PlayerId", value);
    }

    public static string Nickname
    {
        get => PlayerPrefs.GetString("Nickname", "");
        set => PlayerPrefs.SetString("Nickname", value);
    }

    public static float PlayTime
    {
        get => PlayerPrefs.GetFloat("PlayTime", 0);
        set => PlayerPrefs.SetFloat("PlayTime", value);
    }

    public static int NotesFound
    {
        get => PlayerPrefs.GetInt("NotesFound", 0);
        set => PlayerPrefs.SetInt("NotesFound", value);
    }

    public static int Deaths
    {
        get => PlayerPrefs.GetInt("Deaths", 0);
        set => PlayerPrefs.SetInt("Deaths", value);
    }

    public static int MonsterEncounters
    {
        get => PlayerPrefs.GetInt("MonsterEncounters", 0);
        set => PlayerPrefs.SetInt("MonsterEncounters", value);
    }

    public static int SessionId
    {
        get => PlayerPrefs.GetInt("SessionId", 0);
        set => PlayerPrefs.SetInt("SessionId", value);
    }

    public static string Difficulty
    {
        get => PlayerPrefs.GetString("Difficulty", "Normal");
        set => PlayerPrefs.SetString("Difficulty", value);
    }
}