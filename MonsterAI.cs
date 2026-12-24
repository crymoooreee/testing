using UnityEngine;
using UnityEngine.AI;


public class MonsterAI : MonoBehaviour
{
    public Transform player;

    public float chaseDistance = 12f;

    public float killDistance = 1.5f;

    private NavMeshAgent agent;

    private bool encounterAdded;

    public Renderer shadowRenderer;


    private void Start()
    {
        agent =
            GetComponent<NavMeshAgent>();
    }

    private void Update()
    {

        if (player == null)
            return;

        float distance =
            Vector3.Distance(
                transform.position,
                player.position
            );

        if (distance < 12f)
        {
            shadowRenderer.enabled = true;
        }
        else
        {
            shadowRenderer.enabled = false; // исчезает в темноте
        }

        if (distance <= chaseDistance)
        {
            agent.SetDestination(
                player.position
            );

            if (!encounterAdded)
            {
                encounterAdded = true;

                PlayerData.MonsterEncounters++;

                Debug.Log(
                    "Monster Encounter"
                );
            }
        }

        if (distance <= killDistance)
        {
            KillPlayer();
        }
    }

    private void KillPlayer()
    {
        PlayerData.Deaths++;

        DeathManager.Instance.ShowDeath();
    }
}