using UnityEngine;
using UnityEngine.AI;
using Unity.Behavior;
using UnityEngine.UI;

public class UndeadHealth : MonoBehaviour
{
    public int maxHealth = 100;
    int currentHealth;

    bool dead = false;

    Animator animator;
    UndeadCombat combat;
    UndeadController controller;
    NavMeshAgent agent;

    //graph variables 
    public static int undeadCount = 0;
    public BehaviorGraphAgent setBehavior;

    //health ui 
    public Image healthFill;

    void Start()
    {
        currentHealth = maxHealth;

        animator = GetComponent<Animator>();
        combat = GetComponent<UndeadCombat>();
        controller = GetComponent<UndeadController>();
        agent = GetComponent<NavMeshAgent>();
        GameObject set = GameObject.FindGameObjectWithTag("Set");
        if (set != null)
        {
            setBehavior = set.GetComponent<BehaviorGraphAgent>();
        }

        currentHealth = maxHealth;
        UpdateHealthBar();
    }

    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        if (dead)
            return;

        currentHealth -= damage;
        UpdateHealthBar();

        Debug.Log("Undead HP = " + currentHealth);

        if (currentHealth > 0)
        {
            combat.InterruptAttack();

            animator.ResetTrigger("Attack");
            animator.SetTrigger("Hit");
        }
        else
        {
            Die();
        }
    }

    void UpdateHealthBar()
    {
        healthFill.fillAmount = (float)currentHealth / maxHealth;
    }

    void Die()
    {
        dead = true;

        combat.InterruptAttack();

        animator.ResetTrigger("Attack");
        animator.SetTrigger("Die");

        controller.enabled = false;
        agent.enabled = false;
        undeadCount--;
        setBehavior.SetVariableValue("Undead", undeadCount);

        Destroy(gameObject, 5f);
    }

}
