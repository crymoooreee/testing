using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DoorInteraction : MonoBehaviour
{
    [Header("Rotation")]
    public float openAngle = 90f;
    public float openSpeed = 4f;

    [Header("Sound")]
    public AudioClip openSound;
    public AudioClip closeSound;
    [Range(0.8f, 1.2f)] public float minPitch = 0.95f;
    [Range(0.8f, 1.2f)] public float maxPitch = 1.05f;

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion targetRotation;

    private AudioSource audioSource;

    void Start()
    {
        closedRotation = transform.localRotation;
        targetRotation = closedRotation;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            targetRotation,
            Time.deltaTime * openSpeed
        );
    }

    public void Interact(Transform player)
    {
        isOpen = !isOpen;

        if (isOpen)
        {
            Vector3 directionToPlayer = (player.position - transform.position).normalized;
            float dot = Vector3.Dot(transform.right, directionToPlayer);
            float finalAngle = dot > 0 ? -openAngle : openAngle;

            targetRotation = closedRotation * Quaternion.Euler(0, finalAngle, 0);
            Debug.Log("Door Interact");
            PlaySound(openSound);
        }
        else
        {
            targetRotation = closedRotation;
            PlaySound(closeSound);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        audioSource.pitch = Random.Range(minPitch, maxPitch);
        audioSource.PlayOneShot(clip);
    }
}