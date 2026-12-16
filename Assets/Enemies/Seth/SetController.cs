using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;

public class SetController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator ani;
    private BehaviorGraphAgent behaviorAgent;

    public Transform player;

    public float stompRange = 4f;
    public float jumpRange = 8f;


    public float distance;
    public float time;

    public bool dead = false;

    void Start()
    {
        ani = GetComponent<Animator>(); 
        agent = GetComponent<NavMeshAgent>(); 
        player = GameObject.FindGameObjectWithTag("Player").transform;
        behaviorAgent = GetComponent<BehaviorGraphAgent>();

        // Root motion drives movement
        agent.updatePosition = false;
        agent.updateRotation = true;

    }

    void Update()
    {
        if (player == null) 
            return; 
        
        distance = Vector3.Distance(transform.position, player.position);

        if (distance > stompRange)
        {
            agent.SetDestination(player.position);

            if (distance > jumpRange)
                ani.SetFloat("Speed", 2);
            else
                ani.SetFloat("Speed", 1);
        }

        if (distance < jumpRange) 
            time = 0; 
        else 
            time += Time.deltaTime;

        // Push elapsed time to the Behavior Graph blackboard each frame
        behaviorAgent.BlackboardReference.SetVariableValue("Time", time);
    }

    private void OnAnimatorMove() 
    { 
        transform.position = agent.nextPosition; 
        float animSpeed = ani.deltaPosition.magnitude / Time.deltaTime; 
        agent.speed = Mathf.Lerp(agent.speed, animSpeed, 10f * Time.deltaTime); 
    }
}
