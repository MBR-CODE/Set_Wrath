using System.Collections.Generic;
using UnityEngine;

public class UndeadCombat : MonoBehaviour
{
    Transform player;
    Animator animator;

    public bool attacking = false;
    bool attack1Connected = false;
    bool attackActive = false;
    bool stunned = false;

    int currentDamage = 0;
    int attackNumber = 0;

    // Targets already hit this swing, so each is damaged only once
    HashSet<GameObject> hitTargets = new HashSet<GameObject>();

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        
    }

    public void StartAttack()
    {
        if (attacking || stunned)
            return;

        attacking = true;
        animator.SetTrigger("Attack");
    }

    public void Attack1Start()
    {
        attackActive = true;
        currentDamage = 10;
        attackNumber = 1;
        hitTargets.Clear();

    }

    public void Attack1End()
    {
        attackActive = false;
    }

    public void Attack2Start()
    {
        attackActive = true;
        attackNumber = 2;

        if (attack1Connected)
            currentDamage = 20;
        else
            currentDamage = 10;

        hitTargets.Clear();
    }

    public void Attack2End()
    {
        attackActive = false;
    }

    public void AttackFinished()
    {
        attacking = false;
        attack1Connected = false;
    }

    public void TryHit(Collider other)
    {
        if (!attackActive)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (hitTargets.Contains(other.gameObject))
            return;

        hitTargets.Add(other.gameObject);

        if (attackNumber == 1)
        {
            attack1Connected = true;
        }

        other.GetComponent<PlayerBlock>()?.ReceiveAttack(currentDamage, transform ,false,false);
    }

    public void InterruptAttack()
    {
        attacking = false;
        attackActive = false;
        attack1Connected = false;
    }

    public void Stun()
    {
        if (stunned)
            return;

        stunned = true;

        InterruptAttack();

        animator.ResetTrigger("Attack");
        animator.SetTrigger("Stun");

        // End the stun after 1 second
        Invoke(nameof(EndStun), 1f);
    }

    void EndStun()
    {
        stunned = false;
    }

}
