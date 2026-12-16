using System.Collections.Generic;
using UnityEngine;

public class SetCombat : MonoBehaviour
{
    Animator animator;
    public bool attacking = false;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        
    }

    //behaviour graph calls 
    public void StartStomp()
    {
        if (attacking)
            return;

        attacking = true;
        animator.SetTrigger("Stomp");
    }
    public void StartJumpAttack()
    {
        if (attacking)
            return;

        attacking = true;
        animator.SetTrigger("JumpAttack");
    }


    //animation events
    public void StompImpact()
    {
        // Unblockable area hit: damage the player inside the stomp radius
        Collider[] hits = Physics.OverlapSphere(transform.position, 3f);
        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                PlayerBlock pb = hit.GetComponent<PlayerBlock>();

                if (pb != null)
                {
                    pb.ReceiveAttack(10, transform, false, true);
                }
            }
        }
    }
    public void JumpImpact()
    {
        // Unblockable area hit: damage the player inside the jump-attack radius
        Collider[] hits = Physics.OverlapSphere(transform.position,5f);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                PlayerBlock pb = hit.GetComponent<PlayerBlock>();

                if (pb != null)
                {
                    pb.ReceiveAttack(20, transform, false, true);
                }
                ;
            }
        }
    }

    // Animation event at the end of an attack, so attacks never overlap
    public void AttackFinished()
    {
        attacking = false;
    }

    // Editor gizmos: stomp radius (red) and jump radius (yellow)
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 3f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 5f);
    }
}
