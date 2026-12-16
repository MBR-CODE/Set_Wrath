using UnityEngine;
using UnityEngine.AI;

public class UndeadController : MonoBehaviour
{
    // Chases the player with a NavMeshAgent and root motion; attacks are handled by UndeadCombat.

    private NavMeshAgent agent;
    private Animator animator;
    private Transform player;

    public float walkDistance = 5f;
    public float attackDistance = 2.5f;

    // Stop short of the player instead of walking into them
    public float stopDistance = 2f;

    UndeadCombat combat;

    //sound
    public AudioSource audioSource;
    public AudioClip spawnScream;



    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        combat = GetComponent<UndeadCombat>();

        player = GameObject.FindGameObjectWithTag("Player").transform;

        // Root motion drives movement
        agent.updatePosition = false;
        agent.updateRotation = true;
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > stopDistance)
        {
            agent.SetDestination(player.position);
        }

        if (distance > walkDistance)
        {
            animator.SetFloat("Speed", 2);
        }
        else if (distance <= attackDistance && !combat.attacking)
        {
            combat.StartAttack();
        }
        else
        {
            if (distance > stopDistance)
                animator.SetFloat("Speed", 1);
            else
                animator.SetFloat("Speed", 0);
        }


    }

    private void OnAnimatorMove()
    {
        transform.position = agent.nextPosition;
        float animSpeed = animator.deltaPosition.magnitude / Time.deltaTime;

        agent.speed = Mathf.Lerp(agent.speed, animSpeed, 10f * Time.deltaTime);
    }

    public void SpawnScream()
    {
        audioSource.PlayOneShot(spawnScream);
    }

}

