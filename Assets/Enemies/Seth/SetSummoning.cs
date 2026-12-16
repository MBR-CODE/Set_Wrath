using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using Unity.Behavior;
using System;

public class SetSummoning : MonoBehaviour
{
    Animator animator;

    public bool summoning = false;
    public bool meteorAttack = false;

    public GameObject undeadPrefab;
    public GameObject meteorPrefab;
    public Transform player;
    public BehaviorGraphAgent agent;
    //summoning variables 
    public float summonRadius = 5f;
    public float meteorRadius = 2f;
    public float meteorHeight = 20f;
    public int meteorCount = 6;

    //sound
    public AudioSource audioSource;
    public AudioClip evilLaugh;


    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<BehaviorGraphAgent>();
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {

    }

    // Animation events (the Behavior Graph triggers the animation)

    public void SpecialAttack()
    {
        // Sound effect
        PlayLaugh();

        // The Behavior Graph picks the attack through the "Meteor" blackboard flag
        agent.BlackboardReference.GetVariableValue("Meteor", out meteorAttack);
        Debug.Log("Meteor = " + meteorAttack);
        if (meteorAttack)
            SpawnMeteorAttack();
        else
            SpawnUndead();
    }

    

    public void SpawnUndead()
    {
        Vector3 randomDir = UnityEngine.Random.insideUnitSphere * summonRadius;
        randomDir.y = 0;

        Vector3 targetPos = player.position + randomDir;

        NavMeshHit hit;

        if (NavMesh.SamplePosition(targetPos, out hit, 2f, NavMesh.AllAreas))
        {
            // Skip spawn points far above or below the player (e.g. on top of props)
            float hDiff = Mathf.Abs(hit.position.y - player.position.y);
            if (hDiff <= 2f)
            {
                UndeadHealth.undeadCount++;
                agent.SetVariableValue("Undead", UndeadHealth.undeadCount);
                Instantiate(undeadPrefab, hit.position, Quaternion.identity);
            }
        }
    }


    public void SpawnMeteorAttack()
    {
        StartCoroutine(MeteorRoutine(player.position));
    }

    // Drop meteors one by one at random points around the player, with random delays

    IEnumerator MeteorRoutine(Vector3 center)
    {
        for (int i = 0; i < meteorCount; i++)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * meteorRadius;
            Vector3 spawnPos = center + new Vector3(offset.x, meteorHeight, offset.y);

            Instantiate(meteorPrefab, spawnPos, Quaternion.identity);

            yield return new WaitForSeconds(UnityEngine.Random.Range(0.2f, 2f));
        }
    }


    public void AttackFinished()
    {
        summoning = false;
    }

    public void PlayLaugh()
    {
        audioSource.PlayOneShot(evilLaugh);
    }
}
