using UnityEngine;

public class ShadowFlicker : MonoBehaviour
{
    private Light lightSource;

    void Start()
    {
        lightSource = GetComponent<Light>();
    }

    void Update()
    {
        lightSource.intensity =
            0.5f + Mathf.PerlinNoise(Time.time * 5f, 0f);
    }
}