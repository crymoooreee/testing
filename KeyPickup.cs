using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public void Collect()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }
}