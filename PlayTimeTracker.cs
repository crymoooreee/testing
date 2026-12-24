using UnityEngine;

public class PlayTimeTracker : MonoBehaviour
{
    private void Update()
    {
        PlayerData.PlayTime += Time.deltaTime;
    }
}